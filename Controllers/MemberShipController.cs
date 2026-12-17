using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.MemberShip;

namespace MVC02.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }
        #region GetAllMemberShips
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberShips = await memberShipService.GetAllMemberShipsAsync(ct);
            return View(memberShips);
        }
        #endregion

        #region Create MemberShip

        [HttpGet]

        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateMemberShipViewModel createMembership, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await memberShipService.CreateMemberShipAsync(createMembership, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Failed to create membership. Please try again.");
            }
            
            return View(createMembership);
        }

        #endregion


        #region Cancel MemberShip

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var result = await memberShipService.CancelMemberShipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership. Please try again.";
            }
            return RedirectToAction("Index");
        }

        #endregion
    }
}
