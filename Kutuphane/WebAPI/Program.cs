using Business.Abstract;
using Business.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebAPI.Hubs;
using WebAPI.Middleware;
using WebAPI.Controllers;
using WebAPI.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// --- SERILOG YAPILANDIRMASI ---
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog(); // 👈 2. .NET hostuna Serilog dahil edildi

// 1. CORS Politikasını Ekliyoruz
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

builder.Services.AddControllers();

var tokenOptionsSection = builder.Configuration.GetSection("TokenOptions");
var securityKey = tokenOptionsSection["SecurityKey"];
var issuer = tokenOptionsSection["Issuer"];
var audience = tokenOptionsSection["Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chathub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Kutuphane API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Bir Yigit Dikbas yapimi"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddRateLimiter(options =>
{
   
    options.AddPolicy("RateLimiter", httpContext =>
        System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User?.Identity?.Name
                          ?? httpContext.Connection.RemoteIpAddress?.ToString()
                          ?? "anonim",
            factory: _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
            {
                PermitLimit = 60,
                Window = TimeSpan.FromSeconds(10),
                QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst,
                QueueLimit = 10
            }));
});

// --- REPOSITORY (DataAccess) KAYITLARI ---
builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<IStudentRepository, EfStudentRepository>();
builder.Services.AddScoped<ILoanRepository, EfLoanRepository>();

// --- SERVICE (Business) KAYITLARI ---
builder.Services.AddScoped<IBookService, BookManager>();
builder.Services.AddScoped<IStudentService, StudentManager>();
builder.Services.AddScoped<ILoanService, LoanManager>();

builder.Services.AddScoped<IAuthService, AuthManager>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<ITokenHelper, JwtHelper>();

builder.Services.AddScoped<IPurchaseService, PurchaseManager>();
builder.Services.AddScoped<IPurchaseRepository, EfPurchaseRepository>();

builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();

builder.Services.AddHostedService<StockCheckBackgroundService>();

builder.Services.AddScoped<IMessageRepository, EfMessageRepository>();

builder.Services.AddHostedService<KafkaConsumerService>();

// --- AUDIT EVENT (Kafka üzerinden log kaydı) ---
// Producer singleton: Kafka'nın IProducer'ı thread-safe, tek örnek yeterli.
builder.Services.AddSingleton<IAuditEventProducer, KafkaAuditEventProducer>();
builder.Services.AddHostedService<AuditEventConsumerService>();

// Business Katmanı için:
builder.Services.AddScoped<IMessageService, MessageManager>();
builder.Services.AddScoped<IChatBotService, ChatBotManager>();

// --- REDIS (Distributed Cache) ---
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["RedisSettings:ConnectionString"] ?? "localhost:6379";
    options.InstanceName = "Kutuphane_";
});
builder.Services.AddScoped<ICacheService, RedisCacheService>();

builder.Services.AddHttpClient();
builder.Services.AddScoped<IAuditLogService, AuditLogManager>();

builder.Services.AddScoped<IWishlistService, WishlistManager>();
builder.Services.AddScoped<IWishlistRepository, EfWishlistRepository>();

// --- SIGNALR ---
builder.Services.AddSignalR();

// --- DBCONTEXT ---
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryDb"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

var app = builder.Build();

// --- HATA AYIKLAMA SAYFASI ---
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// --- MIDDLEWARE ZİNCİRİ ---
app.UseCors("AllowAngular");
app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

// --- ENDPOINT VE HUB HARİTALANDIRMALARI ---
app.MapControllers();
app.MapHub<ChatHub>("/chathub");
app.MapHub<StockHub>("/stockHub");

app.Run();