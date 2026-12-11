using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace Subsystem1.Areas.CapstoneCoordinator.Controllers
{
    // "PM Invitations": the Capstone Coordinator validates students as Project Managers by e-mail.
    // The page draws its table from CoordinatorApi/invitations and sends through CoordinatorApi/invite.
    [Area("CapstoneCoordinator")]
    public class InvitationController : CoordinatorControllerBase
    {
        public ActionResult invitations()
        {
            return View();
        }
    }
}
