using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SimpleTaskManagment.BLL.Queue
{
    public class TaskQueue : ITaskQueue
    {
        private readonly Channel<Guid> _channel =
            Channel.CreateUnbounded<Guid>();

        public void Enqueue(Guid taskId) =>
            _channel.Writer.TryWrite(taskId);

        public async Task<Guid> DequeueAsync(CancellationToken ct) =>
            await _channel.Reader.ReadAsync(ct);
    }
}
