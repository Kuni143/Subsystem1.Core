using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.CapstoneCoordinator.Models;

namespace Subsystem1.Areas.CapstoneCoordinator.Controllers
{
    // Draws the notification drawer's items inside the layout (see _CapstoneCoordinatorLayout.cshtml).
    [Area("CapstoneCoordinator")]
    public class NotificationController : CoordinatorControllerBase
    {
        [NonAction]
        public ActionResult items()
        {
            return PartialView("_NotificationItems", CoordinatorNotifications.Load(Me));
        }
    }
}
