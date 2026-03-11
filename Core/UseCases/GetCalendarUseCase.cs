using Core.Enums;
using Core.Interfaces;
using Core.Models.ResponseModel;
using System.Text.Json;

namespace Core.UseCases
{
    public class GetCalendarUseCase : IGetCalendarUseCase
    {
        private readonly IHttpRequestSender httpRequestSender;
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
        
        public GetCalendarUseCase(IHttpRequestSender httpRequestSender)
        {
            this.httpRequestSender = httpRequestSender;
        }
        
        public async Task<BorsdataDividendCalendarResponse> ExecuteUseCaseAsync(List<int> insIds)
        {
            if (insIds is null || insIds.Count == 0)
            {
                return new();
            }

            var instList = string.Join(",", insIds);
            var paramUrl = $"instruments/dividend/calendar?instList={instList}";

            var response = await httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataDividendCalendar, paramUrl);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new();
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataDividendCalendarResponse>(content, jsonOptions) ?? new();
            
            return result;
        }

        /// <summary>
        /// Gets the next upcoming dividend for a specific instrument.
        /// </summary>
        public async Task<DividendCalendarItem?> GetNextDividendAsync(int insId)
        {
            var calendar = await ExecuteUseCaseAsync(new List<int> { insId });
            
            var instrument = calendar.List.FirstOrDefault(calendarItem => calendarItem.InsId == insId);
            if (instrument is null) 
            { 
                return null; 
            }

            return instrument.Values
                .Where(dividend => dividend.ExDate.HasValue && dividend.ExDate.Value > DateTime.Today)
                .OrderBy(dividend => dividend.ExDate)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the next upcoming earnings report for a specific instrument.
        /// </summary>
        public async Task<ReportCalendarItem?> GetNextReportAsync(int insId)
        {
            var calendar = await GetReportCalendarAsync(new List<int> { insId });
            
            var instrument = calendar.List.FirstOrDefault(calendarItem => calendarItem.InsId == insId);
            if (instrument is null) 
            {
                return null;
            }

            return instrument.Values
                .Where(report => report.ReportDate.HasValue && report.ReportDate.Value > DateTime.Today)
                .OrderBy(report => report.ReportDate)
                .FirstOrDefault();
        }

        public async Task<BorsdataReportCalendarResponse> GetReportCalendarAsync(List<int> insIds)
        {
            if (insIds is null || insIds.Count == 0)
            {
                return new();
            }
               
            var instList = string.Join(",", insIds);
            var endpoint = $"instruments/report/calendar?instList={instList}";

            var response = await httpRequestSender.ExecuteSender(SenderOptions.GetBorsdataReportCalendar, endpoint);
            if (response is null || !response.IsSuccessStatusCode)
            {
                return new BorsdataReportCalendarResponse();
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BorsdataReportCalendarResponse>(content, jsonOptions) ?? new();
            
            return result;
        }
    }
}
