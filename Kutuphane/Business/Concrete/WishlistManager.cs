using Business.Abstract;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;

namespace Business.Concrete;

public class WishlistManager : IWishlistService
{
    private readonly IWishlistRepository _wishlistRepository;

    public WishlistManager(IWishlistRepository wishlistRepository)
    {
        _wishlistRepository = wishlistRepository;
    }

    public DataResult<List<WishlistDetailDto>> GetAll()
    {
        var wishlists = _wishlistRepository.GetAll();
        var result = wishlists.Select(w => new WishlistDetailDto
        {
            Id = w.Id,
            StudentId = w.StudentId,
            StudentName = w.Student != null ? $"{w.Student.FirstName} {w.Student.LastName}" : "Bilinmeyen Öğrenci",
            BookTitle = w.BookTitle,
            Author = w.Author,
            AddedDate = w.AddedDate
        }).ToList();

        return new DataResult<List<WishlistDetailDto>>(result, true, "İstek listesi başarıyla getirildi.");
    }

    public Task<Result> AddAsync(WishlistCreateDto wishlistDto)
    {
        if (string.IsNullOrWhiteSpace(wishlistDto.BookTitle))
            return Task.FromResult(new Result(false, "Kitap adı boş olamaz."));

        // Aynı öğrencinin aynı isimli kitabı tekrar istek atmasını önleme
        var existing = _wishlistRepository.GetAll()
            .FirstOrDefault(w => w.StudentId == wishlistDto.StudentId && w.BookTitle.ToLower() == wishlistDto.BookTitle.ToLower());

        if (existing != null)
            return Task.FromResult(new Result(false, "Bu kitabı zaten istek listesine eklediniz."));

        var wishlist = new Wishlist
        {
            StudentId = wishlistDto.StudentId,
            BookTitle = wishlistDto.BookTitle,
            Author = !string.IsNullOrEmpty(wishlistDto.Author) ? wishlistDto.Author : "Belirtilmemiş",
            AddedDate = DateTime.Now
        };

        _wishlistRepository.Add(wishlist);
        return Task.FromResult(new Result(true, "Kitap istek listesine eklendi."));
    }

    public Task<Result> DeleteAsync(int id)
    {
        var wishlist = _wishlistRepository.GetById(id);
        if (wishlist == null)
            return Task.FromResult(new Result(false, "İstek listesinde silinecek kayıt bulunamadı."));

        _wishlistRepository.Delete(wishlist);
        return Task.FromResult(new Result(true, "Kitap istek listesinden çıkarıldı."));
    }
}