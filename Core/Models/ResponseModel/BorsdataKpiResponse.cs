

namespace Core.Models.ResponseModel
{
    public class BorsdataKpiResponse
    {
        public int? Instrument { get; set; }
        public string? ReportType { get; set; }
        public List<BorsdataKpiItem> Kpis { get; set; } = default!;
    }

    public class BorsdataKpiItem
    {
        public int? KpiId { get; set; }
        public List<KpiValue> Values { get; set; } = default!;
    }

    public class KpiValue
    {
        public int? Y { get; set; }     // year
        public int? P { get; set; }     // period
        public decimal? V { get; set; } // value
    }
}
