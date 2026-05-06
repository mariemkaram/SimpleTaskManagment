using FluentResults;
using FluentValidation;
using SimpleTaskManagment.BLL.DTOs.User;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleTaskManagment.BLL.Services.User
{
    public class GetAllUsersService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllUsersService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<UserDto>>> ExecuteAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();

            var dtos = users
                .Where(u => !u.IsDeleted)
                .Select(u=>new UserDto(
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Role.ToString(),
                    u.CreatedAt))
                .ToList();

            return Result.Ok(dtos);
        }
    }
}
