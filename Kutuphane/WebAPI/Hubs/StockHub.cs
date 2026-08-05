using Microsoft.AspNetCore.SignalR;

namespace WebAPI.Hubs
{
    public class StockHub : Hub
    {
        // İleride özel gruplar veya kullanıcı bazlı işlemler yapmak istersek buraya ekleyebiliriz.
        // Şu an tüm adminleri tek bir havuzda dinletmek için boş bırakmamız yeterlidir.
    }
}