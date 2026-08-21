using Microsoft.EntityFrameworkCore;
using RepositoryPatternSherKhan.Data;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Interfaces;

namespace RepositoryPatternSherKhan.Repositories.Implementation
{
    public class CategoryRepository : ICategoryRepository
    {
        AppDbContext db;

        public CategoryRepository(AppDbContext db)
        {
            this.db = db;
        }

        public async Task AddCategoryAsync(Category category)
        {
            await db.Tbl_Categories.AddAsync(category);
            await db.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await db.Tbl_Categories.FindAsync(id);

            if (category != null)
            {
                db.Tbl_Categories.Remove(category);
                await db.SaveChangesAsync();
            }
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var categories = await db.Tbl_Categories.ToListAsync();
            return categories;
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            var category = await db.Tbl_Categories.FindAsync(id);

            if (category != null)
            {
                return category;
            }

            return null;
        }

        public async Task<string> GetNextCategoryNumber()
        {
            var data = await db.Tbl_Categories
                .Where(x => !string.IsNullOrEmpty(x.CategoryNumber))
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            if (data == null)
                return "Cat-0001";

            if (int.TryParse(data.CategoryNumber.Replace("Cat-", ""), out int number))
            {
                return $"Cat-{number + 1:D4}";
            }

            return "Cat-0001";
        }

        public async Task<int> GetTotalCategories()
        {
            return await db.Tbl_Categories.CountAsync();
        }

        public async Task UpdateCategoryAsync(int id, Category category)
        {
            var categoryToUpdate = await db.Tbl_Categories.FindAsync(id);

            if (categoryToUpdate != null)
            {
                db.Tbl_Categories.Update(category);
                await db.SaveChangesAsync();
            }
        }
    }
}
