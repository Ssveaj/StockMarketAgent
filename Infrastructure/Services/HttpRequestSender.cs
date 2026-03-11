using Core.Enums;
using Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class HttpRequestSender : IHttpRequestSender
    {
        private readonly IConfiguration configuration;

        public HttpRequestSender(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task<HttpResponseMessage> ExecuteSender(SenderOptions senderOptions, string urlParams)
        {
            try
            {
                string baseUrl;
                string token;
                string finalUrl;

                switch (senderOptions)
                {
                    case SenderOptions.GetBorsdataKpi:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/{urlParams}?authKey={token}";
                        break;
                    case SenderOptions.GetReport:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/{urlParams}?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataPrices:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/{urlParams}?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataInstruments:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/instruments?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataShorts:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/holdings/shorts?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataBranches:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/branches?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataSectors:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/sectors?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataMarkets:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/markets?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataKpiHistory:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/{urlParams}?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataStockSplits:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/instruments/StockSplits?authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataReportCalendar:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/{urlParams}&authKey={token}";
                        break;
                    case SenderOptions.GetBorsdataDividendCalendar:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/{urlParams}&authKey={token}";

                        break;
                    case SenderOptions.GetBorsdataInsiders:
                        baseUrl = configuration["ApiConfiguration:Borsdata:BaseUrl"];
                        token = configuration["ApiConfiguration:Borsdata:ApiKey"];
                        finalUrl = $"{baseUrl}/{urlParams}&authKey={token}";
                        break;
                    default:
                        throw new Exception("Unknown sender option");
                }

                using var client = new HttpClient();
                return await client.GetAsync(finalUrl);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HttpRequestSender failed → {ex.Message}");
                return null;
            }
        }
    }
}
