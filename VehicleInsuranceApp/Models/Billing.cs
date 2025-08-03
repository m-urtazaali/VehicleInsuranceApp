using System;
using System.Collections.Generic;

namespace VehicleInsuranceApp.Models;

public partial class Billing
{
    public int BillNo { get; set; }

    public int? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public int? PolicyNumber { get; set; }

    public string? CustomerAddProve { get; set; }

    public long? CustomerPhoneNumber { get; set; }

    public string? VehicleName { get; set; }

    public string? VehicleModel { get; set; }

    public decimal? VehicleRate { get; set; }

    public string? VehicleBodyNumber { get; set; }

    public string? VehicleEngineNumber { get; set; }

    public DateOnly? BillingDate { get; set; }

    public decimal? Amount { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Policy? PolicyNumberNavigation { get; set; }
}
