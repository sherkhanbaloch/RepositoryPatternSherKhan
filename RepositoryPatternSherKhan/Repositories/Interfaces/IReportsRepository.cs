using RepositoryPatternSherKhan.DTOs;

namespace RepositoryPatternSherKhan.Repositories.Interfaces
{
    public interface IReportsRepository
    {
        public Task<List<BalanceSheetDTO>> BalanceSheet(DateTime From, DateTime To);
    }
}
