using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Plan;

namespace MVC02.Controllers
{
    public class PlanController : Controller
    {
        //private readonly IPlanRepository planRepo;
        //private readonly IMemberShipRepository membershipRepo;
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planVm = await planService.GetPlansAsync(ct);
            return View(planVm); //View(Model)
        }

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var PlanVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (PlanVM == null)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(PlanVM);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plan);

            var result = await planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Plan , try agian later...");
                return View(plan);
            }



        }

        #endregion
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result =await planService.ToggleActivation(id,ct);
            if (result) 
            {
                TempData["SuccessMessage"] = "Plan Status Changed Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Updated";
            }
            return RedirectToAction(nameof(Index));

        }
    }
}
