using SimpleTaskManagment.Domain.Enums;

namespace SimpleTaskManagment.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskItemStatus Status { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; }
    }
}
