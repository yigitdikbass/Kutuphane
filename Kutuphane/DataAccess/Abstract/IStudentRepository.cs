using Core.Entities;

namespace DataAccess.Abstract;

public interface IStudentRepository
{
    List<Student> GetAll();
    Student GetById(int id);
    Student GetByUserId(int userId); // Yeni eklenen metot (UserId ile Student bulma)
    void Add(Student student);
    void Update(Student student);
    void Delete(Student student);
}