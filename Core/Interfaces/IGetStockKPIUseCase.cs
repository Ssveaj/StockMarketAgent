

using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IGetStockKPIUseCase
    {
        Task<BorsdataKpiResponse> ExecuteUseCaseAsync(int insId);
    }
}
