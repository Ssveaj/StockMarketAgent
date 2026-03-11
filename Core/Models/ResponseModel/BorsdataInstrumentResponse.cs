

namespace Core.Models.ResponseModel
{
    public class BorsdataInstrumentResponse
    {
        public List<BorsInstrument> Instruments { get; set; } = default!;
    }
    public class BorsInstrument
    {
        public int InsId { get; set; }
        public string? Ticker { get; set; }
        public string? Name { get; set; }
        public string? UrlName { get; set; }
        public string? Isin { get; set; }
        public string? Yahoo { get; set; }
        public int? SectorId { get; set; }
        public int? MarketId { get; set; }
        public int? BranchId { get; set; }
        public int? CountryId { get; set; }
        public DateTime? ListingDate { get; set; }
        public string? StockPriceCurrency { get; set; }
        public string? ReportCurrency { get; set; }

    }
}
