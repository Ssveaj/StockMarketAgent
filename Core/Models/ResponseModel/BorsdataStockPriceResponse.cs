

namespace Core.Models.ResponseModel
{
    public class BorsdataStockPriceResponse
    {
        public int? Instrument { get; set; }
        public List<StockPriceList> StockPricesList { get; set; } = new();
    }
    public class StockPriceList
    {
        public string? D { get; set; } // Date
        public decimal? H { get; set; } // High
        public decimal? L { get; set; } // Low
        public decimal? C { get; set; } // Close
        public decimal? O { get; set; } // Open
        public decimal? V { get; set; } // Volume
    }
}
