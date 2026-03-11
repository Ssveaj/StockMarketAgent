namespace Core.Models.ResponseModel
{
    public class BorsdataStockSplitsResponse
    {
        public List<StockSplit> StockSplitList { get; set; } = new();
    }
    public class StockSplit
    {
        public int InstrumentId { get; set; }
        public string? SplitType { get; set; }  // "S" = Split, "RS" = Reverse Split
        public string? Ratio { get; set; }       // e.g. "5:1" or "1:10"
        public DateTime? SplitDate { get; set; }
    }
}
