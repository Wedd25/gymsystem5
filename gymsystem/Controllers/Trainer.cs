using gymsystem.Services.Interfaces;
using gymsystem.ViewModels.TrainerViewModels; 
using Microsoft.AspNetCore.Mvc;

namespace gymsystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
                return NotFound();

            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var created = await _trainerService.CreateTrainerAsync(model, ct);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Failed to create trainer. Email or phone may already exist.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var model = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (model is null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var updated = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var deleted = await _trainerService.RemoveTrainerAsync(id, ct);
            if (!deleted)
            {
                TempData["ErrorMessage"] = "Cannot delete trainer because they have active assignments or could not be found.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Trainer removed successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}