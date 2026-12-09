using System.ComponentModel.DataAnnotations;

namespace ClassLibraryTicketManutenzione.Dtos;

public class RefreshRequestDto
{
    [Required]
    [MaxLength(200)]
    public string RefreshToken { get; set; } = string.Empty;
}