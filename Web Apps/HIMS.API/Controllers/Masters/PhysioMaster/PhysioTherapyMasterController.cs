using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Masters.PhysioMaster
{
    public class PhysioTherapyMasterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
