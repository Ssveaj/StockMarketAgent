using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IGetMetadataUseCase
    {
        Task<BorsdataBranchesResponse> GetBranchesAsync();
        Task<BorsdataSectorsResponse> GetSectorsAsync();
        Task<BorsdataMarketsResponse> GetMarketsAsync();
        Task<BorsdataStockSplitsResponse> GetStockSplitsAsync();
        Task<BorsdataKpiHistoryResponse?> GetKpiHistoryAsync(int insId, int kpiId);
        string? GetBranchName(int? branchId);
        string? GetSectorName(int? sectorId);
        string? GetMarketName(int? marketId);
        StockSplit? GetUpcomingSplit(int insId);
    }
}
