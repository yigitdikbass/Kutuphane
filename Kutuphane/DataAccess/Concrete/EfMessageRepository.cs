using Core.Entities;
using DataAccess.Abstract;
using System.Linq.Expressions;

namespace DataAccess.Concrete;

public class EfMessageRepository : IMessageRepository
{
    private readonly LibraryDbContext _context;

    public EfMessageRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<Message> GetAll(Expression<Func<Message, bool>> filter = null)
    {
        // Eğer filtre gönderilmemişse tümünü getir, gönderilmişse filtreleyip getir
        return filter == null
            ? _context.Messages.ToList()
            : _context.Messages.Where(filter).ToList();
    }

    public void Add(Message message)
    {
        // Mesajı veritabanına ekle ve kaydet
        _context.Messages.Add(message);
        _context.SaveChanges();
    }
}