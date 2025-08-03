using System;
using System.Collections.Generic;

namespace VehicleInsuranceApp.Models;

public partial class Estimate
{
    public int EstimateNumber { get; set; }

    public int? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public long? CustomerPhoneNumber { get; set; }

    public string? VehicleName { get; set; }

    public string? VehicleModel { get; set; }

    public decimal? VehicleRate { get; set; }

    public string? VehicleWarranty { get; set; }

    public string? VehiclePolicyType { get; set; }

    public virtual Customer? Customer { get; set; }
}
