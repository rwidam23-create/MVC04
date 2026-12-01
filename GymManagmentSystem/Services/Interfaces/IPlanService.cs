using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using MVC04.ViewModel.Plan;

namespace MVC04.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel> GetPlanViewModelAsync(int id, CancellationToken ct = default);
        Task<bool>UpdatePlanAsync(int id,UpdatePlanViewModel model, CancellationToken ct = default);
        Task<bool> ToggleActivation(int planId, CancellationToken ct);
    }
}
