using Core.Entities;
using Core.Results;
using System.Collections.Generic;

public class CategoryManager : ICategoryService
{
    private readonly ICategoryRepository _categoryDal; // Kendi Data Access katmanı arayüzün

    public CategoryManager(ICategoryRepository categoryDal)
    {
        _categoryDal = categoryDal;
    }

    public DataResult<List<Category>> GetAll()
    {
        return new DataResult<List<Category>>(_categoryDal.GetAll(), true, "Kategoriler listelendi.");
    }
}