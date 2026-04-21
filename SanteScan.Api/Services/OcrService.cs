using Tesseract;
using SanteScan.Api.Services.Interfaces;

namespace SanteScan.Api.Services;

public class OcrService : IOcrService
{
    private readonly ILogger<OcrService> _logger;
    private readonly string _tessdataPath = "./tessdata"; // Dossier contenant les fichiers de langue

    public OcrService(ILogger<OcrService> logger)
    {
        _logger = logger;
    }

    public string ExtractText(string imagePath)
    {
        try
        {
            // Initialisation du moteur pour le Français ("fra")
            using var engine = new TesseractEngine(_tessdataPath, "fra", EngineMode.Default);
            using var img = Pix.LoadFromFile(imagePath);
            using var page = engine.Process(img);

            var text = page.GetText();
            _logger.LogInformation("OCR réussi pour le fichier : {Path}", imagePath);
            return text;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'OCR");
            throw new Exception("Impossible de lire le document.");
        }
    }
}