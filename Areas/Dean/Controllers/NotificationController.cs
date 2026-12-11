using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.Dean.Models;

namespace Subsystem1.Areas.Dean.Controllers
{
    // Draws the notification drawer's items inside the layout (see _DeanLayout.cshtml).
    [Area("Dean")]
    public class NotificationController : DeanControllerBase
    {
        [NonAction]
        public ActionResult items()
        {
            return PartialView("_NotificationItems", DeanNotifications.Load(Me));
        }
    }
}
