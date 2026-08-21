using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Interfaces;
using RepositoryPatternSherKhan.Services.Interfaces;

namespace RepositoryPatternSherKhan.Services.Implementation
{
    public class IncomeService : IIncomeService
    {
        IIncomeRepository repository;

        public IncomeService(IIncomeRepository repository)
        {
            this.repository = repository;
        }

        public async Task AddIncomeAsync(Income income)
        {
            await this.repository.AddIncomeAsync(income);
        }

        public async Task DeleteIncomeAsync(int id)
        {
            await this.repository.DeleteIncomeAsync(id);
        }

        public async Task<List<Income>> GetAllIncomeAsync()
        {
            return await this.repository.GetAllIncomeAsync();
        }

        public async Task<Income> GetIncomeByIdAsync(int id)
        {
            return await this.repository.GetIncomeByIdAsync(id);
        }

        public async Task UpdateIncomeAsync(int Id, Income income)
        {
            await this.repository.UpdateIncomeAsync(Id, income);
        }
    }
}
