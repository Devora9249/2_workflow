using _2_maf_workflow.Models;
using _2_maf_workflow.Services;
using Microsoft.AspNetCore.Mvc;

namespace _2_maf_workflow.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResumeTriageController : ControllerBase
    {
        private readonly IBackgroundTaskQueue _taskQueue;

        public ResumeTriageController(IBackgroundTaskQueue taskQueue)
        {
            _taskQueue = taskQueue;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadResume(IFormFile file, [FromForm] string email, [FromForm] string JobNumber)
        {
            if (file == null || file.Length == 0)
                return BadRequest("נא להעלות קובץ תקין.");

            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("חובה להזין כתובת מייל.");

            // 1. המרה מהירה של הקובץ למערך בייטים (קורה מיידית בזיכרון)
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);

            var input = new ResumeInput
            {
                UserEmail = email,
                ExpectedJobNumber = JobNumber,
                FileContents = memoryStream.ToArray(),
                FileName = file.FileName
            };

            // 2. דחיפה לתור האסינכרוני
            await _taskQueue.QueueBackgroundWorkItemAsync(input);

            return Ok(new { message = "הקובץ התקבל ועיבודו החל ברקע." });
        }
    }
}
