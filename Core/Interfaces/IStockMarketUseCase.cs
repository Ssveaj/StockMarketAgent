using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IStockMarketUseCase
    {
        Task<List<BorsInstrument>> ExecuteUseCaseAsync();
    }
}
