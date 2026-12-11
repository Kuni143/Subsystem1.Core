using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Subsystem1.Areas.CapstoneCoordinator.Models;
using Subsystem1.Areas.CapstoneCoordinator.Controllers;

namespace Subsystem1.Areas.CapstoneCoordinator;

public class CapstoneCoordinatorNotificationsViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var me = CoordinatorControllerBase.LoadCoordinator(HttpContext.Session);
        return me == null ? Content("") : View("~/Areas/CapstoneCoordinator/Views/Shared/_NotificationItems.cshtml", CoordinatorNotifications.Load(me));
    }
}
