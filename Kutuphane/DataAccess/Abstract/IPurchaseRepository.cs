using Core.Entities;

namespace DataAccess.Abstract;

public interface IPurchaseRepository
{
    List<Purchase> GetAll();
    Purchase? GetById(int id);
    List<Purchase> GetByBookId(int bookId);
    void Add(Purchase purchase);
    void Update(Purchase purchase);
    void Delete(Purchase purchase);
}