using FluentResults;
using SimpleTaskManagment.BLL.DTOs.Task;
using SimpleTaskManagment.BLL.Services.Task;
using SimpleTaskManagment.Domain.Interfaces;
using SimpleTaskManagment.Domain.Interfaces.Cache;
using System.Text.Json;

namespace SimpleTaskManagment.BLL.Services.Task
{

    public class GetTaskByIdService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;
        public GetTaskByIdService(IUnitOfWork unitOfWork, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;

        }

        public async Task<Result<TaskDto>> ExecuteAsync(Guid taskId, Guid userId)
        {

            var cacheKey = $"task:{taskId}";

            //firstly check cache for the task data
            var cached = await _cache.GetAsync(cacheKey);
            if (cached != null)
            {
                var cachedTask = JsonSerializer.Deserialize<TaskDto>(cached);

                // Ownership check even on cached data
                if (cachedTask!.UserId != userId)
                    return Result.Fail("You do not have access to this task");

                return Result.Ok(cachedTask);
            }



            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);

            if (task == null)
                return Result.Fail("Task not found");

            //check task ownership
            if (task.UserId != userId)
                return Result.Fail("You do not have access to this task");


            await _cache.SetAsync(
           cacheKey,
           JsonSerializer.Serialize(new TaskDto(task.Id,
            task.Title,
            task.Description,
            task.Status.ToString(),
            task.Priority.ToString(),
            task.CreatedAt,
            task.UserId)),
           TimeSpan.FromMinutes(5));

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
