using RepositoryPatternSherKhan.Models;

namespace RepositoryPatternSherKhan.Services.Interfaces
{
    public interface IBankService
    {
        public Task<List<Bank>> GetAllBanksAsync();
        public Task<Bank> GetBankByIdAsync(int id);
        public Task AddBankAsync(Bank bank);
        public Task UpdateBankAsync(int id, Bank bank);
        public Task DeleteBankAsync(int id);
    }
}
