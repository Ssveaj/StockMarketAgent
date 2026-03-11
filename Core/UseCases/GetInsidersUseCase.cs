using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Globalization;
using System.Text.Json;

namespace Core.UseCases
{
    public class GetInsidersUseCase : IGetInsidersUseCase
    {
        private readonly IHttpRequestSender httpRequestSender;
        private readonly Dictionary<int, List<InsiderEntry>> cache = new();
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public GetInsidersUseCase(IHttpRequestSender httpRequestSender)
        {
            this.httpRequestSender = httpRequestSender;
        }

        public async Task<BorsdataInsidersResponse> ExecuteUseCaseAsync()
        {
            var paramUrl = "holdings/insider?instList=3,97,6";
            var response = await httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataInsiders, paramUrl);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new BorsdataInsidersResponse();
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<BorsdataInsidersResponse>(content, jsonOptions) ?? new();
        }

        public async Task<List<InsiderEntry>> GetByInsIdAsync(int insId, int recentDays = 90)
        {
            if (cache.TryGetValue(insId, out var cached))
            {
                return cached;
            }

            var paramUrl = $"holdings/insider?instList={insId}";
            var response = await httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataInsiders, paramUrl);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new List<InsiderEntry>();
            }

            var content = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<BorsdataInsidersResponse>(content, jsonOptions) ?? new();

            var cutoff = DateTime.Today.AddDays(-recentDays);

            var instrument = data.List.FirstOrDefault(x => x.InsId == insId);
            if (instrument is null || instrument.Values.Count == 0)
            {
                cache[insId] = new List<InsiderEntry>();
                return cache[insId];
            }

            var result = instrument.Values
                .Where(v =>
                {
                    if (string.IsNullOrEmpty(v.TransactionDate)) return true;
                    return DateTime.TryParse(v.TransactionDate, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dt) && dt >= cutoff;
                })
                .Select(v => new InsiderEntry
                {
                    InsId = insId,
                    OwnerName = v.OwnerName,
                    OwnerPosition = v.OwnerPosition,
                    TransactionType = v.TransactionType,
                    TransactionTypeName = v.TransactionType switch
                    {
                        19 => "Förvärv",
                        20 => "Avyttring",
                        _ => $"Typ {v.TransactionType}"
                    },
                    Shares = v.Shares,
                    Price = v.Price,
                    Amount = v.Amount,
                    Currency = v.Currency,
                    TransactionDate = v.TransactionDate
                })
                .OrderByDescending(i => i.TransactionDate)
                .ToList();

            cache[insId] = result;
            return result;
        }
    }
}
