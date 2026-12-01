using GymManagmentSystem.Entities;

namespace MVC03.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default);
        Task<Plan?> GetPlanById(int id,CancellationToken ct=default);
        Task<int> UpdateAsync(CancellationToken ct=default);
    }
}
