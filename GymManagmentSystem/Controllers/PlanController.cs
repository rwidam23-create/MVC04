using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC03.Repositories.Classes;
using MVC03.Repositories.Interfaces;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanController(IPlanRepository planRepository,IMemberShipRepository memberShipRepository)
        {
            _planRepository= planRepository;
            _memberShipRepository = memberShipRepository;
        }



        public async Task<IActionResult> Index()
        {
            var plans =await _planRepository.GetAllAsync();
            ViewData["Rowida"] = "Hello Rowida at Route";
            //ViewBag.Age = 30;
            return View(plans);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan=await _planRepository.GetPlanByIdAsync(id);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan cannot be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentMemberShipAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hascurrentMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan has Memberships";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,Plan UbdatedPlan,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(UbdatedPlan);
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan cannot be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentMemberShipAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hascurrentMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan has Memberships";
                return RedirectToAction(nameof(Index));
            }
            
            plan.DurationDays= UbdatedPlan.DurationDays;
            plan.Price = UbdatedPlan.Price;
            plan.Description = UbdatedPlan.Description;
            var result = await _planRepository.UpdateAsync(ct);
            if (result == 0)
            {
                TempData["ErrorMessage"] = "Plan failed to updated";
                return RedirectToAction(nameof(Index));
            }
            else {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index)); }
            
        }

    }
}
