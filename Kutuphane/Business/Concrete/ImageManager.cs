using Business.Abstract;
using Core.Results;
using Microsoft.AspNetCore.Http;

namespace Business.Concrete;

public class ImageManager : IImageService
{
    public DataResult<string> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return new DataResult<string>(null, false, "Lütfen geçerli bir dosya seçin.");
        }

        // Klasör yollarını belirliyoruz (WebAPI wwwroot klasörü)
        var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        if (!Directory.Exists(webRootPath))
        {
            // Eğer doğrudan WebAPI dizininde çalışmıyorsa alternatifi deneyelim
            webRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        }

        string folderPath = Path.Combine(webRootPath, "images", "books");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // Benzersiz dosya adı oluşturma
        string extension = Path.GetExtension(file.FileName);
        string uniqueFileName = $"{Guid.NewGuid()}{extension}";
        string filePath = Path.Combine(folderPath, uniqueFileName);

        // Dosyayı fiziksel olarak kaydetme
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            file.CopyTo(fileStream);
        }

        string imageUrl = $"/images/books/{uniqueFileName}";
        return new DataResult<string>(imageUrl, true, "Görsel başarıyla yüklendi.");
    }

    public Result Delete(string imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl))
        {
            return new Result(false, "Silinecek görsel yolu bulunamadı.");
        }

        try
        {
            var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            if (!Directory.Exists(webRootPath))
            {
                webRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
            }

            string relativePath = imageUrl.TrimStart('/');
            string filePath = Path.Combine(webRootPath, relativePath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return new Result(true, "Görsel başarıyla silindi.");
            }

            return new Result(false, "Görsel dosyası sistemde bulunamadı.");
        }
        catch (Exception ex)
        {
            return new Result(false, $"Görsel silinirken bir hata oluştu: {ex.Message}");
        }
    }
}