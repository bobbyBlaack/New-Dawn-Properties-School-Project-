using Microsoft.AspNetCore.Mvc;

namespace NewDawnProperties.Controllers
{
    public class TenantController : Controller
    {
        public IActionResult TenantDashboard()
        {
            return View();
        }

        public IActionResult MaintenanceRequests()
        {
            return View();
        }

        public IActionResult MyLease()
        {
            return View();
        }

        public IActionResult PropertyListings()
        {
            return View();
        }

        public IActionResult Payments()
        {
            return View();
        }
    }
}
