using FluentResults;
using SimpleTaskManagment.Domain.Enums;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.BLL.Services.User
{
    public class DeleteUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> ExecuteAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return Result.Fail("User not found");

            //can't delete the admin
            if (user.Role == UserRole.Admin)
                return Result.Fail("Admin user cannot be deleted");


            user.IsDeleted = true;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return Result.Ok();
        }
    }
}
