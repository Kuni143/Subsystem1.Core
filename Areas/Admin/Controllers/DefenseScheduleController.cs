using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.CapstoneCoordinator.Models;

namespace Subsystem1.Areas.Admin.Controllers
{
    // View-only copy of the Capstone Coordinator Defense Schedule page for the Admin. Signed-in check is done by AdminAuthorize.
    [Area("Admin")]
    public class DefenseScheduleController : Controller
    {
        public ActionResult defenseschedule(int page = 1)
        {
            Response.Headers["Cache-Control"] = "no-store";
            CoordinatorData data = CoordinatorData.Load(false);
            data.SortDefensesNewestFirst();   // most recent date first
            data.SetDefensePage(1, 100000);   // every defense is sent; the page filters and pages them
            return View(data);
        }
    }
}
