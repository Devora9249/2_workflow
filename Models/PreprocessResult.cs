namespace _2_maf_workflow.Models
{
    public class PreprocessResult
    {
        public bool IsMissingJobNumber { get; set; }
        public bool IsBlankResume { get; set; }
        public bool IsProblemWithExtracting { get; set; }
        public string ExtractedText { get; set; } = string.Empty;
        public string TargetJobNumber { get; set; } = string.Empty;
    }
}
