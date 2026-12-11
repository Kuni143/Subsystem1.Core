using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.Dean.Models;

namespace Subsystem1.Areas.Admin.Controllers
{
    // View-only copy of the Dean Schedule Approval page for the Admin. Signed-in check is done by AdminAuthorize.
    [Area("Admin")]
    public class ScheduleApprovalController : Controller
    {
        public ActionResult scheduleapproval()
        {
            Response.Headers["Cache-Control"] = "no-store";
            return View(DeanData.Approvals());
        }
    }
}
