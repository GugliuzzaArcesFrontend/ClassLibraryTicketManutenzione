using System.ComponentModel.DataAnnotations;

namespace ClassLibraryTicketManutenzione.Dtos;
public class PostAzioneDto
{
    [Required]
    public int IdSegnalazione { get; set; }

    [MaxLength(255)]
    public string? Descrizione { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string NomeAzione { get; set; } = string.Empty;

    [Required]
    public DateOnly DataAzione { get; set; }

    [Required]
    public int IdStato { get; set; }
}
