using System.ComponentModel.DataAnnotations;

namespace SanteScan.Api.Models;

public class Analysis
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Lien vers l'utilisateur (Optionnel pour permettre l'usage sans inscription)
    public Guid? UserId { get; set; }

    public User? User { get; set; }

    // Métadonnées du fichier
    public string FileName { get; set; } = string.Empty;

    // Résultats
    public string? RawText { get; set; } // Texte brut extrait par l'OCR
    public string? AiSummary { get; set; } // Résumé vulgarisé par l'IA

    // Statut et Diagnostic visuel
    // Valeurs suggérées : "Pending", "Success" (Vert), "Warning" (Orange), "Critical" (Rouge)
    [Required]
    public string Status { get; set; } = "Pending";

    public bool IsAnalyzed => !string.IsNullOrEmpty(AiSummary);
}