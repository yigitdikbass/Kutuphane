using Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers 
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

        [HttpGet("getallCategories")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _categoryService.GetAll();
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}