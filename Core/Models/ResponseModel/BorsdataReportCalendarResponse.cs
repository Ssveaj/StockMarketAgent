



using System.Text.Json.Serialization;

namespace Core.Models.ResponseModel
{
    public class BorsdataReportCalendarResponse
    {
        [JsonPropertyName("list")]
        public List<ReportCalendarInstrument> List { get; set; } = new();
    }

    public class ReportCalendarInstrument
    {
        [JsonPropertyName("insId")]
        public int InsId { get; set; }

        [JsonPropertyName("values")]
        public List<ReportCalendarItem> Values { get; set; } = new();
    }

    public class ReportCalendarItem
    {
        [JsonPropertyName("releaseDate")]
        public DateTime? ReportDate { get; set; }
        
        [JsonPropertyName("reportType")]
        public string? ReportType { get; set; }  // "Q1", "Q2", "Q3", "Q4"

        public string ReportTypeName => ReportType ?? "Okänd";
    }
    public class BorsdataDividendCalendarResponse
    {
        [JsonPropertyName("list")]
        public List<DividendCalendarInstrument> List { get; set; } = new();
    }
    public class DividendCalendarInstrument
    {
        [JsonPropertyName("insId")]
        public int InsId { get; set; }

        [JsonPropertyName("values")]
        public List<DividendCalendarItem> Values { get; set; } = new();
    }
    public class DividendCalendarItem
    {
        [JsonPropertyName("excludingDate")]
        public DateTime? ExDate { get; set; }
        
        [JsonPropertyName("amountPaid")]
        public decimal? Dividend { get; set; }

        [JsonPropertyName("currencyShortName")]
        public string? Currency { get; set; }
        
        [JsonPropertyName("distributionFrequency")]
        public int? DistributionFrequency { get; set; }
        
        [JsonPropertyName("dividendType")]
        public int? DividendType { get; set; }
        
        public DateTime? PaymentDate { get; set; }
    }
}
