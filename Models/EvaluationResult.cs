namespace _2_maf_workflow.Models
{
    public class EvaluationResult
    {
        public double MatchScore { get; set; }
        public string ExecutiveSummary { get; set; } = string.Empty;
        public bool IsRecommendedForInterview { get; set; }
    }
}
