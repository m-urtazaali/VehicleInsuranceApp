using System;
using System.Collections.Generic;

namespace VehicleInsuranceApp.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string? PasswordHash { get; set; }

    public string? Role { get; set; }
}
