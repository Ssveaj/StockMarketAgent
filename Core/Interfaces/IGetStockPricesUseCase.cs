

using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IGetStockPricesUseCase
    {
        Task<BorsdataStockPriceResponse> ExecuteUseCaseAsync(int insId);
    }
}
