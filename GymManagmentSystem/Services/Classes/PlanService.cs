using MVC03.Repositories.Interfaces;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.Plan;

namespace MVC04.Services.Classes
{
    public class PlanService : IPlanService
    {
        private IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();
           return  plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,
            }).OrderBy(p=>p.DurationDays);
        }

        public async Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default)
        {
           var plan=await _planRepository.GetPlanById(planId,ct);
            if (plan is null || !plan.IsActive)
                return null;
            if (await _memberShipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now,ct)) 
            return null;
             return new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanById(id, ct);
            if (plan is null ) return false;
            if (await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct)) 
            return false;
            plan.Name= model.PlanName;
            plan.Price = model.Price;
            plan.Description = model.Description;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> ToggleActivation(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanById(planId, ct);
            if(plan is null||( await _memberShipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
