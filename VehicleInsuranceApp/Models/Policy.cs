using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace VehicleInsuranceApp.Models;

public partial class Policy
{
    public int PolicyNumber { get; set; }

    public DateOnly? PolicyDate { get; set; }

    public int? PolicyDuration { get; set; }
    [NotMapped]
    public DateOnly? PolicyEndDate
    {
        get
        {
            return PolicyDate?.AddMonths(PolicyDuration ?? 0);
        }
    }
    public int? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerAdd { get; set; }

    public long? CustomerPhoneNumber { get; set; }

    public string? VehicleNumber { get; set; }

    public string? VehicleName { get; set; }

    public string? VehicleModel { get; set; }

    public string? VehicleVersion { get; set; }

    public decimal? VehicleRate { get; set; }

    public string? VehicleWarranty { get; set; }

    public string? VehicleBodyNumber { get; set; }

    public string? VehicleEngineNumber { get; set; }

    public string? CustomerAddProve { get; set; }

    public virtual ICollection<Billing> Billings { get; set; } = new List<Billing>();

    public virtual ICollection<Claim> Claims { get; set; } = new List<Claim>();

    public virtual Customer? Customer { get; set; }
}
