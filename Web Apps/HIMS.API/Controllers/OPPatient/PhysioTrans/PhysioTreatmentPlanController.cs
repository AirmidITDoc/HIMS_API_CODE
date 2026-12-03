using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OPPatient.PhysioTrans
{
    public class PhysioTreatmentPlanController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
