using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Subsystem1.Areas.Dean.Controllers
{
    [Area("Dean")]
    public class ProfileController : DeanControllerBase
    {
        public ActionResult profile()
        {
            ViewBag.Title = "Profile";
            return View();
        }
    }
}
