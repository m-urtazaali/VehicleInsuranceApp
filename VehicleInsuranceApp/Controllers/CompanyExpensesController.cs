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
    public class CompanyExpensesController : Controller
    {
        private readonly VehicleInsuranceAppContext _context;

        public CompanyExpensesController(VehicleInsuranceAppContext context)
        {
            _context = context;
        }

        // GET: CompanyExpenses
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            return View(await _context.CompanyExpenses.ToListAsync());
        }

        // GET: CompanyExpenses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var companyExpense = await _context.CompanyExpenses
                .FirstOrDefaultAsync(m => m.ExpenseId == id);
            if (companyExpense == null)
            {
                return NotFound();
            }

            return View(companyExpense);
        }

        // GET: CompanyExpenses/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            return View();
        }

        // POST: CompanyExpenses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ExpenseId,ExpenseDate,ExpenseType,ExpenseAmount")] CompanyExpense companyExpense)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (ModelState.IsValid)
            {
                _context.Add(companyExpense);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(companyExpense);
        }

        // GET: CompanyExpenses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var companyExpense = await _context.CompanyExpenses.FindAsync(id);
            if (companyExpense == null)
            {
                return NotFound();
            }
            return View(companyExpense);
        }

        // POST: CompanyExpenses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ExpenseId,ExpenseDate,ExpenseType,ExpenseAmount")] CompanyExpense companyExpense)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id != companyExpense.ExpenseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(companyExpense);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompanyExpenseExists(companyExpense.ExpenseId))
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
            return View(companyExpense);
        }

        // GET: CompanyExpenses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            if (id == null)
            {
                return NotFound();
            }

            var companyExpense = await _context.CompanyExpenses
                .FirstOrDefaultAsync(m => m.ExpenseId == id);
            if (companyExpense == null)
            {
                return NotFound();
            }

            return View(companyExpense);
        }

        // POST: CompanyExpenses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            var companyExpense = await _context.CompanyExpenses.FindAsync(id);
            if (companyExpense != null)
            {
                _context.CompanyExpenses.Remove(companyExpense);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CompanyExpenseExists(int id)
        {
            return _context.CompanyExpenses.Any(e => e.ExpenseId == id);
        }
    }
}
