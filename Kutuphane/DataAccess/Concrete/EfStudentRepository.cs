using Core.Entities;
using DataAccess.Abstract;

namespace DataAccess.Concrete;

public class EfStudentRepository : IStudentRepository
{
    private readonly LibraryDbContext _context;

    public EfStudentRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<Student> GetAll() => _context.Students.ToList();

    public Student GetById(int id) => _context.Students.FirstOrDefault(s => s.Id == id);

    // Yeni eklenen metot: UserId deðerine göre öðrenci kaydýný bulur
    public Student GetByUserId(int userId) => _context.Students.FirstOrDefault(s => s.UserId == userId);

    public void Add(Student student)
    {
        _context.Students.Add(student);
        _context.SaveChanges();
    }

    public void Update(Student student)
    {
        _context.Students.Update(student);
        _context.SaveChanges();
    }

    public void Delete(Student student)
    {
        _context.Students.Remove(student);
        _context.SaveChanges();
    }
}