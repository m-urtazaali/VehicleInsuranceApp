using Microsoft.AspNetCore.Mvc;
using VehicleInsuranceApp.Models;
using VehicleInsuranceApp.ViewModels;

namespace VehicleInsuranceApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly VehicleInsuranceAppContext _context;

        public DashboardController(VehicleInsuranceAppContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var viewModel = new AdminDashboardViewModel
            {
                TotalCustomers = _context.Customers.Count(),
                TotalPolicies = _context.Policies.Count(),
                TotalClaims = _context.Claims.Count(),
                TotalRevenue = _context.Billings.Sum(b => b.Amount),
                RecentPolicies = _context.Policies
                    .OrderByDescending(p => p.PolicyNumber)
                    .Take(5)
                    .ToList(),
                ClaimSummary = _context.Claims
                    .GroupBy(c => c.ClaimableAmount > 0 ? "Approved" : "Pending")
                    .Select(g => new ClaimStatusSummary
                    {
                        Status = g.Key,
                        Count = g.Count()
                    }).ToList()
            };

            return View(viewModel);
        }
    }

}
