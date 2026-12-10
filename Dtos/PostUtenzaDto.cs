using System.ComponentModel.DataAnnotations;

namespace ClassLibraryTicketManutenzione.Dtos;

public class PostUtenzaDto
{
 
    public int? Id { get; set; }

    [Required]
    [Range(0,3, ErrorMessage = "Ruolo non valido")]
    public int IdRuolo { get; set; }

    [Required]
    [RegularExpression(@"^[A-ZÀ-ÖØ-Ýa-zà-öø-ÿ]+(?:[-'\s][A-ZÀ-ÖØ-Ýa-zà-öø-ÿ]+)*$",
        ErrorMessage = "Il cognome può contenere solo lettere, spazi e apostrofi.")]
    public string Cognome { get; set; } = string.Empty;

    [Required]
    [RegularExpression(
    @"^[A-ZÀ-ÖØ-Ýa-zà-öø-ÿ]+(?:[-'\s][A-ZÀ-ÖØ-Ýa-zà-öø-ÿ]+)*$",
    ErrorMessage = "Il nome può contenere solo lettere separate da spazi, apostrofi o trattini.")]
    public string Nome { get; set; } = string.Empty;

    [Required,
        StringLength(16, MinimumLength = 16),
        RegularExpression(@"(?i)^[A-Z]{6}[0-9]{2}[A-Z][0-9]{2}[ABCDEHLMPRST][0-9]{3}[A-Z]$")]
    public string CodiceFiscale { get; set; } = string.Empty;

    [Required,
        EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(24)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8}$",
         ErrorMessage = "La password dev'essere compresa fra 8 e 24 caratteri, e contenere almeno una maiuscola, una minuscola e una cifra")]
    public string Password {  get; set; } = string.Empty;
}