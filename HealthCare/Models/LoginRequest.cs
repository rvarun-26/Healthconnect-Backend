public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
   
    public string? Specialization { get; set; }
    public string Role { get; set; } = string.Empty;
}
