using SanteScan.Api.Models;

namespace SanteScan.Api.Services.Interfaces
{
    public interface IAnalysisService
    {
        Task<Analysis> CreateAnalysisAsync(string fileName, string? userId = null);
        Task<IEnumerable<Analysis>> GetUserHistoryAsync(string userId);
        Task<Analysis?> GetAnalysisByIdAsync(Guid id);
    }
}
