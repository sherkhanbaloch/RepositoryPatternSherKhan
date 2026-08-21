using RepositoryPatternSherKhan.DTOs;

namespace RepositoryPatternSherKhan.Services.Interfaces
{
    public interface IReportsService
    {
        Task<List<BalanceSheetDTO>> BalanceSheetData(DateTime From, DateTime To);
    }
}
