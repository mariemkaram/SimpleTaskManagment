using FluentResults;
using FluentValidation;
using SimpleTaskManagment.BLL.DTOs.Auth;
using SimpleTaskManagment.BLL.Helpers;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.BLL.Services.Auth
{
    public class LoginService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtHelper _jwtHelper;
        private readonly IValidator<LoginRequest> _validator;

        public LoginService(IUnitOfWork unitOfWork, JwtHelper jwtHelper, IValidator<LoginRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _jwtHelper = jwtHelper;
            _validator = validator;
        }

        public async Task<Result<AuthResponse>> ExecuteAsync(LoginRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);


            if (user == null || user.IsDeleted ||
                !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Result.Fail("Invalid email or password");

            // Generate token 
            var token = _jwtHelper.GenerateToken(user);


            return Result.Ok(new AuthResponse(token,
                                            user.Name,
                                            user.Email,
                                            user.Role.ToString()));
    }
    }
}
