using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System;
using System.Linq;
using Rotativa.AspNetCore;
using VehicleInsuranceApp.Models;

public class ReportsController : Controller
{
    private readonly VehicleInsuranceAppContext _context;

    public ReportsController(VehicleInsuranceAppContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        return View();
    }

    public IActionResult MonthlySales()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var sales = _context.Policies
            .GroupBy(p => p.PolicyDate.Value.Month)
            .Select(g => new
            {
                Month = g.Key,
                Count = g.Count(),
                Total = g.Sum(p => p.VehicleRate)
            })
            .OrderBy(x => x.Month)
            .ToList();

        return View(sales);
    }

    public IActionResult ClaimsReport()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var claims = _context.Claims.ToList();
        return View(claims);
    }

    public IActionResult Renewals()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var today = DateOnly.FromDateTime(DateTime.Today);

        var upcoming = _context.Policies
            .AsEnumerable()
            .Where(p => p.PolicyEndDate > today &&
                        p.PolicyEndDate <= today.AddDays(30))
            .ToList();

        return View(upcoming);
    }


    public IActionResult Lapsed()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var today = DateOnly.FromDateTime(DateTime.Today);

        var lapsed = _context.Policies
            .AsEnumerable()
            .Where(p => p.PolicyEndDate < today)
            .ToList();

        return View(lapsed);
    }

    public IActionResult ExportPoliciesToPdf()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var policies = _context.Policies.ToList();

        return new ViewAsPdf("ExportPoliciesPdf", policies)
        {
            PageSize = Rotativa.AspNetCore.Options.Size.A4,
            PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
            FileName = "PoliciesReport.pdf"
        };
    }
    public IActionResult ExportClaimsToPdf()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var claims = _context.Claims.ToList();
        return new ViewAsPdf("ExportClaimsPdf", claims)
        {
            FileName = "ClaimsReport.pdf",
            PageSize = Rotativa.AspNetCore.Options.Size.A4
        };
    }
    public IActionResult ExportMonthlySalesToPdf()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var sales = _context.Policies
            .GroupBy(p => p.PolicyDate.Value.Month)
            .Select(g => new
            {
                Month = g.Key,
                Count = g.Count(),
                Total = g.Sum(p => p.VehicleRate)
            }).ToList();

        return new ViewAsPdf("ExportMonthlySalesPdf", sales)
        {
            FileName = "MonthlySalesReport.pdf"
        };
    }
    public IActionResult ExportLapsedToPdf()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var today = DateOnly.FromDateTime(DateTime.Today);
        var lapsed = _context.Policies
            .Where(p => p.PolicyEndDate < today)
            .ToList();

        return new ViewAsPdf("ExportLapsedPdf", lapsed)
        {
            FileName = "LapsedPolicies.pdf"
        };
    }

    public IActionResult ExportRenewalsToPdf()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Login", "Auth");

        var today = DateOnly.FromDateTime(DateTime.Today);
        var nextMonth = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

        var renewals = _context.Policies
            .Where(p => p.PolicyEndDate >= today && p.PolicyEndDate <= nextMonth)
            .ToList();

        return new ViewAsPdf("ExportRenewalsPdf", renewals)
        {
            FileName = "UpcomingRenewals.pdf"
        };
    }



}
