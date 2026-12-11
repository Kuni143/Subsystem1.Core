using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Subsystem1.Areas.Dean.Models;
using Subsystem1.Areas.Dean.Controllers;

namespace Subsystem1.Areas.Dean;

public class DeanNotificationsViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var me = DeanControllerBase.LoadDean(HttpContext.Session);
        return me == null ? Content("") : View("~/Areas/Dean/Views/Shared/_NotificationItems.cshtml", DeanNotifications.Load(me));
    }
}
