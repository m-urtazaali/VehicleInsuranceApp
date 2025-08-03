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
    public class BillingsController : Controller
    {
        private readonly VehicleInsuranceAppContext _context;

        public BillingsController(VehicleInsuranceAppContext context)
        {
            _context = context;
        }

        // GET: Billings
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "Admin")
                return View(_context.Billings.ToList());

            if (role == "Customer")
            {
                var userName = HttpContext.Session.GetString("UserName");
                var bills = _context.Billings
                    .Where(b => b.CustomerName == userName)
                    .ToList();

                return View(bills);
            }

            return RedirectToAction("Login", "Auth");
        }


        // GET: Billings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var billing = await _context.Billings
                .Include(b => b.Customer)
                .Include(b => b.PolicyNumberNavigation)
                .FirstOrDefaultAsync(m => m.BillNo == id);
            if (billing == null)
            {
                return NotFound();
            }

            return View(billing);
        }

        // GET: Billings/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber");
            return View();
        }

        // POST: Billings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BillNo,CustomerId,CustomerName,PolicyNumber,CustomerAddProve,CustomerPhoneNumber,VehicleName,VehicleModel,VehicleRate,VehicleBodyNumber,VehicleEngineNumber,BillingDate,Amount")] Billing billing)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (ModelState.IsValid)
            {
                _context.Add(billing);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", billing.CustomerId);
            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber", billing.PolicyNumber);
            return View(billing);
        }

        // GET: Billings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var billing = await _context.Billings.FindAsync(id);
            if (billing == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", billing.CustomerId);
            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber", billing.PolicyNumber);
            return View(billing);
        }

        // POST: Billings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BillNo,CustomerId,CustomerName,PolicyNumber,CustomerAddProve,CustomerPhoneNumber,VehicleName,VehicleModel,VehicleRate,VehicleBodyNumber,VehicleEngineNumber,BillingDate,Amount")] Billing billing)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id != billing.BillNo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(billing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BillingExists(billing.BillNo))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", billing.CustomerId);
            ViewData["PolicyNumber"] = new SelectList(_context.Policies, "PolicyNumber", "PolicyNumber", billing.PolicyNumber);
            return View(billing);
        }

        // GET: Billings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var billing = await _context.Billings
                .Include(b => b.Customer)
                .Include(b => b.PolicyNumberNavigation)
                .FirstOrDefaultAsync(m => m.BillNo == id);
            if (billing == null)
            {
                return NotFound();
            }

            return View(billing);
        }

        // POST: Billings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            var billing = await _context.Billings.FindAsync(id);
            if (billing != null)
            {
                _context.Billings.Remove(billing);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BillingExists(int id)
        {
            return _context.Billings.Any(e => e.BillNo == id);
        }
    }
}
