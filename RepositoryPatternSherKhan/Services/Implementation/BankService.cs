using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Interfaces;
using RepositoryPatternSherKhan.Services.Interfaces;

namespace RepositoryPatternSherKhan.Services.Implementation
{
    public class BankService : IBankService
    {
        IBankRepository repository;

        public BankService(IBankRepository repository)
        {
            this.repository = repository;
        }

        public async Task AddBankAsync(Bank bank)
        {
            await repository.AddBankAsync(bank);
        }

        public async Task DeleteBankAsync(int id)
        {
            await repository.DeleteBankAsync(id);
        }

        public async Task<List<Bank>> GetAllBanksAsync()
        {
            return await repository.GetAllBanksAsync();
        }

        public async Task<Bank> GetBankByIdAsync(int id)
        {
            return await repository.GetBankByIdAsync(id);
        }

        public async Task UpdateBankAsync(int id, Bank bank)
        {
            await repository.UpdateBankAsync(id, bank);
        }
    }
}
