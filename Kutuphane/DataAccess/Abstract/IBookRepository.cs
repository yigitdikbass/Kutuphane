using Core.Entities;

namespace DataAccess.Abstract;

public interface IBookRepository
{
    List<Book> GetAll();
    Book? GetById(int id);
    void Add(Book book);
    void Update(Book book);
    void Delete(Book book);
}