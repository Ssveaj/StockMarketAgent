

using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IGetCalendarUseCase
    {
        Task<BorsdataReportCalendarResponse> GetReportCalendarAsync(List<int> insIds);
        Task<BorsdataDividendCalendarResponse> ExecuteUseCaseAsync(List<int> insIds);
        Task<ReportCalendarItem?> GetNextReportAsync(int insId);
        Task<DividendCalendarItem?> GetNextDividendAsync(int insId);
    }
}
