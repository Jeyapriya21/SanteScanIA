using Microsoft.EntityFrameworkCore;
using SanteScan.Api.Data;
using SanteScan.Api.Models;
using SanteScan.Api.Services.Interfaces;

namespace SanteScan.Api.Services;

public class AnalysisService : IAnalysisService
{
    private readonly ApplicationDbContext _context;

    public AnalysisService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Analysis> CreateAnalysisAsync(string fileName, string? userId = null)
    {
        var analysis = new Analysis
        {
            FileName = fileName,
            UserId = string.IsNullOrEmpty(userId) ? null : Guid.Parse(userId), // Peut être null pour les invités
            Status = "Pending"
        };

        _context.Analyses.Add(analysis);
        await _context.SaveChangesAsync();
        return analysis;
    }

    public async Task<IEnumerable<Analysis>> GetUserHistoryAsync(string userId)
    {
        var userGuid = Guid.Parse(userId);
        return await _context.Analyses
            .Where(a => a.UserId == userGuid)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Analysis?> GetAnalysisByIdAsync(Guid id)
    {
        return await _context.Analyses.FindAsync(id);
    }
}