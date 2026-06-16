namespace _2_maf_workflow.Models
{
    public class ResumeInput
    {
        public string UserEmail { get; set; } = string.Empty;
        public byte[] FileContents { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
        public string ExpectedJobNumber { get; set; } = string.Empty;
    }
}
