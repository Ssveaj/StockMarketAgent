using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Text.Json;

namespace Core.UseCases
{
    public class GetShortsUseCase : IGetShortsUseCase
    {
        private readonly IHttpRequestSender httpRequestSender;
        private BorsdataShortsResponse? cachedData;
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public GetShortsUseCase(IHttpRequestSender httpRequestSender)
        {
            this.httpRequestSender = httpRequestSender;
        }

        public async Task<BorsdataShortsResponse> ExecuteUseCaseAsync()
        {
            if (cachedData is not null)
            {
                return cachedData;
            }

            var response = await httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataShorts, "");
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new BorsdataShortsResponse();
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataShortsResponse>(content, jsonOptions) ?? new();

            cachedData = result ?? new BorsdataShortsResponse();
            return cachedData;
        }

        public async Task<ShortEntry?> GetByInsIdAsync(int insId)
        {
            var data = await ExecuteUseCaseAsync();
            return data.List.FirstOrDefault(s => s.InsId == insId);
        }
    }
}
