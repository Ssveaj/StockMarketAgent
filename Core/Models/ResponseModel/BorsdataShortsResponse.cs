namespace Core.Models.ResponseModel
{
    public class BorsdataShortsResponse
    {
        public List<ShortEntry> List { get; set; } = new();
    }
    public class ShortEntry
    {
        public int InsId { get; set; }
        public decimal? ShortsProc { get; set; }
        public decimal? ShortsHolders { get; set; }
        public decimal? ShortsAvgProc { get; set; }
        public decimal? ShortsMilj { get; set; }
        public string? LastTransactionDate { get; set; }
        public decimal? Trend1w { get; set; }
        public decimal? Trend1m { get; set; }
        public decimal? Trend3m { get; set; }
        public decimal? Trend6m { get; set; }
    }
}
