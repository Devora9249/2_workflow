using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using _2_maf_workflow.Interfaces;
using _2_maf_workflow.Models;
using _2_maf_workflow.Workflow.Nodes;
using _2_maf_workflow.Workflow;

namespace _2_maf_workflow.Infrastructure
{
    public class ResumeTriageOrchestrator
    {
        private readonly IEmailService _emailService;
        private readonly ResumePreprocessNode _preprocessNode;
        private readonly ILogger<ResumeTriageOrchestrator> _logger;
        private readonly ResumeClassifierAgent _classifierAgent;

        public ResumeTriageOrchestrator(IEmailService emailService, ILogger<ResumeTriageOrchestrator> logger, ResumeClassifierAgent classifierAgent)
        {
            _emailService = emailService;
            _logger = logger;
            _preprocessNode = new ResumePreprocessNode();
            _classifierAgent = classifierAgent;
        }

        public async Task<WorkflowState> RunWorkflowAsync(ResumeInput input)
        {
            _logger.LogInformation("==================================================");
            _logger.LogInformation("🚀 [WORKFLOW STARTED] Initiating resume triage process for user: {Email}", input.UserEmail);
            _logger.LogInformation("💼 Target Job Position Number: {JobNumber}", input.ExpectedJobNumber);

            var state = new WorkflowState
            {
                UserEmail = input.UserEmail,
                JobNumber = input.ExpectedJobNumber,
                ExtractedText = string.Empty
            };

            try
            {
                // ========================================================
                // STEP 1: PREPROCESS NODE (PDF Text Extraction)
                // ========================================================
                _logger.LogInformation("🔄 [STEP 1: PREPROCESS] Executing ResumePreprocessNode for PDF text extraction...");

                PreprocessResult preprocessResult = _preprocessNode.Execute(input);
                state.ExtractedText = preprocessResult.ExtractedText;

                _logger.LogInformation("✅ [PREPROCESS COMPLETED] Text extraction succeeded. Extracted length: {Length} characters.", state.ExtractedText.Length);

                // ========================================================
                // STEP 2: ROUTER (Deterministic Decision Tree)
                // ========================================================
                _logger.LogInformation("🔀 [STEP 2: ROUTER] Evaluating preprocess outcomes for routing decision...");

                if (preprocessResult.IsBlankResume || preprocessResult.IsProblemWithExtracting)
                {
                    state.IsRejectedDeterministically = true;
                    state.RejectionReason = "The uploaded file is empty, corrupted, or text could not be extracted properly.";

                    _logger.LogWarning("❌ [ROUTER DECISION] Candidate rejected deterministically: Invalid or corrupted file.");
                    _logger.LogInformation("📩 Dispatching rejection email to: {Email}", state.UserEmail);

                    await SendDeterministicRejectionEmail(state);
                    return state;
                }

                if (preprocessResult.IsMissingJobNumber)
                {
                    state.IsRejectedDeterministically = true;
                    state.RejectionReason = "The target job position number is missing from the application form or the resume content.";

                    _logger.LogWarning("❌ [ROUTER DECISION] Candidate rejected deterministically: Missing Job Number.");
                    _logger.LogInformation("📩 Dispatching rejection email to: {Email}", state.UserEmail);

                    await SendDeterministicRejectionEmail(state);
                    return state;
                }

                // Router Approved -> Proceed to Cognitive Layer
                _logger.LogInformation("🟢 [ROUTER DECISION] Gateway criteria passed successfully. Routing payload to the AI Cognitive Agent.");

                // ========================================================
                // STEP 3: COGNITIVE AGENT (Semantic LLM Evaluation)
                // ========================================================
                _logger.LogInformation("🤖 [STEP 3: AI AGENT] Invoking ResumeClassifierAgent for semantic qualification analysis...");

                var agentResult = await _classifierAgent.ReviewResumeAsync(state.ExtractedText, state.JobNumber);

                // Map the real data parsed from Gemini directly back into our core state tracking object
                state.MatchScore = agentResult.MatchScore;
                state.AgentSummary = agentResult.ExecutiveSummary;

                _logger.LogInformation("✅ [AI AGENT COMPLETED] Agent assessment concluded. Match Score calculated: {Score}%", state.MatchScore);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 [WORKFLOW CRASH] Critical unhandled exception intercepted during pipeline execution!");
                _logger.LogInformation("📩 Dispatching system failure notification email to candidate.");

                await _emailService.SendEmailAsync(state.UserEmail,
                    "Application Process Status Update",
                    "Hello, an unexpected technical delay occurred while processing your application. Our team has been notified and is reviewing the issue.");
            }
            finally
            {
                _logger.LogInformation("==================================================\n");
            }

            return state;
        }

        // --- Private Mail-Drafting and Delivery Services ---

        private async Task SendDeterministicRejectionEmail(WorkflowState state)
        {
            string subject = $"Application Status Update - Position {state.JobNumber}";
            string body = $"Hello,\n\nThank you for submitting your application to our automated screening platform.\n\n" +
                          $"Regrettably, we cannot proceed with your evaluation due to the following structural issue:\n❌ {state.RejectionReason}\n\n" +
                          $"Please resolve this discrepancy and re-submit your application.\n\n" +
                          $"Best regards,";

            await _emailService.SendEmailAsync(state.UserEmail, subject, body);
        }

        private async Task SendAgentEvaluationEmail(WorkflowState state)
        {
            string subject = $"Initial Screening Assessment Results - Position {state.JobNumber}";
            string body = $"Hello,\n\nWe are pleased to inform you that your application has successfully passed our initial structural criteria and has been evaluated by our AI Agent.\n\n" +
                          $"📊 Estimated Fit Score: {state.MatchScore}%\n\n" +
                          $"📝 Agent Assessment Summary:\n{state.AgentSummary}\n\n" +
                          $"Your profile has been forwarded to our talent acquisition team for further review.\n\n" +
                          $"Best of luck,";

            await _emailService.SendEmailAsync(state.UserEmail, subject, body);
        }
    }
}