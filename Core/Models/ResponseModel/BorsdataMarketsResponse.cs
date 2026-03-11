namespace Core.Models.ResponseModel
{
    public class BorsdataMarketsResponse
    {
        public List<Market> Markets { get; set; } = new();
    }

    public class Market
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? CountryId { get; set; }
        public bool IsIndex { get; set; }
        public string? ExchangeName { get; set; }
    }
}
