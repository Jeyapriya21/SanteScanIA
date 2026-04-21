namespace SanteScan.Api.Services.Interfaces
{
    public interface IAiService
    {
        Task<string> SummarizeReportAsync(string rawText);
    }
}
