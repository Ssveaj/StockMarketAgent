namespace Core.Models.ResponseModel
{
    public class BorsdataBranchesResponse
    {
        public List<Branch> Branches { get; set; } = new();
    }

    public class Branch
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? SectorId { get; set; }
    }
}
