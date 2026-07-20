using Microsoft.AspNetCore.Mvc;
using SewaPatra.BusinessLayer;
using SewaPatra.Models.ReportModels;

namespace SewaPatra.Controllers
{
    public class ReportController : Controller
    {
        private readonly ReportService _reportService;
        public ReportController(ReportService reportService)
        {
            _reportService = reportService;
        }

        public IActionResult SewaPatraIsueRegister() 
        {
            List<SewaPatraIssueRegister> sewaPatraIssueRegisters = _reportService.GetSewaPatraIssueRegister();
            return View(sewaPatraIssueRegisters);
        }

        public IActionResult SewaPatraReceiptRegister()
        {
            List<SewaPatraReceiptRegister> sewaPatraReceiptRegisters = _reportService.GetSewaPatraReceiptRegister();
            return View(sewaPatraReceiptRegisters);
        }
        public IActionResult SewaPatraDueDetails() 
        {
            List<SewaPatraDueReport> sewaPatraDueReports = _reportService.GetSewaPatraDueReport();
            return View(sewaPatraDueReports);
        }
    }
}