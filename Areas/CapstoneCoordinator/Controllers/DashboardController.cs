using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.CapstoneCoordinator.Models;
using static Subsystem1.Data.SharedDb;

namespace Subsystem1.Areas.CapstoneCoordinator.Controllers
{
    [Area("CapstoneCoordinator")]
    public class DashboardController : CoordinatorControllerBase
    {
        public ActionResult dashboard()
        {
            ViewBag.LastName = Str(Me, "lastName");
            // same list and order as the Manuscript Management page that "View All" opens
            ViewBag.ToSubmit = CoordinatorData.Load(false, onlySubsystem2: true).ToSubmitRecent;
            return View(CoordinatorData.Load(true));
        }
    }
}
