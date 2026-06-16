using System.Threading.Tasks;
namespace _2_maf_workflow.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
