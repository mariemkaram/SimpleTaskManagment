using SimpleTaskManagment.Domain.Enums;

namespace SimpleTaskManagment.BLL.DTOs.Task
{
    public record CreateTaskRequest(
    string Title,
    string Description,
    TaskPriority Priority
);
}
