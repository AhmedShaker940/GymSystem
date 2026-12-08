using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberserice;

        public MemberController(IMemberService memberserice)
        {
            this.memberserice = memberserice;
        }
        #region Get All Members
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var result = await memberserice.GetAllMembersAsync(ct);
            return View(result);
        }


        #endregion

        #region Member Details
        public async Task<IActionResult> Details(int id, CancellationToken ct=default) 
        {
            var result = await memberserice.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result );
        }


        #endregion

    }
}
