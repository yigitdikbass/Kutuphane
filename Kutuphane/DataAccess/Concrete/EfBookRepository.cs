using DataAccess.Abstract;
using Core.Entities;
namespace DataAccess.Concrete;

public class EfBookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public EfBookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<Book> GetAll() => _context.Books.ToList();

    public Book? GetById(int id) => _context.Books.FirstOrDefault(b => b.Id == id);

    public void Add(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    public void Update(Book book)
    {
        _context.Books.Update(book);
        _context.SaveChanges();
    }

    public void Delete(Book book)
    {
        _context.Books.Remove(book);
        _context.SaveChanges();
    }
}