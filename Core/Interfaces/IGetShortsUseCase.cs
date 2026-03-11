using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IGetShortsUseCase
    {
        Task<BorsdataShortsResponse> ExecuteUseCaseAsync();
        Task<ShortEntry?> GetByInsIdAsync(int insId);
    }
}
