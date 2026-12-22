using System.ComponentModel.DataAnnotations;

namespace ClassLibraryTicketManutenzione.Dtos;

public class LoginDto
{
    [Required, 
        EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required,
        ] //TODO creare regex per criteri password o altra validazione
    public string Password { get; set; } = string.Empty;
}
