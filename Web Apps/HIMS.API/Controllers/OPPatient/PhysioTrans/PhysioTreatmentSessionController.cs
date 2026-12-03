using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OPPatient.PhysioTrans
{
    public class PhysioTreatmentSessionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
