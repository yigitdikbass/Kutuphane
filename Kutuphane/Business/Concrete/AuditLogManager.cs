using Business.Abstract;
using Core.Entities;
using DataAccess.Concrete;
using System;
using System.Threading.Tasks;

namespace Business.Concrete;

public class AuditLogManager : IAuditLogService
{
    private readonly LibraryDbContext _context;

    public AuditLogManager(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(string action, string details, string userEmail, string ipAddress = "N/A")
    {
        var auditLog = new AuditLog
        {
            UserEmail = string.IsNullOrEmpty(userEmail) ? "Anonim/Sistem" : userEmail,
            Action = action,
            Details = details,
            IpAddress = string.IsNullOrEmpty(ipAddress) ? "N/A" : ipAddress,
            Timestamp = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }
}