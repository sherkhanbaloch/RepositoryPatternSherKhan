using RepositoryPatternSherKhan.Models;

namespace RepositoryPatternSherKhan.Services.Interfaces
{
    public interface IExpenseService
    {
        Task<List<Expense>> GetAllExpensesAsync();
        Task<Expense> GetExpenseByIdAsync(int id);
        Task AddExpenseAsync(Expense expense);
        Task UpdateExpenseAsync(int id, Expense expense);
        Task DeleteExpenseAsync(int id);

    }
}
