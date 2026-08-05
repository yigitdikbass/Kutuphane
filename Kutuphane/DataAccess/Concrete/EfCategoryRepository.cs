using Core.Entities;
using DataAccess.Concrete;

using System.Collections.Generic;
using System.Linq;

public class EfCategoryRepository : ICategoryRepository
{
    private readonly LibraryDbContext _context;

    public EfCategoryRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<Category> GetAll()
    {
        return _context.Categories.ToList();
    }

    public Category GetById(int id)
    {
        return _context.Categories.Find(id);
    }

    public void Add(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
    }

    public void Update(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
    }

    public void Delete(Category category)
    {
        _context.Categories.Remove(category);
        _context.SaveChanges();
    }
}