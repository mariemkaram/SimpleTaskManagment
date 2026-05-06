namespace SimpleTaskManagment.BLL.DTOs.User
{
    public record CreateUserRequest(
    string Name,
    string Email,
    string Password
);
}
