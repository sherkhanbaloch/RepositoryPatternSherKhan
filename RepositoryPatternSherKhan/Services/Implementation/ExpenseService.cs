using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Implementation;
using RepositoryPatternSherKhan.Repositories.Interfaces;
using RepositoryPatternSherKhan.Services.Interfaces;

namespace RepositoryPatternSherKhan.Services.Implementation
{
    public class ExpenseService : IExpenseService
    {
        IExpenseRepository repository;

        public ExpenseService(IExpenseRepository repository)
        {
            this.repository = repository;
        }

        public async Task AddExpenseAsync(Expense expense)
        {
           await repository.AddExpenseAsync(expense);
        }

        public async Task DeleteExpenseAsync(int id)
        {
            await repository.DeleteExpenseAsync(id);
        }

        public async Task<List<Expense>> GetAllExpensesAsync()
        {
           return await repository.GetAllExpensesAsync();
        }

        public async Task<Expense> GetExpenseByIdAsync(int id)
        {
            return await repository.GetExpenseByIdAsync(id);
        }

        public async Task UpdateExpenseAsync(int id, Expense expense)
        {
            await repository.UpdateExpenseAsync(expense);
        }
    }
}
