using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class TrainerController : Controller
    {
        #region DI
        private readonly ITrainerService trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        #endregion

        #region Get All Trainer
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainersVM = await trainerService.GetTrainersAsync(ct);
            return View(trainersVM);
        }

        #endregion

        #region Get Trainer Details
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainerVM = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainerVM is null)
                return RedirectToAction(nameof(Index));

            return View(trainerVM);
        }
        #endregion

        #region Create Trainer
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainerVM, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(createTrainerVM);
            var result = await trainerService.AddAsync(createTrainerVM, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild To Create Trainer");
                return View(createTrainerVM);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit Trainer
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel updateTrainerVM, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(updateTrainerVM);
            var result = await trainerService.UpdateTrainerAsync(id, updateTrainerVM, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild To Update Trainer");
                return View(updateTrainerVM);
            }

            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Trainer
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainerVM = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainerVM is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainerVM);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete This Trainer";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
