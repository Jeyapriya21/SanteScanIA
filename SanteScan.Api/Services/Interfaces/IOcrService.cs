namespace SanteScan.Api.Services.Interfaces
{
    public interface IOcrService
    {
        string ExtractText(string imagePath);
    }
}
