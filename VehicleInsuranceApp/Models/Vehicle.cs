using System;
using System.Collections.Generic;

namespace VehicleInsuranceApp.Models;

public partial class Vehicle
{
    public int VehicleId { get; set; }

    public string? VehicleName { get; set; }

    public string? VehicleOwnerName { get; set; }

    public string? VehicleModel { get; set; }

    public string? VehicleVersion { get; set; }

    public decimal? VehicleRate { get; set; }

    public string? VehicleBodyNumber { get; set; }

    public string? VehicleEngineNumber { get; set; }

    public string? VehicleNumber { get; set; }
}
