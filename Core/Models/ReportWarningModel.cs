


using Core.Enums;

namespace Core.Models
{
    public class ReportWarningModel
    {
        public WarningLevel Level { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? DaysUntilReport { get; set; }
        public DateTime? ReportDate { get; set; }
        public string? Recommendation { get; set; }
    }
}
