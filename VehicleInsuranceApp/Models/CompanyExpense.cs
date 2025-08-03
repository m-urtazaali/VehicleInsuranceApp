using System;
using System.Collections.Generic;

namespace VehicleInsuranceApp.Models;

public partial class CompanyExpense
{
    public int ExpenseId { get; set; }

    public DateOnly? ExpenseDate { get; set; }

    public string? ExpenseType { get; set; }

    public decimal? ExpenseAmount { get; set; }
}
