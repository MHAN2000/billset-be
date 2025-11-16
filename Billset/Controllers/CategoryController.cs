using Billset.Models.DTOs.Categories;
using Billset.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Billset.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<CategoryDto> categories = await categoryRepository.GetAll();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto request)
        {
            CategoryDto category = await categoryRepository.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            CategoryDto? category = await categoryRepository.GetById(id);
            if (category == null) return NotFound();

            return Ok(category);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateCategoryDto request)
        {
            CategoryDto? category = await categoryRepository.Update(id, request);
            if (category == null) return NotFound();
            return Ok(category);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            CategoryDto? category = await categoryRepository.Delete(id);
            if (category == null) return NotFound();

            return Ok(category);
        }
    }
}
