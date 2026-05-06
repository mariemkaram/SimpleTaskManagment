using FluentResults;
using FluentValidation;
using SimpleTaskManagment.BLL.DTOs.Auth;
using SimpleTaskManagment.BLL.Helpers;
using SimpleTaskManagment.Domain.Interfaces;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Enums;

namespace SimpleTaskManagment.BLL.Services.Auth
{
    public class RegisterService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtHelper _jwtHelper;
        private readonly IValidator<RegisterRequest> _validator;

        public RegisterService(IUnitOfWork unitOfWork, JwtHelper jwtHelper, IValidator<RegisterRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _jwtHelper = jwtHelper;
            _validator = validator;
        }

        public async Task<Result<AuthResponse>> ExecuteAsync(RegisterRequest request)
        {
         
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => e.ErrorMessage));

            //check email uniqueness
            var existing = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (existing != null)
                return Result.Fail("Email is already registered");

            //create user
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

            // 4. Generate token and return
            var token = _jwtHelper.GenerateToken(user);
            return Result.Ok(new AuthResponse(token,
                                              user.Name,
                                              user.Email,
                                              user.Role.ToString()));
        }
    }
}
