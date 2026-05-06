using Microsoft.EntityFrameworkCore;
using SimpleTaskManagment.DAL.Persistance;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.DAL.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Tasks.Where(t => t.UserId == userId).ToListAsync();
        }

        public async Task AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
        }

        public async Task UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
        }

        public async Task<bool> ExistsTitleTodayAsync(Guid userId, string title)
        {
            var today = DateTime.UtcNow.Date;

            return await _context.Tasks.AnyAsync(t =>
                t.UserId == userId &&
                t.Title == title &&
                t.CreatedAt.Date == today);
        }
    }
}
