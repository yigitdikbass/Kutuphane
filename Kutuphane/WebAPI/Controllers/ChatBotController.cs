using Business.Abstract;
using Core.DTOs;
using Core.Results;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Http;
using System.Text;
using System.Text.Json;

namespace Business.Concrete;

public class ChatBotManager : IChatBotService
{
    private readonly IBookService _bookService;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public ChatBotManager(IBookService bookService, IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _bookService = bookService;
        _configuration = configuration;
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task<DataResult<string>> AskAsync(string message)
    {
        try
        {
            var bookResult = await _bookService.GetAll();
            var allBooks = bookResult.Data ?? new List<BookDetailDto>();

            var keywords = message.ToLower().Split(new[] { ' ', '.', ',', '?' }, StringSplitOptions.RemoveEmptyEntries);

            var filteredBooks = allBooks.Where(b => keywords.Any(k =>
                (b.Title != null && b.Title.ToLower().Contains(k)) ||
                (b.Author != null && b.Author.ToLower().Contains(k)) ||
                (b.Description != null && b.Description.ToLower().Contains(k))
            )).Take(10).ToList();

            if (!filteredBooks.Any())
            {
                filteredBooks = allBooks.Take(5).ToList();
            }

            var bookCatalog = string.Join("\n", filteredBooks.Select(b => $"- Kitap: {b.Title}, Yazar: {b.Author}, Açıklama: {b.Description}"));

            string apiKey = _configuration["GeminiSettings:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
            {
                return new DataResult<string>(null, false, "appsettings.json içinde 'GeminiSettings:ApiKey' bulunamadı veya boş.");
            }

            string url = $"https://generativelanguage.googleapis.com/v1/models/gemini-3.5-flash:generateContent?key={apiKey}";
            string prompt = $@"
Sen bir kütüphane asistanısın. SADECE aşağıda kütüphanemizde bulunan kitapların kataloğu ile ilgili sorulan sorulara yanıt verebilirsin:
{bookCatalog}

Kullanıcının Mesajı: ""{message}""";

            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new DataResult<string>(null, false, "Sohbet botu şu anda yanıt veremiyor, lütfen daha sonra tekrar deneyin.");
            }

            using var jsonDoc = JsonDocument.Parse(responseString);
            string geminiReply = jsonDoc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return new DataResult<string>(geminiReply, true, "Yanıt başarıyla alındı.");
        }
        catch (Exception)
        {
            return new DataResult<string>(null, false, "Beklenmeyen bir hata oluştu.");
        }
    }
}