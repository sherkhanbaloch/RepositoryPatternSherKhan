using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Interfaces;
using RepositoryPatternSherKhan.Services.Interfaces;

namespace RepositoryPatternSherKhan.Services.Implementation
{
    public class CategoryService : ICategoryService
    {

        ICategoryRepository repository;

        public CategoryService(ICategoryRepository repository)
        {
            this.repository = repository;
        }

        public async Task AddCategoryAsync(Category category)
        {
            await repository.AddCategoryAsync(category);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await repository.DeleteCategoryAsync(id);
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
           var categories = await repository.GetAllCategoriesAsync();
            return categories;
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            var category = await repository.GetCategoryByIdAsync(id);
            return category;
        }

        public async Task<string> GetNextCategoryNumber()
        {
            return await repository.GetNextCategoryNumber();
        }

        public Task<int> GetTotalCategories()
        {
            return repository.GetTotalCategories();
        }

        public async Task UpdateCategoryAsync(int id, Category category)
        {
            await repository.UpdateCategoryAsync(id, category);
        }
    }
}
