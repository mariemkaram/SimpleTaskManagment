using FluentResults;
using SimpleTaskManagment.BLL.DTOs.Task;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.BLL.Services.TaskService
{
    public class GetAllTasksService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllTasksService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<TaskDto>>> ExecuteAsync(Guid userId)
        {
            var tasks = await _unitOfWork.Tasks.GetByUserIdAsync(userId);

         
            var sorted = tasks
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.CreatedAt)
                .Select(u => new TaskDto(
                        u.Id,
                        u.Title,
                        u.Description,
                        u.Status.ToString(),
                        u.Priority.ToString(),
                        u.CreatedAt,
                        u.UserId))
                .ToList();

            return Result.Ok(sorted);
        }
    }
}
