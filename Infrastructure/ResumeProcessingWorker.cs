using _2_maf_workflow.Models;
using _2_maf_workflow.Services;


namespace _2_maf_workflow.Infrastructure
{
    public class ResumeProcessingWorker:BackgroundService
    {
        private readonly IBackgroundTaskQueue _taskQueue;
        // במקום להזריק את ה-Orchestrator ישירות, מזריקים את ה-Provider של ה-DI
        private readonly IServiceProvider _serviceProvider;

        public ResumeProcessingWorker(
            IBackgroundTaskQueue taskQueue,
            IServiceProvider serviceProvider)
        {
            _taskQueue = taskQueue ?? throw new ArgumentNullException(nameof(taskQueue));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // 1. משיכת משימה מהתור
                var resumeInput = await _taskQueue.DequeueAsync(stoppingToken);

                try
                {
                    // 2. יצירת Scope זמני ספציפית עבור המשימה הנוכחית
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        // 3. שליפת ה-Orchestrator מתוך ה-Scope הזמני שנוצר
                        var orchestrator = scope.ServiceProvider.GetRequiredService<ResumeTriageOrchestrator>();

                        // 4. הרצת ה-Workflow
                        await orchestrator.RunWorkflowAsync(resumeInput);
                    }
                    // ברגע שמגיעים לכאן, ה-using נסגר וה-Scope (יחד עם ה-Orchestrator) מושמד ומפנה זיכרון
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error] Failed to process resume in background: {ex.Message}");
                }
            }
        }
    }
}