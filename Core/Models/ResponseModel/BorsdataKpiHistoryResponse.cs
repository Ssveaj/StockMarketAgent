namespace Core.Models.ResponseModel
{
    public class BorsdataKpiHistoryResponse
    {
        public int KpiId { get; set; }
        public string? ReportTime { get; set; }
        public string? PriceValue { get; set; }
        public List<KpiHistoryValue> Values { get; set; } = new();
    }

    public class KpiHistoryValue
    {
        public int Y { get; set; }  // Year
        public int P { get; set; }  // Period
        public decimal? V { get; set; }  // Value
    }
}
