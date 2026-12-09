namespace ClassLibraryTicketManutenzione.Dtos;

public class LoginResponseDto
{
    public OutputUtenzaDto Utenza { get; set; } = default!;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public int ExpiresIn { get; set; }
    public DateTime RefreshExpiresAt { get; set; }
    public string Message { get; set; } = string.Empty;
}
