using VehicleInsuranceApp.Models;

namespace VehicleInsuranceApp.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalPolicies { get; set; }
        public int TotalClaims { get; set; }
        public decimal? TotalRevenue { get; set; }

        public List<Policy> RecentPolicies { get; set; }

        public List<ClaimStatusSummary> ClaimSummary { get; set; }
    }

    public class ClaimStatusSummary
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }

}
