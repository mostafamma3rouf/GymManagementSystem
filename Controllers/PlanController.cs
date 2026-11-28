using GymManagementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private GymManagementDbContext Context = new GymManagementDbContext();  // Database Connection
        public IActionResult IndexTest()
        {
            return View();
        }

        // Task => The `Task` marks the method as running asynchronously.
        // Task = Void
        // Task<> = return type
        public async Task<IActionResult> Index()
        {
            var plans = await Context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
