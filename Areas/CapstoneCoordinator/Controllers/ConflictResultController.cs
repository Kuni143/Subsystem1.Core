using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Subsystem1.Areas.CapstoneCoordinator.Models;

namespace Subsystem1.Areas.CapstoneCoordinator.Controllers
{
    [Area("CapstoneCoordinator")]
    public class ConflictResultController : CoordinatorControllerBase
    {
        public ActionResult conflictresult(int page = 1)
        {
            CoordinatorData data = CoordinatorData.Load(true);
            data.SetConflictPage(page, 8);
            return View(data);
        }
    }
}
