using Core.Models.ResponseModel;

namespace Core.Interfaces
{
    public interface IGetInsidersUseCase
    {
        Task<BorsdataInsidersResponse> ExecuteUseCaseAsync();
        Task<List<InsiderEntry>> GetByInsIdAsync(int insId, int recentDays = 90);
    }
}
