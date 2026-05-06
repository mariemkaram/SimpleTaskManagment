using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SimpleTaskManagment.Domain.Enums;
using SimpleTaskManagment.Domain.Interfaces;
using SimpleTaskManagment.Domain.Interfaces.Cache;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SimpleTaskManagment.BLL.Queue;

namespace SimpleTaskManagment.BLL.BackgroundServices
{
    public class TaskProcessingService : BackgroundService
    {
        private readonly ITaskQueue _taskQueue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TaskProcessingService> _logger;

        public TaskProcessingService(
            ITaskQueue taskQueue,
            IServiceScopeFactory scopeFactory,
            ILogger<TaskProcessingService> logger)
        {
            _taskQueue = taskQueue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("TaskProcessingService started");

            while (!stoppingToken.IsCancellationRequested)
            {
                //wait for next task ID from queue
                var taskId = await _taskQueue.DequeueAsync(stoppingToken);

                _logger.LogInformation("Processing task: {TaskId}", taskId);

                try
                {
                    await ProcessTaskAsync(taskId, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing task: {TaskId}", taskId);
                }
            }
        }

        private async Task ProcessTaskAsync(Guid taskId, CancellationToken ct)
        {
           

            using var scope = _scopeFactory.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var cache = scope.ServiceProvider.GetRequiredService<ICacheService>();

            var task = await unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning("Task not found: {TaskId}", taskId);
                return;
            }



            task.Status = TaskItemStatus.Inprograss;
            await unitOfWork.Tasks.UpdateAsync(task);
            await unitOfWork.SaveChangesAsync();
            await cache.RemoveAsync($"task:{taskId}");


            _logger.LogInformation("Task {TaskId} → InProgress", taskId);



            await Task.Delay(TimeSpan.FromSeconds(5), ct);



            task.Status = TaskItemStatus.Done;
            await unitOfWork.Tasks.UpdateAsync(task);
            await unitOfWork.SaveChangesAsync();
            await cache.RemoveAsync($"task:{taskId}");

            _logger.LogInformation("Task {TaskId} → Done", taskId);
        }
    }
}
