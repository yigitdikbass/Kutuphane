using Core.Entities;
using DataAccess.Abstract;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework;

public class EfWishlistRepository : IWishlistRepository
{
    private readonly LibraryDbContext _context;

    public EfWishlistRepository(LibraryDbContext context)
    {
        _context = context;
    }

    // Repository doğrudan Entity listesi döner (DTO dönüşü Business katmanında yapılır)
    public List<Wishlist> GetAll()
    {
        return _context.Wishlists
            .Include(w => w.Student)
            .ToList();
    }

    public Wishlist? GetById(int id)
    {
        return _context.Wishlists
            .Include(w => w.Student)
            .FirstOrDefault(w => w.Id == id);
    }

    public void Add(Wishlist wishlist)
    {
        _context.Wishlists.Add(wishlist);
        _context.SaveChanges();
    }

    public void Delete(Wishlist wishlist)
    {
        _context.Wishlists.Remove(wishlist);
        _context.SaveChanges();
    }
}