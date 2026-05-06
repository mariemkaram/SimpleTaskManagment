using FluentResults;
using FluentValidation;
using SimpleTaskManagment.BLL.DTOs.Task;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Interfaces;
using SimpleTaskManagment.Domain.Interfaces.Cache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleTaskManagment.BLL.Services.TaskService
{
    public class UpdateTaskStatusService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;
        private readonly IValidator<UpdateTaskStatusRequest> _validator;

        public UpdateTaskStatusService(IUnitOfWork unitOfWork, IValidator<UpdateTaskStatusRequest> validator, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
            _cache=cache;
            
        }

        public async Task<Result<TaskDto>> ExecuteAsync(Guid taskId, UpdateTaskStatusRequest request, Guid userId)
        {
           
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => e.ErrorMessage));

           
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
                return Result.Fail("Task not found");

            //check task ownership
            if (task.UserId != userId)
                return Result.Fail("You do not have access to this task");

           
            task.Status = request.Status;
            await _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();


            await _cache.RemoveAsync($"task:{taskId}");

            return Result.Ok(new TaskDto(task.Id,
                task.Title,
                task.Description,
                task.Status.ToString(),
                task.Priority.ToString(),
                task.CreatedAt,
                task.UserId));
        }

      
    }
}
