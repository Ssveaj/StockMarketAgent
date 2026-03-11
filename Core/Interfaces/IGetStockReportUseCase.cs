

using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IGetStockReportUseCase
    {
        Task<BorsdataReportResponse> ExecuteUseCaseAsync(int insId);
    }
}
