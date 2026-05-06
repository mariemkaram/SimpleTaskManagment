using SimpleTaskManagment.DAL.Persistance;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Interfaces;

namespace SimpleTaskManagment.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public ITaskRepository Tasks { get; }
        public IUserRepository Users { get; }


        public UnitOfWork(
            AppDbContext context,
              ITaskRepository taskRepository,
             IUserRepository userRepository)
        {
            _context = context;
            Tasks = taskRepository;
            Users = userRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
