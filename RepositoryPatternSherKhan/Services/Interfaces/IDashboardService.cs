using RepositoryPatternSherKhan.DTOs;
using RepositoryPatternSherKhan.ViewModels;

namespace RepositoryPatternSherKhan.Services.Interfaces
{
    public interface IDashboardService
    {
        public Task<DashboardVM> DashboardData();
        
    }
}
