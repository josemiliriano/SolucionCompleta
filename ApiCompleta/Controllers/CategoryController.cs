using Application.Categoria;
using Application.Categoria.Dto;
using Domain.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCompleta.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryAppService _categoryAppService;
        public CategoryController(ICategoryAppService categoryAppService)
        {
            _categoryAppService = categoryAppService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _categoryAppService.GetAll();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _categoryAppService.GetById(id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }

        [HttpPost]
        public IActionResult Add(Category category)
        {
            _categoryAppService.Add(category);
            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, CategoryDto dto)
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description
            };

            var result = _categoryAppService.UpdateCategory(id, category);

            if (!result)
                return NotFound();

            var updatedCategory = _categoryAppService.GetById(id);

            return Ok(updatedCategory);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var category = _categoryAppService.GetById(id);

            if (category == null)
                return NotFound();

            _categoryAppService.DeleteCategory(id);

            return Ok(category);
        }


    }
}