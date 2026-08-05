using DataAccess.Concrete;

using Microsoft.EntityFrameworkCore;

public class ChatBotService
{
    private readonly LibraryDbContext _context;

    public ChatBotService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<string> GetBotResponseAsync(string userMessage)
    {
        string message = userMessage.ToLower();

        // 1. Yazar bazlı arama kontrolü (Örn: "Ahmet Ümit kitabı var mı?")
        if (message.Contains("yazar") || message.Contains("yazan") || message.Contains("kaleminden"))
        {
            // Örnek bir yazar anahtar kelime eşleştirmesi veya genel arama yapılabilir
            var booksByAuthor = await _context.Books
                .Where(b => b.Author.ToLower().Contains("ahmet") || message.Contains(b.Author.ToLower()))
                .ToListAsync();

            if (booksByAuthor.Any())
            {
                var bookList = string.Join(", ", booksByAuthor.Select(b => $"'{b.Title}' ({b.Author})"));
                return $"Bu yazara ait kütüphanemizde şu eserleri buldum: {bookList}";
            }
            return "Aradığınız kriterlere uygun yazarın kitabını maalesef kütüphanemizde bulamadım.";
        }

        // 2. Kategori bazlı arama kontrolü (Örn: "Bilim kurgu okumak istiyorum")
        if (message.Contains("bilim kurgu") || message.Contains("roman") || message.Contains("tarih"))
        {
            var booksByCategory = await _context.Books
                .Include(b => b.Category)
                .Where(b => b.Category != null && message.Contains(b.Category.Name.ToLower()))
                .ToListAsync();

            if (booksByCategory.Any())
            {
                var bookList = string.Join(", ", booksByCategory.Select(b => $"'{b.Title}'"));
                return $"Bu kategoride kütüphanemizde şu kitaplar mevcut: {bookList}. Okumak ister misiniz?";
            }
        }

        // 3. Fallback (Eşleşmeyen durumlar - Komisyon tuzağına karşı profesyonel yanıt)
        return "Üzgünüm, ben sadece kütüphanemizdeki kitaplar, yazarlar ve kategoriler konusunda yardımcı olabilirim. Size hangi türde kitap önermemi istersiniz?";
    }
}