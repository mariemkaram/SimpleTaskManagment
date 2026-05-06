using FluentResults;
using FluentValidation;
using SimpleTaskManagment.BLL.DTOs.User;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Enums;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.BLL.Services.User
{
    public class CreateUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateUserRequest> _validator;

        public CreateUserService(
            IUnitOfWork unitOfWork,
            IValidator<CreateUserRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<Result<UserDto>> ExecuteAsync(CreateUserRequest request)
        {

            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => e.ErrorMessage));


            //check email
            var existing = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (existing != null)
                return Result.Fail("Email is already registered");

            var user = new Domain.Entities.User
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = UserRole.User,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return Result.Ok(new UserDto(user.Id,
            user.Name,
            user.Email,
            user.Role.ToString(),
            user.CreatedAt));
        }


    }
}
