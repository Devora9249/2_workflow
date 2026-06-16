using System;
using System.Threading;
using _2_maf_workflow.Models;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace _2_maf_workflow.Services
{
    public class BackgroundTaskQueue : IBackgroundTaskQueue
    {
        // ערוץ (Channel) שמנהל את התור בצורה בטוחה בין ה-Threads השונים
        private readonly Channel<ResumeInput> _queue;

        public BackgroundTaskQueue()
        {
            // הגדרת תור עם קיבולת מקסימלית של 100 משימות בו זמנית ברקע
            var options = new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait // אם התור מלא, ה-Controller ימתין מעט
            };

            _queue = Channel.CreateBounded<ResumeInput>(options);
        }

        // המפיק (Producer) - ה-Controller קורא לזה
        public async ValueTask QueueBackgroundWorkItemAsync(ResumeInput item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            // כתיבת האובייקט לתוך הערוץ
            await _queue.Writer.WriteAsync(item);
        }

        // הצרכן (Consumer) - ה-Background Worker קורא לזה
        public async ValueTask<ResumeInput> DequeueAsync(CancellationToken cancellationToken)
        {
            // קריאת האובייקט הבא בתור. אם התור ריק, הפונקציה תמתין (Await) בלי לבזבז CPU
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}
