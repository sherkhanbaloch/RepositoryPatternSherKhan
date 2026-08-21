using Microsoft.EntityFrameworkCore;
using RepositoryPatternSherKhan.Data;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Interfaces;

namespace RepositoryPatternSherKhan.Repositories.Implementation
{
    public class IncomeRepository : IIncomeRepository
    {
        private readonly AppDbContext db;

        public IncomeRepository(AppDbContext db)
        {
            this.db = db;
        }

        public async Task AddIncomeAsync(Income income)
        {
            await db.Tbl_Income.AddAsync(income);
            await db.SaveChangesAsync();
        }

        public async Task DeleteIncomeAsync(int id)
        {
            var income = await db.Tbl_Income.FindAsync(id);

            if (income != null)
            {
                db.Tbl_Income.Remove(income);
                await db.SaveChangesAsync();
            }
        }

        public async Task<List<Income>> GetAllIncomeAsync()
        {
            var incomes = await db.Tbl_Income.Include(x => x.Category).ToListAsync();
            return incomes;
        }

        public async Task<Income> GetIncomeByIdAsync(int id)
        {
            var income = await db.Tbl_Income.FindAsync(id);

            if (income != null)
            {
                return income;
            }

            return null;
        }

        public async Task<decimal> GetTotalIncomeAsync()
        {
            decimal totalIncome = await db.Tbl_Income.SumAsync(x => x.Amount);
            return totalIncome;
        }

        public async Task UpdateIncomeAsync(int Id, Income income)
        {
            var existingIncome = await db.Tbl_Income.FindAsync(Id);

            if (existingIncome != null)
            {
                existingIncome.Title = income.Title;
                existingIncome.Description = income.Description;
                existingIncome.Amount = income.Amount;
                existingIncome.Date = income.Date;
                existingIncome.CategoryId = income.CategoryId;

                db.Tbl_Income.Update(existingIncome);
                db.SaveChanges();
            }

        }
    }
}
