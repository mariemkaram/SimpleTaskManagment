using FluentResults;
using SimpleTaskManagment.BLL.DTOs.User;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.BLL.Services.User
{
    public class GetProfileService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProfileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<UserDto>> ExecuteAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return Result.Fail("User not found");

            return Result.Ok(new UserDto(user.Id,
            user.Name,
            user.Email,
            user.Role.ToString(),
            user.CreatedAt));
        }
    }
}
