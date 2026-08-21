using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using RepositoryPatternSherKhan.Data;
using RepositoryPatternSherKhan.Models;
using RepositoryPatternSherKhan.Repositories.Interfaces;

namespace RepositoryPatternSherKhan.Repositories.Implementation
{
    public class BankRepository : IBankRepository
    {
        AppDbContext db;

        public BankRepository(AppDbContext db)
        {
            this.db = db;
        }

        public async Task AddBankAsync(Bank bank)
        {
            await db.Tbl_Banks.AddAsync(bank);
            await db.SaveChangesAsync();
        }

        public async Task DeleteBankAsync(int id)
        {
            var bank = await db.Tbl_Banks.FindAsync(id);

            if (bank != null)
            {
                db.Remove(bank);
                await db.SaveChangesAsync();
            }
        }

        public async Task<List<Bank>> GetAllBanksAsync()
        {
            var data = await db.Tbl_Banks.ToListAsync();
            return data;
        }

        public async Task<Bank> GetBankByIdAsync(int id)
        {
            var data = await db.Tbl_Banks.FirstOrDefaultAsync(x => x.Id == id);

            if (data != null)
            {
                return data;
            }

            return null;
        }

        public async Task UpdateBankAsync(int id, Bank bank)
        {
            var data = db.Tbl_Banks.FirstOrDefault(x => x.Id == id);

            if (data != null)
            {
                data.BankName = bank.BankName;
                data.AccountNumber = bank.AccountNumber;

                db.Tbl_Banks.Update(data);
                await db.SaveChangesAsync();
            }
        }
    }
}
