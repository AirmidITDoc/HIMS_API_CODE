using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OPPatient.PhysioTrans
{
    public class PhysioRegistrationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
