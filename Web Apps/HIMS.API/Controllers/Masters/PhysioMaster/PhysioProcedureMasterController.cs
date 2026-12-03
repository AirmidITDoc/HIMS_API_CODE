using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Masters.PhysioMaster
{
    public class PhysioProcedureMasterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
