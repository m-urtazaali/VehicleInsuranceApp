using VehicleInsuranceApp.Models;
using System.Collections.Generic;

public class CustomerDashboardViewModel
{
    public string UserName { get; set; }
    public int ActivePolicyCount { get; set; }
    public int ClaimCount { get; set; }
    public List<Policy> Last3Policies { get; set; }
}
