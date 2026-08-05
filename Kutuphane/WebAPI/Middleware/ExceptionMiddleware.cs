using System.Net;
using System.Text.Json;
using System.Diagnostics;
using Core.Results;

namespace WebAPI.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;

        // İstek yollarını insan dostu Türkçe açıklamalara çeviriyoruz
        var actionDescription = GetFriendlyDescription(method, path);

        _logger.LogInformation("[ÖZET] 🚀 {Action} (Başladı)", actionDescription);

        try
        {
            await _next(context);
            stopwatch.Stop();

            _logger.LogInformation("[ÖZET] ✅ {Action} - Başarıyla Tamamlandı ({Duration}ms) | Durum: {StatusCode}",
                actionDescription, stopwatch.ElapsedMilliseconds, context.Response.StatusCode);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(ex, "[ÖZET] ❌ {Action} - Başarısız Oldu ({Duration}ms): {Message}",
                actionDescription, stopwatch.ElapsedMilliseconds, ex.Message);

            await HandleExceptionAsync(context, ex);
        }
    }

    // URL ve metoda göre anlaşılır Türkçe açıklamalar üreten yardımcı fonksiyon
    private static string GetFriendlyDescription(string method, string path)
    {
        string pathLower = path.ToString().ToLower();

        if (pathLower.Contains("auth/login")) return "Kullanıcı sisteme giriş yapmaya çalıştı";
        if (pathLower.Contains("books/getallbooks")) return "Tüm kitaplar listelendi";
        if (pathLower.Contains("categories/getallcategories")) return "Kategori listesi getirildi";
        if (pathLower.Contains("students/getallstudent")) return "Öğrenci listesi görüntülendi";
        if (pathLower.Contains("messages/history")) return "Mesaj geçmişi yüklendi";
        if (pathLower.Contains("books/updatebooks")) return "Kitap güncellendi";
        if (pathLower.Contains("stockhub")) return "Canlı stok bağlantısı (SignalR)";
        if (pathLower.Contains("chathub")) return "Canlı sohbet bağlantısı (SignalR)";

        return $"{method} isteği yapıldı: {path}";
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var result = new Result(false, "Sunucu tarafında beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.");

        var json = JsonSerializer.Serialize(result);
        return context.Response.WriteAsync(json);
    }
}

public static class ExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionMiddleware>();
    }
}