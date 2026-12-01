using Microsoft.AspNetCore.Mvc;
using MVC04.Repositories.Classes;
using MVC04.Services.Interfaces;

namespace MVC04.Controllers
{
    public class MemberController : Controller
    {
        public readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService= memberService;
        }
        public  async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var members= await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct=default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
                TempData["ErrorMessage"] = "Members not found";
            return RedirectToAction(nameof(Index));
            return View(member);
        }
    }
}
