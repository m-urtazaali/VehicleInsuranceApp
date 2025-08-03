using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VehicleInsuranceApp.Models;

namespace VehicleInsuranceApp.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly VehicleInsuranceAppContext _context;

        public ClaimsController(VehicleInsuranceAppContext context)
        {
            _context = context;
        }

        // GET: Claims
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "Admin")
            {
                return View(_context.Claims.ToList());
            }

            if (role == "Customer")
            {
                var userName = HttpContext.Session.GetString("UserName");
                var claims = _context.Claims
                    .Where(c => c.CustomerName == userName)
                    .ToList();

                return View(claims);
            }

            return RedirectToAction("Login", "Auth");
        }

        // GET: Claims/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            if (id == null)
                return NotFound();

            var claim = await _context.Claims
                .Include(c => c.PolicyNumberNavigation)
                .FirstOrDefaultAsync(m => m.ClaimNumber == id);

            if (claim == null)
                return NotFound();

            return View(claim);
        }

        // GET: Claims/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber");
            return View();
        }

        // POST: Claims/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClaimNumber,PolicyNumber,PolicyStartDate,PolicyEndDate,CustomerName,PlaceOfAccident,DateOfAccident,InsuredAmount,ClaimableAmount")] Claim claim)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                claim.Status = "Pending";
                _context.Add(claim);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber", claim.PolicyNumber);
            return View(claim);
        }

        // GET: Claims/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            if (id == null)
                return NotFound();

            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
                return NotFound();

            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber", claim.PolicyNumber);
            return View(claim);
        }

        // POST: Claims/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClaimNumber,PolicyNumber,PolicyStartDate,PolicyEndDate,CustomerName,PlaceOfAccident,DateOfAccident,InsuredAmount,ClaimableAmount,Status")] Claim claim)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            if (id != claim.ClaimNumber)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(claim);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClaimExists(claim.ClaimNumber))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber", claim.PolicyNumber);
            return View(claim);
        }

        // GET: Claims/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            if (id == null)
                return NotFound();

            var claim = await _context.Claims
                .Include(c => c.PolicyNumberNavigation)
                .FirstOrDefaultAsync(m => m.ClaimNumber == id);
            if (claim == null)
                return NotFound();

            return View(claim);
        }

        // POST: Claims/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var claim = await _context.Claims.FindAsync(id);
            if (claim != null)
                _context.Claims.Remove(claim);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: Claims/Approve
        [HttpPost]
        public IActionResult Approve(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                claim.Status = "Approved";
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // POST: Claims/Reject
        [HttpPost]
        public IActionResult Reject(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                claim.Status = "Rejected";
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        private bool ClaimExists(int id)
        {
            return _context.Claims.Any(e => e.ClaimNumber == id);
        }
    }
}
