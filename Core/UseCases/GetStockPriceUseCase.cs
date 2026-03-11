

using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Text.Json;


namespace Core.UseCases
{
    public class GetStockPriceUseCase : IGetStockPricesUseCase
    {
        private readonly IHttpRequestSender HttpRequestSender;
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
        public GetStockPriceUseCase(IHttpRequestSender HttpRequestSender)
        {
            this.HttpRequestSender = HttpRequestSender;
        }
        public async Task<BorsdataStockPriceResponse> ExecuteUseCaseAsync(int insId)
        {
            var paramUrl = $"instruments/{insId}/stockprices";
            var response = await this.HttpRequestSender.ExecuteSender(SenderOptions.GetBorsdataPrices, paramUrl);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataStockPriceResponse>(content, jsonOptions) ?? new();

            return result;
        }
    }
}
