using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VehicleInsuranceApp.Models;

namespace VehicleInsuranceApp.Controllers
{
    public class EstimatesController : Controller
    {
        private readonly VehicleInsuranceAppContext _context;

        public EstimatesController(VehicleInsuranceAppContext context)
        {
            _context = context;
        }

        // GET: Estimates
       public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "Admin")
                return View(_context.Estimates.ToList());

            if (role == "Customer")
            {
                var userName = HttpContext.Session.GetString("UserName");
                var estimates = _context.Estimates
                    .Where(e => e.CustomerName == userName)
                    .ToList();

                return View(estimates);
            }

            return RedirectToAction("Login", "Auth");
        }


        // GET: Estimates/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            if (id == null)
            {
                return NotFound();
            }

            var estimate = await _context.Estimates
                .Include(e => e.Customer)
                .FirstOrDefaultAsync(m => m.EstimateNumber == id);
            if (estimate == null)
            {
                return NotFound();
            }

            return View(estimate);
        }

        // GET: Estimates/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            return View();
        }

        // POST: Estimates/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstimateNumber,CustomerId,CustomerName,CustomerPhoneNumber,VehicleName,VehicleModel,VehicleRate,VehicleWarranty,VehiclePolicyType")] Estimate estimate)
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                _context.Add(estimate);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", estimate.CustomerId);
            return View(estimate);
        }

        // GET: Estimates/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            if (id == null)
            {
                return NotFound();
            }

            var estimate = await _context.Estimates.FindAsync(id);
            if (estimate == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", estimate.CustomerId);
            return View(estimate);
        }

        // POST: Estimates/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EstimateNumber,CustomerId,CustomerName,CustomerPhoneNumber,VehicleName,VehicleModel,VehicleRate,VehicleWarranty,VehiclePolicyType")] Estimate estimate)
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            if (id != estimate.EstimateNumber)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estimate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstimateExists(estimate.EstimateNumber))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", estimate.CustomerId);
            return View(estimate);
        }

        // GET: Estimates/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            if (id == null)
            {
                return NotFound();
            }

            var estimate = await _context.Estimates
                .Include(e => e.Customer)
                .FirstOrDefaultAsync(m => m.EstimateNumber == id);
            if (estimate == null)
            {
                return NotFound();
            }

            return View(estimate);
        }

        // POST: Estimates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Role") == null)
                return RedirectToAction("Login", "Auth");

            var estimate = await _context.Estimates.FindAsync(id);
            if (estimate != null)
            {
                _context.Estimates.Remove(estimate);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstimateExists(int id)
        {
            return _context.Estimates.Any(e => e.EstimateNumber == id);
        }
    }
}
