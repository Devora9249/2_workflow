using _2_maf_workflow.Interfaces;

namespace _2_maf_workflow.Services
{
    public class EmailService : IEmailService
    {
        public Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // סימולציה של שליחת מייל על ידי הדפסה לחלון הריצה
            Console.WriteLine("\n==================================================");
            Console.WriteLine($"📧 [שליחת מייל אסינכרונית] אל: {toEmail}");
            Console.WriteLine($"📋 נושא: {subject}");
            Console.WriteLine($"📝 תוכן המייל:\n{body}");
            Console.WriteLine("==================================================\n");

            return Task.CompletedTask;
        }
    }
}
