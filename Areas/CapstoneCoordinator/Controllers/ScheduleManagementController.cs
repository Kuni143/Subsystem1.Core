using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.CapstoneCoordinator.Models;

namespace Subsystem1.Areas.CapstoneCoordinator.Controllers
{
    [Area("CapstoneCoordinator")]
    public class ScheduleManagementController : CoordinatorControllerBase
    {
        public ActionResult schedulemanagement()
        {
            // Schedule creation is deferred until a coordinator opens a manuscript row.
            // Avoid solving every pending defense before displaying this list.
            CoordinatorData data = CoordinatorData.Load(false, onlySubsystem2: true);
            return View(data);
        }
    }
}
