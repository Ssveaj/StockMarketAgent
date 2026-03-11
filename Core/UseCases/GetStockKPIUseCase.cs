

using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Text.Json;


namespace Core.UseCases
{
    public class GetStockKPIUseCase : IGetStockKPIUseCase
    {
        private readonly IHttpRequestSender HttpRequestSender;
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
        public GetStockKPIUseCase(IHttpRequestSender HttpRequestSender)
        {
            this.HttpRequestSender = HttpRequestSender;
        }
        public async Task<BorsdataKpiResponse> ExecuteUseCaseAsync(int insId)
        {
            var paramUrl = $"instruments/{insId}/kpis/year/summary";
            var response = await this.HttpRequestSender.ExecuteSender(SenderOptions.GetBorsdataKpi, paramUrl);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataKpiResponse>(content, jsonOptions) ?? new();
            
            return result;
        }
    }
}
