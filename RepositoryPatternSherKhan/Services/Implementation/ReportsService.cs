using RepositoryPatternSherKhan.DTOs;
using RepositoryPatternSherKhan.Repositories.Interfaces;
using RepositoryPatternSherKhan.Services.Interfaces;

namespace RepositoryPatternSherKhan.Services.Implementation
{
    public class ReportsService : IReportsService
    {
        IReportsRepository reportsRepository;

        public ReportsService(IReportsRepository reportsRepository)
        {
            this.reportsRepository = reportsRepository;
        }

        public async Task<List<BalanceSheetDTO>> BalanceSheetData(DateTime From, DateTime To)
        {
            return await reportsRepository.BalanceSheet(From, To);
        }

    }
}
