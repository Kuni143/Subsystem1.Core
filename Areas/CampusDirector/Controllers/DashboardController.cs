// DashboardController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Subsystem1.Areas.CampusDirector.Controllers
{
    [Area("CampusDirector")]
    public class DashboardController : Controller
    {
        public ActionResult dashboard()
        {
            return View();
        }
    }
}