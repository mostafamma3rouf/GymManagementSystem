using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        #region Get All Session
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await sessionService.GetAllSessionAsync(ct);
            return View(sessions);
        }
        #endregion

        #region Get Session Details
        public IActionResult Details(int id, CancellationToken ct = default)
        {
            var sessionDetails = sessionService.GetSessionDetailsAsync(id, ct).Result;
            if (sessionDetails is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(sessionDetails);
        }
        #endregion

        #region Update Session
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Trainers = new SelectList(await sessionService.GetTraniersForDropDawnAsync(ct), "Id", "Name");
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateSession);

            var result = await sessionService.UpdateSessionAsync(id, updateSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild to update session");
                return View(updateSession);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Create Session
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTraniersForDropDawnAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel newSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newSession);

            var result = await sessionService.AddSessionAsync(newSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild to create session");
                return View(newSession);
            }

            TempData["SuccessMessage"] = "Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Session
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await sessionService.DeleteSessionAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete This Session";
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}
