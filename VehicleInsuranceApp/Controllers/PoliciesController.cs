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
    public class PoliciesController : Controller
    {
        private readonly VehicleInsuranceAppContext _context;

        public PoliciesController(VehicleInsuranceAppContext context)
        {
            _context = context;
        }

        // GET: Policies
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role == "Admin")
            {
                return View(_context.Policies.ToList()); 
            }
            else if (role == "Customer")
            {
                var userName = HttpContext.Session.GetString("UserName");
                var userPolicies = _context.Policies
                    .Where(p => p.CustomerName == userName)
                    .ToList();

                return View(userPolicies);
            }

            return RedirectToAction("Login", "Auth");
        }


        // GET: Policies/Details/5
        public IActionResult Details(int? id)
        {
            var policy = _context.Policies.Find(id);
            var role = HttpContext.Session.GetString("Role");

            if (role == "Customer")
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (policy.CustomerName != userName)
                    return RedirectToAction("Index");
            }

            return View(policy);
        }


        // GET: Policies/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            return View();
        }

        // POST: Policies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PolicyNumber,PolicyDate,PolicyDuration,CustomerId,CustomerName,CustomerAdd,CustomerPhoneNumber,VehicleNumber,VehicleName,VehicleModel,VehicleVersion,VehicleRate,VehicleWarranty,VehicleBodyNumber,VehicleEngineNumber,CustomerAddProve")] Policy policy)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (ModelState.IsValid)
            {
                _context.Add(policy);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", policy.CustomerId);
            return View(policy);
        }

        // GET: Policies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var policy = await _context.Policies.FindAsync(id);
            if (policy == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", policy.CustomerId);
            return View(policy);
        }

        // POST: Policies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PolicyNumber,PolicyDate,PolicyDuration,CustomerId,CustomerName,CustomerAdd,CustomerPhoneNumber,VehicleNumber,VehicleName,VehicleModel,VehicleVersion,VehicleRate,VehicleWarranty,VehicleBodyNumber,VehicleEngineNumber,CustomerAddProve")] Policy policy)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id != policy.PolicyNumber)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(policy);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PolicyExists(policy.PolicyNumber))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", policy.CustomerId);
            return View(policy);
        }

        // GET: Policies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var policy = await _context.Policies
                .Include(p => p.Customer)
                .FirstOrDefaultAsync(m => m.PolicyNumber == id);
            if (policy == null)
            {
                return NotFound();
            }

            return View(policy);
        }

        // POST: Policies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            var policy = await _context.Policies.FindAsync(id);
            if (policy != null)
            {
                _context.Policies.Remove(policy);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PolicyExists(int id)
        {
            return _context.Policies.Any(e => e.PolicyNumber == id);
        }
    }
}
