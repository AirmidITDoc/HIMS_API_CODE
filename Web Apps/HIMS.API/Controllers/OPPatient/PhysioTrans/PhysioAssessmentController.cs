using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.OPPatient.PhysioTrans
{
    public class PhysioAssessmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
