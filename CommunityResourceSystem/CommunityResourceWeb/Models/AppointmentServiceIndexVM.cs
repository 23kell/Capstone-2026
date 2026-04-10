using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-03-23
    /// Summary: View Model for Appointment Services list/filter page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-23
    /// What Was Changed: Inital Creation
    /// </summary>
    public class AppointmentServiceIndexVM
    {
        // Filter Inputs
        public string ProviderID { get; set; }
        public string ServiceTypeFilter { get; set; }
        public string StatusFilter { get; set; }

        // Filter options
        public List<string> ServiceTypes { get; set; }

        // Results
        public PaginatedResult<AppointmentServiceVM> Services { get; set; } = new PaginatedResult<AppointmentServiceVM>();

        // Provider Details
        public string ProviderName { get; set; }
    }
}
