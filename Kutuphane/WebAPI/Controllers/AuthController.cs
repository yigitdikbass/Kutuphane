using Business.Abstract;
using Core.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting("RateLimiter")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ITokenHelper _tokenHelper;
    private readonly IAuditEventProducer _auditEventProducer;

    public AuthController(IAuthService authService, ITokenHelper tokenHelper, IAuditEventProducer auditEventProducer)
    {
        _authService = authService;
        _tokenHelper = tokenHelper;
        _auditEventProducer = auditEventProducer;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(UserForLoginDto dto)
    {
        string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        var userToLogin = _authService.Login(dto);
        if (!userToLogin.Success)
        {
            // Artık DB'ye direkt yazmıyoruz, Kafka'ya publish ediyoruz.
            // DB'ye yazma işini AuditEventConsumerService yapacak.
            await _auditEventProducer.PublishAsync("Login Failed", $"Başarısız giriş denemesi - E-posta: {dto.Email}", dto.Email, ipAddress);
            return BadRequest(userToLogin.Message);
        }

        var token = _tokenHelper.CreateToken(userToLogin.Data);

        await _auditEventProducer.PublishAsync("Login Success", $"Kullanıcı sisteme giriş yaptı - E-posta: {dto.Email}", dto.Email, ipAddress);

        return Ok(new { Token = token });
    }
}