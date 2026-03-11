
using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Text.Json;



namespace Core.UseCases
{
    public class StockMarketUseCase : IStockMarketUseCase
    {
        private readonly IHttpRequestSender HttpRequestSender;
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
        public StockMarketUseCase(IHttpRequestSender HttpRequestSender)
        {
            this.HttpRequestSender = HttpRequestSender;
        }
        public async Task<List<BorsInstrument>> ExecuteUseCaseAsync()
        {
            var response = await this.HttpRequestSender.ExecuteSender(SenderOptions.GetBorsdataInstruments);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataInstrumentResponse>(content, jsonOptions) ?? new();

            return result.Instruments;
        }
    }
}
