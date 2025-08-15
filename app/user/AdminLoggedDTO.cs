namespace MinimalApi.User;

public record AdminLoggedDTO
{
    public string Email { get; set; } = default!;
    public string Perfil { get; set; } = default!;
    public string Token { get; set; } = default!;
}