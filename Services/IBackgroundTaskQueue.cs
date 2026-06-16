using _2_maf_workflow.Models;

namespace _2_maf_workflow.Services
{
    public interface IBackgroundTaskQueue
    {
        ValueTask QueueBackgroundWorkItemAsync(ResumeInput item);
        ValueTask<ResumeInput> DequeueAsync(CancellationToken cancellationToken);   
    }
}