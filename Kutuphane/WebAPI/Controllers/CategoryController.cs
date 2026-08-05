using Business.Abstract; // ICategoryService'in olduğu namespace
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers // Kendi Controller namespace'ine göre ayarla
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Angular tarafındaki getCategories() metodunun istek attığı endpoint: api/categories/getallCategories
        [HttpGet("getallCategories")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _categoryService.GetAll();
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}