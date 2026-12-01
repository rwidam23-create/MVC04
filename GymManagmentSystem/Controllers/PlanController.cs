using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC03.Repositories.Classes;
using MVC03.Repositories.Interfaces;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.Plan;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanService _planSrvice;
        

        public PlanController(IPlanService planService)
        {
            _planSrvice= planService;
        }



        public async Task<IActionResult> Index()
        {
            var planviewmodel = await _planSrvice.GetAllPlansAsync();
            return View(planviewmodel);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan=await _planSrvice.GetPlanViewModelAsync(id,ct);
            if(plan is null)
            {
                TempData["ErrorMessage"] = "This Plan cannot be Edited";
                return RedirectToAction(nameof(Index));
            }
            
            return View(plan);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel UbdatedPlan,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(UbdatedPlan);
            var result = await _planSrvice.UpdatePlanAsync(id, UbdatedPlan, ct);
            if (!result )
            {
                TempData["ErrorMessage"] = "Plan failed to updated";
                return RedirectToAction(nameof(Index));
            }
            else {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index)); }
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct)
        {
            var result = await _planSrvice.ToggleActivation(id, ct);
            if (result)
                TempData["SucessMessage"] = "plan status changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan status";
            return RedirectToAction(nameof(Index));

        }
    }
}
