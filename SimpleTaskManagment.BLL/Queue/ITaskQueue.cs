namespace SimpleTaskManagment.BLL.Queue
{
    public interface ITaskQueue
    {
        void Enqueue(Guid taskId);
        Task<Guid> DequeueAsync(CancellationToken ct);
    }
}
