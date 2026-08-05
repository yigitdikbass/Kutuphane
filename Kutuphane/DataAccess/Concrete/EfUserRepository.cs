using Core.Entities;
using DataAccess.Abstract;
using Microsoft.Data.SqlClient; // Parametreler için
using Microsoft.EntityFrameworkCore; 

namespace DataAccess.Concrete;

public class EfUserRepository : IUserRepository
{
    private readonly LibraryDbContext _context;

    public EfUserRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<User> GetAll() => _context.Users.ToList();
    public User GetById(int id) => _context.Users.Find(id);
    public void Add(User user) { _context.Users.Add(user); _context.SaveChanges(); }
    public void Update(User user) { _context.Users.Update(user); _context.SaveChanges(); }
    public void Delete(User user) { _context.Users.Remove(user); _context.SaveChanges(); }

    public User GetByEmail(string email)
    {
        return _context.Users
            .FirstOrDefault(u => u.Email == email);
    }
}