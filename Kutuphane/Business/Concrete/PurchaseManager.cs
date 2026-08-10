using Business.Abstract;
using Core.Constants;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;
using DataAccess.Concrete;

namespace Business.Concrete;

public class PurchaseManager : IPurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IBookRepository _bookRepository;
    private readonly ICacheService _cacheService;
    private readonly LibraryDbContext _context;

    public PurchaseManager(IPurchaseRepository purchaseRepository, IBookRepository bookRepository, ICacheService cacheService, LibraryDbContext context)
    {
        _purchaseRepository = purchaseRepository;
        _bookRepository = bookRepository;
        _cacheService = cacheService;
        _context = context;
    }

    public DataResult<List<PurchaseDetailDto>> GetAll()
    {
        var purchases = _purchaseRepository.GetAll();
        var result = purchases.Select(p => new PurchaseDetailDto
        {
            Id = p.Id,
            BookId = p.BookId,
            BookTitle = p.Book?.Title ?? "Bilinmeyen Kitap",
            Quantity = p.Quantity,
            UnitPrice = p.UnitPrice,
            Supplier = p.Supplier,
            PurchaseDate = p.PurchaseDate
        }).ToList();

        return new DataResult<List<PurchaseDetailDto>>(result, true, "Satın alma geçmişi listelendi.");
    }

    public DataResult<PurchaseDetailDto> GetById(int id)
    {
        var purchase = _purchaseRepository.GetById(id);
        if (purchase == null)
            return new DataResult<PurchaseDetailDto>(null, false, "Satın alma kaydı bulunamadı.");

        var dto = new PurchaseDetailDto
        {
            Id = purchase.Id,
            BookId = purchase.BookId,
            BookTitle = purchase.Book?.Title ?? "Bilinmeyen Kitap",
            Quantity = purchase.Quantity,
            UnitPrice = purchase.UnitPrice,
            Supplier = purchase.Supplier,
            PurchaseDate = purchase.PurchaseDate
        };

        return new DataResult<PurchaseDetailDto>(dto, true, "Satın alma kaydı getirildi.");
    }

    public async Task<Result> AddAsync(PurchaseCreateDto purchaseDto)
    {
        var book = _bookRepository.GetById(purchaseDto.BookId);
        if (book == null)
            return new Result(false, "Satın alımı yapılmaya çalışılan kitap sistemde bulunamadı.");

        
       
        try
        {
            var purchase = new Purchase
            {
                BookId = purchaseDto.BookId,
                Quantity = purchaseDto.Quantity,
                UnitPrice = 1,
                Supplier = purchaseDto.Supplier,
                PurchaseDate = DateTime.Now
            };

            _purchaseRepository.Add(purchase);

            book.Stock += purchaseDto.Quantity;
            _bookRepository.Update(book);

           
        }
        catch
        {
            
            throw;
        }

        
        await _cacheService.RemoveAsync(CacheKeys.AllBooks);
        await _cacheService.RemoveAsync(CacheKeys.Top3Books);

      

        return new Result(true, $"{purchaseDto.Quantity} adet kitap başarıyla satın alındı ve stoklara eklendi.");
    }
}