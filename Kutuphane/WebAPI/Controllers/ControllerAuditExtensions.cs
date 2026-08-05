using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAPI.Controllers;

// Audit log için her controller'da tekrar tekrar yazılan
// "email/IP nasıl çekilir" kodunu tek yere topluyoruz.
// Kullanımı: var (email, ip) = this.GetAuditContext();
public static class ControllerAuditExtensions
{
    public static (string Email, string IpAddress) GetAuditContext(this ControllerBase controller)
    {
        string email = controller.User?.FindFirst(ClaimTypes.Email)?.Value
                       ?? controller.User?.FindFirst("email")?.Value
                       ?? "Anonim";

        string ipAddress = controller.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        return (email, ipAddress);
    }
}
