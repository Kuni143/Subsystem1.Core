using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.Dean.Models;

namespace Subsystem1.Areas.Dean.Controllers
{
    [Area("Dean")]
    public class DefenseScheduleController : DeanControllerBase
    {
        // GET: Dean/DefenseSchedule
        public ActionResult DefenseScheduleView(string search, string program = "All",
                                                string status = "All", string adviser = "All", int page = 1)
        {
            ViewBag.Title = "Defense Schedule";
            return View(DeanData.Defenses(search, program, status, adviser, page, 8));
        }

        public ActionResult Index()
        {
            return RedirectToAction("DefenseScheduleView");
        }
    }
}
