using System;
using System.Collections.Generic;

namespace VehicleInsuranceApp.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerAdd { get; set; }

    public long? CustomerPhoneNumber { get; set; }

    public virtual ICollection<Billing> Billings { get; set; } = new List<Billing>();

    public virtual ICollection<Estimate> Estimates { get; set; } = new List<Estimate>();

    public virtual ICollection<Policy> Policies { get; set; } = new List<Policy>();
}
