using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Session;

namespace MVC02.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }
        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null) return NotFound();

            return View(session);
        }
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await LoadTrainersAsync(ct: ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel vm, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var error = await sessionService.CreateSessionAsync(vm, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Session scheduled successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error);
            }

            await LoadTrainersAsync(vm.TrainerId, ct);
            return View(vm);
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var vm = await sessionService.GetSessionToUpdateAsync(id, ct);
            if (vm is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited.";
                return RedirectToAction(nameof(Index));
            }

            await LoadTrainersAsync(vm.TrainerId, ct);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel vm, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var error = await sessionService.UpdateSessionAsync(id, vm, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Session updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error);
            }

            await LoadTrainersAsync(vm.TrainerId, ct);
            return View(vm);
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null) return NotFound();

            if (session.Status == "Ongoing")
            {
                TempData["ErrorMessage"] = "Ongoing sessions can't be deleted.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var deleted = await sessionService.DeleteSessionAsync(id, ct);

            if (deleted)
                TempData["SuccessMessage"] = "Session deleted successfully!";
            else
                TempData["ErrorMessage"] = "This session can't be deleted.";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        private async Task LoadTrainersAsync(int? selectedId = null, CancellationToken ct = default)
        {
            var trainers = await sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedId);
        }
    }
}
