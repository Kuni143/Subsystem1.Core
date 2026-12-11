using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Subsystem1.Areas.CampusDirector.Controllers
{
    [Area("CampusDirector")]
    public class RoomManagementController : Controller
    {
        public ActionResult roommanagement()
        {
            return View();
        }
    }
}