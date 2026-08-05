namespace Core.Constants;

// Tüm cache key'leri tek yerde — Book/Loan/Purchase Manager'lar arasında
// tutarlılığı garanti eder, hardcoded string tekrarını önler.
public static class CacheKeys
{
    public const string AllBooks = "books:all";
    public const string Top3Books = "books:top3";
    public const string AllCategories = "categories:all";
}