using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Subsystem1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FacultyProfileController : Controller
    {
        public ActionResult facultyprofile()
        {
            return View();
        }
    }
}