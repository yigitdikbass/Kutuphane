using Core.Entities;

namespace DataAccess.Abstract;

public interface IUserRepository
{
    List<User> GetAll();
    User GetById(int id);
    void Add(User user);
    void Update(User user);
    void Delete(User user);
    User GetByEmail(string email); // Auth için kritik metot
}