using Core.Entities;

namespace DataAccess.Abstract;

public interface IWishlistRepository
{
    List<Wishlist> GetAll();
    Wishlist? GetById(int id);
    void Add(Wishlist wishlist);
    void Delete(Wishlist wishlist);
}