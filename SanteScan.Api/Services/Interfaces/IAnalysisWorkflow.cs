using SanteScan.Api.Models;

namespace SanteScan.Api.Services.Interfaces
{
    public interface IAnalysisWorkflow
    {
        // Méthode principale qui coordonne tout le processus
        Task<Analysis> ProcessNewUploadAsync(Stream fileStream, string fileName, string? userId = null);
    }
}
