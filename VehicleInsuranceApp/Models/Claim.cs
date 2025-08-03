using System;
using System.Collections.Generic;

namespace VehicleInsuranceApp.Models;

public partial class Claim
{
    public int ClaimNumber { get; set; }

    public int? PolicyNumber { get; set; }

    public DateOnly? PolicyStartDate { get; set; }

    public DateOnly? PolicyEndDate { get; set; }

    public string? CustomerName { get; set; }

    public string? PlaceOfAccident { get; set; }

    public DateOnly? DateOfAccident { get; set; }

    public decimal? InsuredAmount { get; set; }

    public decimal? ClaimableAmount { get; set; }

    public virtual Policy? PolicyNumberNavigation { get; set; }
    public string? Status { get; set; }
}
