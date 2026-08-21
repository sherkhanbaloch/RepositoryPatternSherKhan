using RepositoryPatternSherKhan.DTOs;
using RepositoryPatternSherKhan.Repositories.Interfaces;
using RepositoryPatternSherKhan.Services.Interfaces;
using RepositoryPatternSherKhan.ViewModels;

namespace RepositoryPatternSherKhan.Services.Implementation
{
    public class DashboardService : IDashboardService
    {
        IIncomeRepository incomeRepository;
        IExpenseRepository expenseRepository;
        ICategoryRepository categoryRepository;


        public DashboardService(IIncomeRepository incomeRepository, IExpenseRepository expenseRepository, IReportsRepository reportsRepository, ICategoryRepository categoryRepository)
        {
            this.incomeRepository = incomeRepository;
            this.expenseRepository = expenseRepository;
            this.categoryRepository = categoryRepository;
        }

        public async Task<DashboardVM> DashboardData()
        {
            decimal current = await incomeRepository.GetTotalIncomeAsync() - await expenseRepository.GetTotalExpensesAsync();

            return new DashboardVM
            {
                TotalIncome = await incomeRepository.GetTotalIncomeAsync(),
                TotalExpenses = await expenseRepository.GetTotalExpensesAsync(),
                CurrentBalance = current,
                TotalCategories = await categoryRepository.GetTotalCategories()
            };
        }
    }
}
