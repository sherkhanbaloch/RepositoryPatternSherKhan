using Microsoft.EntityFrameworkCore;
using RepositoryPatternSherKhan.Data;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Interfaces;

namespace RepositoryPatternSherKhan.Repositories.Implementation
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext db;

        public ExpenseRepository(AppDbContext db)
        {
            this.db = db;
        }

        public async Task AddExpenseAsync(Expense expense)
        {
            await db.Tbl_Expenses.AddAsync(expense);
            await db.SaveChangesAsync();
        }

        public async Task DeleteExpenseAsync(int id)
        {
            var expense = await db.Tbl_Expenses.FindAsync(id);

            if (expense != null)
            {
                db.Tbl_Expenses.Remove(expense);
                await db.SaveChangesAsync();
            }
        }

        public Task<List<Expense>> GetAllExpensesAsync()
        {
            var expenses = db.Tbl_Expenses.Include(x => x.Category).ToListAsync();
            return expenses;
        }

        public Task<Expense> GetExpenseByIdAsync(int id)
        {
            var expense = db.Tbl_Expenses.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
            return expense;
        }

        public async Task<decimal> GetTotalExpensesAsync()
        {
            var totalExpenses = await db.Tbl_Expenses.SumAsync(x => x.Amount);
            return totalExpenses;
        }

        public async Task UpdateExpenseAsync(Expense expense)
        {
            var existingExpense = await db.Tbl_Expenses.FindAsync(expense.Id);

            db.Tbl_Expenses.Update(expense);
            await db.SaveChangesAsync();

        }
    }
}
