namespace SimpleTaskManagment.BLL.DTOs.Auth
{
    public record AuthResponse(
    string Token,
    string Name,
    string Email,
    string Role
);

}
