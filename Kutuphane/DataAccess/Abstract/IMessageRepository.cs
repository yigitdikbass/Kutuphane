using Core.Entities;
using System.Linq.Expressions;

namespace DataAccess.Abstract;

public interface IMessageRepository
{
    List<Message> GetAll(Expression<Func<Message, bool>> filter = null);

    void Add(Message message);
}