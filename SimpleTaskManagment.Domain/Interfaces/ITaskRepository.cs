using SimpleTaskManagment.Domain.Entities;

namespace SimpleTaskManagment.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(Guid id);
        Task<IEnumerable<TaskItem>> GetByUserIdAsync(Guid userId);
        Task AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task<bool> ExistsTitleTodayAsync(Guid userId, string title); 
    }
}
