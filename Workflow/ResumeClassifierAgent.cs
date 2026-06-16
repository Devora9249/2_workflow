using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using _2_maf_workflow.Models;
using Microsoft.Extensions.Configuration;

namespace _2_maf_workflow.Workflow
{
    /// <summary>
    /// Cognitive Agent that performs semantic analysis on resumes using Google's Gemini API.
    /// </summary>
    public class ResumeClassifierAgent
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ResumeClassifierAgent> _logger;
        private readonly IConfiguration _configuration;


        // Using Gemini 1.5 Flash - it's extremely fast, cheap, and perfect for text screening Tasks
        private const string ApiUrl = "https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent";
        public ResumeClassifierAgent(HttpClient httpClient, ILogger<ResumeClassifierAgent> logger, IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public ResumeClassifierAgent()
        {
        }

        public async Task<EvaluationResult> ReviewResumeAsync(string resumeText, string jobNumber)
        {
            _logger.LogInformation("🤖 [AGENT RUNTIME] Sending semantic request to Google Gemini for Job Number: {JobNumber}", jobNumber);

            string apiKey = _configuration["Gemini:ApiKey"] ?? string.Empty;

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogError("❌ [AGENT FAULT] Gemini API Key is missing from the User Secrets initialization state.");
                throw new InvalidOperationException("API Key configuration error.");
            }

            string fullUrl = $"{ApiUrl}?key={apiKey}";

            // 1. Precise formatting inside the prompt to guarantee pure raw JSON output
            string combinedPrompt = "SYSTEM INSTRUCTION:\n" +
                             "You are a strict Technical Recruiter vetting candidates for a Senior .NET Software Engineer position. " +
                             "The core requirements are strong experience with C#, .NET Core, distributed architectures, microservices, and asynchronous programming.\n\n" +
                             "CRITICAL EVALUATION RULES:\n" +
                             "1. If the candidate has NO experience in software development, coding, C#, or .NET, you MUST give a MatchScore below 15.0 and set IsRecommendedForInterview to false.\n" +
                             "2. Do not judge if they are good at their own non-technical field (like marketing or sales). Evaluate them ONLY against the Software Engineering requirements.\n" +
                             "3. Respond ONLY with a valid JSON object matching this schema structure:\n" +
                             "{ \"MatchScore\": [Calculate double between 0.0 and 100.0], \"ExecutiveSummary\": \"Your short justification explaining why they match or lack the required .NET skills\", \"IsRecommendedForInterview\": [true/false] }\n" +
                             "Do not wrap the response in markdown backticks. Return pure raw JSON.\n\n" +
                             $"USER REQUEST:\nTarget Position: Senior .NET Developer (Ref: {jobNumber})\n\nCandidate Resume Text:\n{resumeText}";

            // 2. 🟢 CLEAN PAYLOAD: Standardized streamlined request payload fully compatible with Google's v1 layout
            var payload = new
            {
                contents = new[]
                {
            new
            {
                parts = new[] { new { text = combinedPrompt } }
            }
        }
            };

            // Standard serializing without complex naming policy issues
            string jsonPayload = JsonSerializer.Serialize(payload);

            using var request = new HttpRequestMessage(HttpMethod.Post, fullUrl);
            request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("❌ [AGENT GEMINI FAULT] API returned error status: {Status}. Details: {Details}", response.StatusCode, errorContent);
                    throw new HttpRequestException($"Gemini API gateway error: {response.StatusCode}");
                }

                string rawResponseJson = await response.Content.ReadAsStringAsync();

                // 3. Traversal extraction down the standard response tree
                using JsonDocument doc = JsonDocument.Parse(rawResponseJson);
                string innerJsonResult = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? string.Empty;

                _logger.LogInformation("✅ [AGENT RUNTIME] Successfully received text back from Gemini.");
                _logger.LogInformation("📄 [GEMINI FULL RESPONSE]:\n{RawJson}", innerJsonResult);

                // 4. Conversion of the semantic string directly into the strongly-typed C# instance
                var receiveOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var evaluationResult = JsonSerializer.Deserialize<EvaluationResult>(innerJsonResult, receiveOptions);

                return evaluationResult ?? throw new JsonException("Deserialization yielded a null result.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 [AGENT FAULT] Failed during Gemini semantic extraction or structural parsing loop.");
                throw;
            }
        }
    }
}