using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Subsystem1.Areas.Admin.Controllers
{
    // View-only copy of the Campus Director Room Schedule page for the Admin. Signed-in check is done by AdminAuthorize.
    [Area("Admin")]
    public class RoomScheduleController : Controller
    {
        public ActionResult roomschedule()
        {
            Response.Headers["Cache-Control"] = "no-store";
            return View();
        }
    }
}
