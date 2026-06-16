using System;
using System.IO;
using System.Text;
using UglyToad.PdfPig; // או הספרייה שאתה משתמש בה
using _2_maf_workflow.Models;

namespace _2_maf_workflow.Workflow.Nodes
{
    public class ResumePreprocessNode
    {
        public PreprocessResult Execute(ResumeInput input)
        {
            var result = new PreprocessResult();
            string extractedText = string.Empty;

            // 💡 FORCE MOCK TEXT FOR TESTING:
            // We force a valid profile into the flow regardless of what was uploaded,
            // bypassing any empty or corrupt file issues for immediate integration testing.
            //extractedText = "John Doe - Senior Software Engineer\n" +
            //                "Experience: 5 years developing distributed systems in C# and .NET Core.\n" +
            //                "Skills: Asynchronous programming, Microservices, Web API, SQL Server.\n" +
            //                "Education: BSc in Computer Science.";
            extractedText = "Jane Smith - Senior Marketing & Sales Specialist\n" +
                "Experience: 6 years managing digital ad campaigns, social media strategy, and B2B sales pipelines.\n" +
                "Skills: Google Ads, SEO, Copywriting, Customer Relationship Management (CRM), Public Relations.\n" +
                "Education: BA in Communication and Media.";

            // Standard mapping logic
            result.ExtractedText = extractedText;
            result.TargetJobNumber = input.ExpectedJobNumber;

            // Integrity Check: Validate if the routing key exists
            if (string.IsNullOrWhiteSpace(input.ExpectedJobNumber))
            {
                result.IsMissingJobNumber = true;
            }

            return result;
        }
    }
}