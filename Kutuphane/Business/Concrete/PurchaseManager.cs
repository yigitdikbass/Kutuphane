using Business.Abstract;
using Core.Constants;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;

namespace Business.Concrete;

public class PurchaseManager : IPurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IBookRepository _bookRepository;
    private readonly ICacheService _cacheService;

    public PurchaseManager(IPurchaseRepository purchaseRepository, IBookRepository bookRepository, ICacheService cacheService)
    {
        _purchaseRepository = purchaseRepository;
        _bookRepository = bookRepository;
        _cacheService = cacheService;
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

        // 1. Satın alma kaydını oluştur
        var purchase = new Purchase
        {
            BookId = purchaseDto.BookId,
            Quantity = purchaseDto.Quantity,
            UnitPrice = 1,
            Supplier = purchaseDto.Supplier,
            PurchaseDate = DateTime.Now
        };

        _purchaseRepository.Add(purchase);

        // 2. Kitabın stoğunu gelen miktar kadar artır
        book.Stock += purchaseDto.Quantity;
        _bookRepository.Update(book);

        // Stok değişti — BookManager dışından yapılan bu değişiklik cache'e
        // yansımaz, elle temizliyoruz.
        await _cacheService.RemoveAsync(CacheKeys.AllBooks);
        await _cacheService.RemoveAsync(CacheKeys.Top3Books);

        // Not: Purchases tablosuna bu kayıt eklendiğinde, CDC bunu yakalayacak 
        // ve KafkaConsumerService üzerinden otomatik olarak loglayacaktır!

        return new Result(true, $"{purchaseDto.Quantity} adet kitap başarıyla satın alındı ve stoklara eklendi.");
    }
}