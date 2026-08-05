using Core.DTOs;
using Core.Results;

namespace Business.Abstract;

public interface IWishlistService
{
    DataResult<List<WishlistDetailDto>> GetAll();
    Task<Result> AddAsync(WishlistCreateDto wishlistDto);
    Task<Result> DeleteAsync(int id);
}