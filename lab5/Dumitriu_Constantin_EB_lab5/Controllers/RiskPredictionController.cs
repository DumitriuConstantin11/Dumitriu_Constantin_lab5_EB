using Microsoft.AspNetCore.Mvc;
using Dumitriu_Constantin_EB_lab5.Models;
using Dumitriu_Constantin_EB_lab5.Services;
using System.Threading.Tasks;

namespace Dumitriu_Constantin_EB_lab5.Controllers
{
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;
        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }
        //GET: /RiskPrediction/Index
        [HttpGet]
        public IActionResult Index()
        {
            var model = new RiskPredictionViewModel();
            return View(model);
        }
        //POST: /RiskPrediction/Index
        [HttpPost]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var input = new RiskInput
            {
                InspectionType = model.InspectionType,
                ViolationDescription = model.ViolationDescription
            };

            //apelare web api
            var prediction = await _riskService.PredictRiskAsync(input);
            //var prediction = await _riskService.Predi
            model.PredictedRisk = prediction;
            return View(model);
        }
    }
}
