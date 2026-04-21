using SanteScan.Api.Models;
using SanteScan.Api.Services.Interfaces;
using SanteScan.Api.Data;

namespace SanteScan.Api.Services;

public class AnalysisWorkflow : IAnalysisWorkflow
{
    private readonly IOcrService _ocrService;
    private readonly IAiService _aiService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AnalysisWorkflow> _logger;

    public AnalysisWorkflow(
        IOcrService ocrService,
        IAiService aiService,
        ApplicationDbContext context,
        ILogger<AnalysisWorkflow> logger)
    {
        _ocrService = ocrService;
        _aiService = aiService;
        _context = context;
        _logger = logger;
    }

    public async Task<Analysis> ProcessNewUploadAsync(Stream fileStream, string fileName, string? userId = null)
    {
        _logger.LogInformation("Début du workflow pour : {FileName}", fileName);

        // 1. Sauvegarde temporaire pour Tesseract (nécessite un chemin physique)
        var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}_{fileName}");
        using (var fs = new FileStream(tempPath, FileMode.Create))
        {
            await fileStream.CopyToAsync(fs);
        }

        try
        {
            // 2. Étape OCR
            var extractedText = _ocrService.ExtractText(tempPath);
            if (string.IsNullOrWhiteSpace(extractedText))
                throw new Exception("Le document est illisible.");

            // 3. Étape IA (Ollama)
            var aiSummary = await _aiService.SummarizeReportAsync(extractedText);

            // 4. Création de l'entité et détermination du statut
            var analysis = new Analysis
            {
                FileName = fileName,
                UserId = string.IsNullOrEmpty(userId) ? null : Guid.Parse(userId),
                RawText = extractedText,
                AiSummary = aiSummary,
                // Logique simplifiée pour le statut (peut être enrichie par l'IA)
                Status = aiSummary.Contains("attention") || aiSummary.Contains("surveiller") ? "Warning" : "Success",
                CreatedAt = DateTime.UtcNow
            };

            // 5. Persistance
            _context.Analyses.Add(analysis);
            await _context.SaveChangesAsync();

            return analysis;
        }
        finally
        {
            // Nettoyage impératif du fichier temporaire
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }
    }
}