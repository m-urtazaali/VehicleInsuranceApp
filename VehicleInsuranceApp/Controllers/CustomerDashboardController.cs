using Microsoft.AspNetCore.Mvc;
using VehicleInsuranceApp.Models;

public class CustomerDashboardController : Controller
{
    private readonly VehicleInsuranceAppContext _context;

    public CustomerDashboardController(VehicleInsuranceAppContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("Role") != "Customer")
            return RedirectToAction("Login", "Auth");

        var username = HttpContext.Session.GetString("UserName");

        var model = new CustomerDashboardViewModel
        {
            UserName = username,
            ActivePolicyCount = _context.Policies.Count(p => p.CustomerName == username),
            ClaimCount = _context.Claims.Count(c => c.CustomerName == username),
            Last3Policies = _context.Policies
                .Where(p => p.CustomerName == username)
                .OrderByDescending(p => p.PolicyNumber)
                .Take(3)
                .ToList()
        };

        return View(model);
    }
}
