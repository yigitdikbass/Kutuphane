namespace Business.Abstract;

// Redis'in üzerine ince bir soyutlama katmanı — Manager'lar doğrudan
// IDistributedCache'e bağımlı olmasın diye. İleride Redis'i değiştirmek
// istersek (ör. test ortamında in-memory cache) sadece implementasyon değişir.
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key) where T : class;
    Task SetAsync<T>(string key, T value, TimeSpan expiration) where T : class;
    Task RemoveAsync(string key);
}