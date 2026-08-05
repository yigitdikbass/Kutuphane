using Core.Entities;
using Core.Results;

public interface ICategoryService
{
    DataResult<List<Category>> GetAll();
}