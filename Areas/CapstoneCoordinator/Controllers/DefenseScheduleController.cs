using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.CapstoneCoordinator.Models;

namespace Subsystem1.Areas.CapstoneCoordinator.Controllers
{
    [Area("CapstoneCoordinator")]
    public class DefenseScheduleController : CoordinatorControllerBase
    {
        public ActionResult defenseschedule(int page = 1)
        {
            CoordinatorData data = CoordinatorData.Load(false);
            data.SetDefensePage(page, 8);
            return View(data);
        }
    }
}
