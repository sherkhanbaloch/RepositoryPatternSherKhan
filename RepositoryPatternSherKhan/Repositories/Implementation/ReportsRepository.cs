using Microsoft.EntityFrameworkCore;
using RepositoryPatternSherKhan.Data;
using RepositoryPatternSherKhan.DTOs;
using RepositoryPatternSherKhan.Repositories.Interfaces;
using System.Data;
using System.Runtime.CompilerServices;

namespace RepositoryPatternSherKhan.Repositories.Implementation
{
    public class ReportsRepository : IReportsRepository
    {
        private readonly AppDbContext db;

        public ReportsRepository(AppDbContext db)
        {
            this.db = db;
        }

        public async Task<List<BalanceSheetDTO>> BalanceSheet(DateTime From, DateTime To)
        {
            var income = db.Tbl_Income.Where(x => x.Date >= From && x.Date <= To).Select(x => new
            {
                x.Date,
                x.Title,
                x.Description,
                Income = x.Amount,
                Expense = 0m,
            });

            var expenses = db.Tbl_Expenses.Where(x => x.Date >= From && x.Date <= To).Select(x => new
            {
                x.Date,
                x.Title,
                x.Description,
                Income = 0m,
                Expense = x.Amount,
            });

            var data = await income.Concat(expenses).OrderBy(x => x.Date).ToListAsync();

            var balanceSheet = new List<BalanceSheetDTO>();

            decimal balance = 0m;

            foreach (var item in data)
            {
                balance += item.Income - item.Expense;
                balanceSheet.Add(new BalanceSheetDTO
                {
                    Date = item.Date,
                    Title = item.Title,
                    Description = item.Description,
                    Income = item.Income,
                    Expense = item.Expense,
                    Balance = balance
                });
            }

            return balanceSheet;
        }
    }
}
