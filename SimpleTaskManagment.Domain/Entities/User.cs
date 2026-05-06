

using SimpleTaskManagment.Domain.Enums;

namespace SimpleTaskManagment.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public UserRole Role { get; set; }
        public bool IsDeleted { get; set; }

        public List<TaskItem> Tasks { get; set; }
    }
}
