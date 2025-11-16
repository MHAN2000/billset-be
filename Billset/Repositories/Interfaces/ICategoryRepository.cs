using Billset.Models.DTOs.Categories;

namespace Billset.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<CategoryDto> Create(CreateCategoryDto category);
        Task<CategoryDto?> GetById(Guid id);
        Task<List<CategoryDto>> GetAll();
        Task<CategoryDto?> Update(Guid id, UpdateCategoryDto category);
        Task<CategoryDto?> Delete(Guid id);
    }
}
