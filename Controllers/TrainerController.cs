using GymManagementSystem.Services.Interfaces;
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

    }
}
