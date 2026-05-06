using SimpleTaskManagment.Domain.Enums;

namespace SimpleTaskManagment.BLL.DTOs.Task
{
    public record UpdateTaskStatusRequest(
    TaskItemStatus Status
);
}
