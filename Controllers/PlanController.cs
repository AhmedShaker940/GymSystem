using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.ViewModels.Plan;

namespace MVC02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMemberShipRepository membershipRepo;

        public PlanController(IPlanRepository planRepo, IMemberShipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetPlansAsync();
            var planVm = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive,
            });
            return View(planVm); //View(Model)
        }

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                //Error Message
                return RedirectToAction(nameof(Index));
            }
            // You Cannot Update Plan Already has Active MemberShip
            // HaS MemmberShip or Not?
            var HasMemberShip = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShip) {
                //Error Message
                return RedirectToAction(nameof(Index));

            }
            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };

            return View(PlanVm);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan , CancellationToken ct)
        {
            // Get PLan from Database
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive)
            {
                //Error Message
                return RedirectToAction(nameof(Index));
            }
            var HasMemberShip = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShip)
            {
                //Error Message
                return RedirectToAction(nameof(Index));

            }
            // Ready To Update
            // Manual Mpping 
            // Update Local [Application]
            planDB.Price = plan.Price;
            planDB.DurationDays = plan.DurationDays;
            planDB.Description = plan.Description;
            planDB.UpdatedAt = DateTime.Now;
            //Update On Database -> SaveChanges() -> DbContext -> Repo
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                //Success Message
                return RedirectToAction(nameof(Index));
            }
            // ModelError
            ModelState.AddModelError(string.Empty, "Failed To Update Plan , try agian later...");
            return View(plan);



        }
        #endregion
    }
}
