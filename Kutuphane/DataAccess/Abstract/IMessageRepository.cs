using Core.Entities;
using System.Linq.Expressions;

namespace DataAccess.Abstract;

public interface IMessageRepository
{
    // Filtre alabilen GetAll metodu
    List<Message> GetAll(Expression<Func<Message, bool>> filter = null);

    // Yeni mesaj ekleme metodu
    void Add(Message message);
}