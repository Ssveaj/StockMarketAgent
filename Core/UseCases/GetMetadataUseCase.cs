using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Text.Json;

namespace Core.UseCases
{
    public class GetMetadataUseCase : IGetMetadataUseCase
    {
        private readonly IHttpRequestSender httpRequestSender;
        private BorsdataBranchesResponse? cachedBranches;
        private BorsdataSectorsResponse? cachedSectors;
        private BorsdataMarketsResponse? cachedMarkets;
        private BorsdataStockSplitsResponse? cachedSplits;
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public GetMetadataUseCase(IHttpRequestSender httpRequestSender)
        {
            this.httpRequestSender = httpRequestSender;
        }

        public async Task<BorsdataBranchesResponse> GetBranchesAsync()
        {
            if (this.cachedBranches is not null)
            {
                return this.cachedBranches;
            }
               
            var response = await this.httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataBranches, "");
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            this.cachedBranches = JsonSerializer.Deserialize<BorsdataBranchesResponse>(content, jsonOptions) ?? new();

            return this.cachedBranches;
        }

        public async Task<BorsdataSectorsResponse> GetSectorsAsync()
        {
            if (this.cachedSectors is not null)
            {
                return this.cachedSectors;
            }

            var response = await this.httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataSectors, "");
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            this.cachedSectors = JsonSerializer.Deserialize<BorsdataSectorsResponse>(content, jsonOptions) ?? new();

            return this.cachedSectors;
        }

        public async Task<BorsdataMarketsResponse> GetMarketsAsync()
        {
            if (this.cachedMarkets is not null)
            {
                return this.cachedMarkets;
            }
                
            var response = await this.httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataMarkets, "");
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            this.cachedMarkets = JsonSerializer.Deserialize<BorsdataMarketsResponse>(content, jsonOptions) ?? new();

            return this.cachedMarkets;
        }

        public async Task<BorsdataStockSplitsResponse> GetStockSplitsAsync()
        {
            if (this.cachedSplits is not null)
            {
                return this.cachedSplits;
            }

            var response = await this.httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataStockSplits, "");
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            this.cachedSplits = JsonSerializer.Deserialize<BorsdataStockSplitsResponse>(content, jsonOptions) ?? new();

            return this.cachedSplits;
        }

        public async Task<BorsdataKpiHistoryResponse?> GetKpiHistoryAsync(int insId, int kpiId)
        {
            var paramUrl = $"instruments/{insId}/kpis/{kpiId}/year/mean/history";
            var response = await this.httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataKpiHistory, paramUrl);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataKpiHistoryResponse>(content, jsonOptions) ?? new();
           
            return result;
        }

        public string? GetBranchName(int? branchId)
        {
            if (!branchId.HasValue || this.cachedBranches is null)
            {
                return null;
            }

            return this.cachedBranches.Branches.FirstOrDefault(b => b.Id == branchId.Value)?.Name;
        }

        public string? GetSectorName(int? sectorId)
        {
            if (!sectorId.HasValue || this.cachedSectors is null)
            {
                return null;
            }

            return this.cachedSectors.Sectors.FirstOrDefault(s => s.Id == sectorId.Value)?.Name;
        }

        public string? GetMarketName(int? marketId)
        {
            if (!marketId.HasValue || this.cachedMarkets is null)
            {
                return null;
            }

            return this.cachedMarkets.Markets.FirstOrDefault(m => m.Id == marketId.Value)?.Name;
        }

        public StockSplit? GetUpcomingSplit(int insId)
        {
            if (this.cachedSplits is null)
            {
                return null;
            }

            return this.cachedSplits.StockSplitList.Where(s => s.InstrumentId == insId && s.SplitDate >= DateTime.Today).OrderBy(s => s.SplitDate).FirstOrDefault();
        }
    }
}
