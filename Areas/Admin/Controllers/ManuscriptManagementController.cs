using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.CapstoneCoordinator.Models;

namespace Subsystem1.Areas.Admin.Controllers
{
    // View-only copy of the Capstone Coordinator Manuscript Management page for the Admin.
    // Load(false, ...) only reads: no schedules are generated from here. Signed-in check is done by AdminAuthorize.
    [Area("Admin")]
    public class ManuscriptManagementController : Controller
    {
        public ActionResult manuscriptmanagement()
        {
            Response.Headers["Cache-Control"] = "no-store";
            return View(CoordinatorData.Load(false, onlySubsystem2: true));
        }
    }
}
