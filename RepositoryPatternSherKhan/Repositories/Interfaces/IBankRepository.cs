using RepositoryPatternSherKhan.Models;

namespace RepositoryPatternSherKhan.Repositories.Interfaces
{
    public interface IBankRepository
    {
        public Task<List<Bank>> GetAllBanksAsync();
        public Task<Bank> GetBankByIdAsync(int id);
        public Task AddBankAsync(Bank bank);
        public Task UpdateBankAsync(int id, Bank bank);
        public Task DeleteBankAsync(int id);
    }
}
