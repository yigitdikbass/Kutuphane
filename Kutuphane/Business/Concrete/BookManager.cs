using Business.Abstract;
using Core.Constants;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;

namespace Business.Concrete;

public class BookManager : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly ICacheService _cacheService;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(60);

    public BookManager(IBookRepository bookRepository, IPurchaseRepository purchaseRepository, ILoanRepository loanRepository, ICacheService cacheService)
    {
        _bookRepository = bookRepository;
        _purchaseRepository = purchaseRepository;
        _loanRepository = loanRepository;
        _cacheService = cacheService;
    }

    public async Task<DataResult<List<BookDetailDto>>> GetAll()
    {
        // KRİTİK: GetAwaiter().GetResult() ile senkron bekletmek yerine artık
        // gerçek "await" kullanıyoruz — eşzamanlı çok sayıda istekte (dashboard +
        // kitap listesi + purchase + wishlist aynı anda getBooks() çağırdığında)
        // thread pool'un tükenip isteklerin sıraya girmesini önlüyor.
        var cached = await _cacheService.GetAsync<List<BookDetailDto>>(CacheKeys.AllBooks);
        if (cached != null)
        {
            return new DataResult<List<BookDetailDto>>(cached, true, "Kitaplar (cache) başarıyla listelendi.");
        }

        var books = _bookRepository.GetAll();
        var bookDetailDtos = new List<BookDetailDto>();

        foreach (var book in books)
        {
            bookDetailDtos.Add(new BookDetailDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Description = book.Description,
                ImageUrl = book.ImageUrl,
                IsAvailable = book.IsAvailable,
                CurrentStock = book.Stock,
                CategoryId = book.CategoryId ?? 0
            });
        }

        await _cacheService.SetAsync(CacheKeys.AllBooks, bookDetailDtos, CacheDuration);

        return new DataResult<List<BookDetailDto>>(bookDetailDtos, true, "Kitaplar ve stok bilgileri başarıyla listelendi.");
    }

    // --- Sayfalama (Pagination) için eklenen metotlar ---
    public DataResult<List<BookDetailDto>> GetPagedList(int pageNumber, int pageSize)
    {
        var books = _bookRepository.GetAll();

        var pagedBooks = books
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var bookDetailDtos = new List<BookDetailDto>();

        foreach (var book in pagedBooks)
        {
            bookDetailDtos.Add(new BookDetailDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Description = book.Description,
                ImageUrl = book.ImageUrl,
                IsAvailable = book.IsAvailable,
                CurrentStock = book.Stock,
                CategoryId = book.CategoryId ?? 0
            });
        }

        return new DataResult<List<BookDetailDto>>(bookDetailDtos, true, $"{pageNumber}. sayfa kitapları listelendi.");
    }

    public DataResult<int> GetTotalCount()
    {
        var count = _bookRepository.GetAll().Count;
        return new DataResult<int>(count, true, "Toplam kitap sayısı getirildi.");
    }
    // ----------------------------------------------------

    public DataResult<Book> GetById(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
            return new DataResult<Book>(null, false, "Kitap bulunamadı.");

        return new DataResult<Book>(book, true, "Kitap bulundu.");
    }

    public DataResult<BookDetailDto> GetBookDetail(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
            return new DataResult<BookDetailDto>(null, false, "Kitap bulunamadı.");

        var dto = new BookDetailDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Description = book.Description,
            ImageUrl = book.ImageUrl,
            IsAvailable = book.IsAvailable,
            CurrentStock = book.Stock,
            CategoryId = book.CategoryId ?? 0
        };

        return new DataResult<BookDetailDto>(dto, true, "Kitap detayları ve stok bilgisi getirildi.");
    }

    public async Task<DataResult<List<BookDetailDto>>> GetTop3PopularBooks()
    {
        var cached = await _cacheService.GetAsync<List<BookDetailDto>>(CacheKeys.Top3Books);
        if (cached != null)
        {
            return new DataResult<List<BookDetailDto>>(cached, true, "En popüler 3 kitap (cache) getirildi.");
        }

        // Loans tablosundan en çok geçen BookId'leri buluyoruz
        var popularBookIds = _loanRepository.GetAll()
            .GroupBy(l => l.BookId)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .ToList();

        if (popularBookIds == null || !popularBookIds.Any())
        {
            return new DataResult<List<BookDetailDto>>(new List<BookDetailDto>(), false, "Popüler kitap bulunamadı.");
        }

        var popularBooks = new List<BookDetailDto>();
        foreach (var id in popularBookIds)
        {
            var bookDetailResult = GetBookDetail(id);
            if (bookDetailResult.Success && bookDetailResult.Data != null)
            {
                popularBooks.Add(bookDetailResult.Data);
            }
        }

        // Sıralamayı korumak için
        var sortedBooks = popularBooks
            .OrderBy(b => popularBookIds.IndexOf(b.Id))
            .ToList();

        await _cacheService.SetAsync(CacheKeys.Top3Books, sortedBooks, CacheDuration);

        return new DataResult<List<BookDetailDto>>(sortedBooks, true, "En popüler 3 kitap getirildi.");
    }

    public async Task<Result> AddAsync(BookCreateDto bookDto)
    {
        if (string.IsNullOrEmpty(bookDto.Title))
            return new Result(false, "Kitap başlığı boş olamaz.");

        if (string.IsNullOrEmpty(bookDto.Author))
            return new Result(false, "Yazar ismi boş olamaz.");

        var book = new Book
        {
            Title = bookDto.Title,
            Author = bookDto.Author,
            Description = bookDto.Description,
            IsAvailable = bookDto.IsAvailable,
            Stock = bookDto.Stock,
            ImageUrl = bookDto.ImageUrl,
            CategoryId = bookDto.CategoryId,
            Content = "Bu kitabın henüz içeriği eklenmemiş." // Varsayılan metin
        };

        // 👈 Admin tarafında yüklenen TXT dosyasını okuyup Content'e basıyoruz
        if (bookDto.ContentFile != null && bookDto.ContentFile.Length > 0)
        {
            using (var streamReader = new StreamReader(bookDto.ContentFile.OpenReadStream()))
            {
                book.Content = await streamReader.ReadToEndAsync();
            }
        }

        _bookRepository.Add(book);

        // Yeni kitap eklendi, listeler artık bayat — cache'i temizliyoruz.
        await _cacheService.RemoveAsync(CacheKeys.AllBooks);
        await _cacheService.RemoveAsync(CacheKeys.Top3Books);

        return new Result(true, $"'{book.Title}' başarıyla kütüphaneye eklendi.");
    }

    public async Task<Result> UpdateAsync(BookUpdateDto bookDto)
    {
        var book = _bookRepository.GetById(bookDto.Id);
        if (book == null)
            return new Result(false, "Güncellenecek kitap bulunamadı.");

        if (string.IsNullOrEmpty(bookDto.Title))
            return new Result(false, "Kitap başlığı boş olamaz.");

        if (string.IsNullOrEmpty(bookDto.Author))
            return new Result(false, "Yazar ismi boş olamaz.");

        bool isUpdated = false;

        if (book.Title != bookDto.Title)
        {
            book.Title = bookDto.Title;
            isUpdated = true;
        }

        if (book.Author != bookDto.Author)
        {
            book.Author = bookDto.Author;
            isUpdated = true;
        }

        if (book.Description != bookDto.Description)
        {
            book.Description = bookDto.Description;
            isUpdated = true;
        }

        if (book.Stock != bookDto.Stock)
        {
            book.Stock = bookDto.Stock;
            isUpdated = true;
        }

        if (book.IsAvailable != bookDto.IsAvailable)
        {
            book.IsAvailable = bookDto.IsAvailable;
            isUpdated = true;
        }

        if (book.CategoryId != bookDto.CategoryId)
        {
            book.CategoryId = bookDto.CategoryId;
            isUpdated = true;
        }

        if (!string.IsNullOrEmpty(bookDto.ImageUrl) && book.ImageUrl != bookDto.ImageUrl)
        {
            book.ImageUrl = bookDto.ImageUrl;
            isUpdated = true;
        }

        if (!isUpdated)
        {
            return new Result(true, "Herhangi bir değişiklik yapılmadı.");
        }

        _bookRepository.Update(book);

        await _cacheService.RemoveAsync(CacheKeys.AllBooks);
        await _cacheService.RemoveAsync(CacheKeys.Top3Books);

        return new Result(true, $"'{book.Title}' başarıyla güncellendi.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book == null)
            return new Result(false, "Silinecek kitap bulunamadı.");

        var detailResult = GetBookDetail(id);
        if (detailResult.Success && detailResult.Data.CurrentStock > 0)
        {
            return new Result(false, "Kütüphanede stoğu bulunan (veya aktif ödünçte olan) kitaplar silinemez.");
        }

        string bookTitle = book.Title;
        _bookRepository.Delete(book);

        await _cacheService.RemoveAsync(CacheKeys.AllBooks);
        await _cacheService.RemoveAsync(CacheKeys.Top3Books);

        return new Result(true, $"'{bookTitle}' başarıyla silindi.");
    }
}