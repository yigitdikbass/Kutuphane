using Core.DTOs;
using Core.Results;

namespace Business.Abstract;

public interface IPurchaseService
{
    DataResult<List<PurchaseDetailDto>> GetAll();
    DataResult<PurchaseDetailDto> GetById(int id);
    Task<Result> AddAsync(PurchaseCreateDto purchaseDto);
}