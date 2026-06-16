namespace _2_maf_workflow.Models
{
    public class WorkflowState
    {
        public string UserEmail { get; set; } = string.Empty;
        public string JobNumber { get; set; } = string.Empty;
        public string ExtractedText { get; set; } = string.Empty;

        // תוצאות ביניים
        public bool IsRejectedDeterministically { get; set; }
        public string RejectionReason { get; set; } = string.Empty;

        // תוצאות ה-Agent
        public double MatchScore { get; set; }
        public string AgentSummary { get; set; } = string.Empty;
    }
}
