using Core.Entities;
using Core.Results;

namespace Business.Abstract;

public interface ICategoryService
{
    Task<DataResult<List<Category>>> GetAll();
}