
using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Text.Json;


namespace Core.UseCases
{
    public class GetStockReportUseCase : IGetStockReportUseCase
    {
        private readonly IHttpRequestSender HttpRequestSender;
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
        public GetStockReportUseCase(IHttpRequestSender HttpRequestSender)
        {
            this.HttpRequestSender = HttpRequestSender;
        }
        public async Task<BorsdataReportResponse> ExecuteUseCaseAsync(int insId)
        {
            var paramUrl = $"instruments/{insId}/reports";
            var response = await this.HttpRequestSender.ExecuteSender(SenderOptions.GetReport, paramUrl);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataReportResponse>(content, jsonOptions) ?? new();
           
            return result;
        }
    }
}
