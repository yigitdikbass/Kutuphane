namespace Business.Abstract; // Projedeki namespace yapına göre düzenleyebilirsin

public interface IAuditLogService
{
    Task LogAsync(string action, string details, string userEmail, string ipAddress = "N/A");
}