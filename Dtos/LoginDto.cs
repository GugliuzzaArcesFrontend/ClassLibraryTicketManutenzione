using System.ComponentModel.DataAnnotations;

namespace ClassLibraryTicketManutenzione.Dtos;

public class LoginDto
{
    [Required, 
        EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required,
        ] //dovrei creare una regex per caratteri non consentiti
    public string Password { get; set; } = string.Empty;
}
