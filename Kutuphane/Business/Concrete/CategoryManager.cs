using Business.Abstract;
using Core.Constants;
using Core.Entities;
using Core.Results;

public class CategoryManager : ICategoryService
{
    private readonly ICategoryRepository _categoryDal;
    private readonly ICacheService _cacheService;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    public CategoryManager(ICategoryRepository categoryDal, ICacheService cacheService)
    {
        _categoryDal = categoryDal;
        _cacheService = cacheService;
    }

    public async Task<DataResult<List<Category>>> GetAll()
    {
        // Kategoriler neredeyse hiç değişmediği için uzun TTL (30 dk) kullanıyoruz.
        // Sistemde şu an kategori ekleme/silme akışı olmadığı için invalidation
        // gerekmiyor; ileride eklenirse buraya da RemoveAsync eklenmeli.
        // KRİTİK: GetAwaiter().GetResult() ile senkron bekletmek yerine artık
        // gerçek "await" kullanıyoruz — bu, Redis'e giden istek boyunca thread'i
        // bloke etmiyor, eşzamanlı isteklerde thread pool tükenmesini önlüyor.
        var cached = await _cacheService.GetAsync<List<Category>>(CacheKeys.AllCategories);
        if (cached != null)
        {
            return new DataResult<List<Category>>(cached, true, "Kategoriler (cache) listelendi.");
        }

        var categories = _categoryDal.GetAll();
        await _cacheService.SetAsync(CacheKeys.AllCategories, categories, CacheDuration);

        return new DataResult<List<Category>>(categories, true, "Kategoriler listelendi.");
    }
}