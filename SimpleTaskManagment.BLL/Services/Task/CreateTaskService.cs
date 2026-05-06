using FluentResults;
using FluentValidation;
using SimpleTaskManagment.BLL.DTOs.Task;
using SimpleTaskManagment.BLL.Queue;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Enums;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.BLL.Services.TaskService
{
    public class CreateTaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITaskQueue _taskQueue;
        private readonly IValidator<CreateTaskRequest> _validator;

        public CreateTaskService(
            IUnitOfWork unitOfWork,
            ITaskQueue taskQueue,
            IValidator<CreateTaskRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _taskQueue = taskQueue;
            _validator = validator;
        }

        public async Task<Result<TaskDto>> ExecuteAsync(
            CreateTaskRequest request, Guid userId)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => e.ErrorMessage));


            var isDuplicate = await _unitOfWork.Tasks.ExistsTitleTodayAsync(userId, request.Title);
            if (isDuplicate)
                return Result.Fail("A task with the same title already exists for today");

        
            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Status = TaskItemStatus.Pending,
                Priority = request.Priority,
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            //backgroundService
            _taskQueue.Enqueue(task.Id);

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
