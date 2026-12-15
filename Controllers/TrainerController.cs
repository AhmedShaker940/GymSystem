using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Trainer;

namespace MVC02.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await trainerService.GetAllTrainersAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null) return NotFound();

            return View(trainer);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel vm, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var created = await trainerService.CreateTrainerAsync(vm, ct);

            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Email or phone is already used by another trainer.");
                return View(vm);
            }
            TempData["SuccessMessage"] = "Trainer added successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var vm = await trainerService.GetTrainerForUpdateAsync(id, ct);
            if (vm is null) return NotFound();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel vm, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var updated = await trainerService.UpdateTrainerAsync(id, vm, ct);

            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Email or phone is already used by another trainer.");
                return View(vm);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var vm = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (vm is null) return NotFound();

            return View(vm);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var (success, hasSessions) = await trainerService.DeleteTrainerAsync(id, ct);

            if (!success && hasSessions)
            {
                TempData["ErrorMessage"] = "This trainer has sessions on record and can't be deleted.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (!success)
                return NotFound();
            TempData["SuccessMessage"] = "Trainer deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
