using AutoMapper;
using Billset.Db;
using Billset.Models.Domain;
using Billset.Models.DTOs.Categories;
using Billset.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Billset.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly BillsetDbContext context;
        private readonly IMapper mapper;

        public CategoryRepository(BillsetDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<CategoryDto> Create(CreateCategoryDto createCategoryDto)
        {
            Category category = mapper.Map<Category>(createCategoryDto);
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            CategoryDto categoryDto = mapper.Map<CategoryDto>(category);
            return categoryDto;
        }

        public async Task<CategoryDto?> Delete(Guid id)
        {
            Category? category = await context.Categories.FindAsync(id);
            if (category == null) return null;

            category.DeletedAt = DateTime.Now;
            await context.SaveChangesAsync();

            CategoryDto categoryDto = mapper.Map<CategoryDto>(category);
            return categoryDto;
        }

        public async Task<List<CategoryDto>> GetAll()
        {
            List<Category> categories = await context.Categories.ToListAsync();
            List<CategoryDto> categoriesDto = mapper.Map<List<CategoryDto>>(categories);
            return categoriesDto;
        }

        public async Task<CategoryDto?> GetById(Guid id)
        {
            Category? category = await context.Categories.FindAsync(id);
            if (category == null) return null;

            CategoryDto categoryDto = mapper.Map<CategoryDto>(category);
            return categoryDto;
        }

        public async Task<CategoryDto?> Update(Guid id, UpdateCategoryDto category)
        {
            Category? foundCategory = await context.Categories.FindAsync(id);
            if (foundCategory == null) return null;

            foundCategory.Name = category.Name;

            await context.SaveChangesAsync();
            CategoryDto categoryDto = mapper.Map<CategoryDto>(foundCategory);
            return categoryDto;

        }
    }
}
