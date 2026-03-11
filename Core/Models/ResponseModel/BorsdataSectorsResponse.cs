namespace Core.Models.ResponseModel
{
    public class BorsdataSectorsResponse
    {
        public List<Sector> Sectors { get; set; } = new();
    }

    public class Sector
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
