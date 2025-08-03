using Microsoft.AspNetCore.Mvc;
using VehicleInsuranceApp.Models;
using VehicleInsuranceApp.ViewModels;

public class AuthController : Controller
{
    private readonly VehicleInsuranceAppContext _context;

    public AuthController(VehicleInsuranceAppContext context)
    {
        _context = context;
    }

    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = _context.Users.FirstOrDefault(u =>
                u.UserName == model.UserName && u.PasswordHash == model.Password); 

            if (user != null)
            {
                HttpContext.Session.SetString("UserName", user.UserName);
                HttpContext.Session.SetString("Role", user.Role);
                HttpContext.Session.SetInt32("UserID", user.UserId);


                return RedirectToAction("Index", user.Role == "Admin" ? "Dashboard" : "CustomerDashboard");

            }

            ViewBag.Error = "Invalid credentials.";
        }

        return View(model);
    }
    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            bool exists = _context.Users.Any(u => u.UserName == model.UserName);
            if (exists)
            {
                ViewBag.Error = "Username already exists.";
                return View(model);
            }

            var user = new User
            {
                UserName = model.UserName,
                PasswordHash = model.Password, 
                Role = "Customer"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        return View(model);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
