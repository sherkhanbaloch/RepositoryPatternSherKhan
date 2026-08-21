using RepositoryPatternSherKhan.Models;

namespace RepositoryPatternSherKhan.Services.Interfaces
{
    public interface IIncomeService
    {
        Task<List<Income>> GetAllIncomeAsync();

        public Task<Income> GetIncomeByIdAsync(int id);

        public Task AddIncomeAsync(Income income);
        public Task UpdateIncomeAsync(int Id, Income income);

        public Task DeleteIncomeAsync(int id);
    }
}
