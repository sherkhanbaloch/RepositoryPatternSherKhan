using RepositoryPatternSherKhan.Models;

namespace RepositoryPatternSherKhan.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        public Task<List<Category>> GetAllCategoriesAsync();
        public Task<Category> GetCategoryByIdAsync(int id);
        public Task AddCategoryAsync(Category category);
        public Task UpdateCategoryAsync(int id, Category category);
        public Task DeleteCategoryAsync(int id);
        public Task<int> GetTotalCategories();
        public Task<string> GetNextCategoryNumber();

    }
}
