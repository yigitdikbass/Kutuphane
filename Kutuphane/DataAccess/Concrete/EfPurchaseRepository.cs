using Core.Entities;
using DataAccess.Abstract;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete;

public class EfPurchaseRepository : IPurchaseRepository
{
    private readonly LibraryDbContext _context;

    public EfPurchaseRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<Purchase> GetAll()
    {
        return _context.Purchases.Include(p => p.Book).ToList();
    }

    public Purchase? GetById(int id)
    {
       
        return _context.Purchases.Include(p => p.Book).FirstOrDefault(p => p.Id == id);
    }

    public List<Purchase> GetByBookId(int bookId)
    {
        return _context.Purchases.Where(p => p.BookId == bookId).ToList();
    }

    public void Add(Purchase purchase)
    {
        _context.Purchases.Add(purchase);
        _context.SaveChanges();
    }

    public void Update(Purchase purchase)
    {
        _context.Purchases.Update(purchase);
        _context.SaveChanges();
    }

    public void Delete(Purchase purchase)
    {
        _context.Purchases.Remove(purchase);
        _context.SaveChanges();
    }
}