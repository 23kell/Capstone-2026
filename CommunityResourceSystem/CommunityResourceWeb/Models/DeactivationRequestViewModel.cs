using System.ComponentModel.DataAnnotations;
using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: View model for donation deactivation request form.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public class DeactivationRequestViewModel
    {
        [Required(ErrorMessage = "Please select a donation to deactivate")]
        public string DonationID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide a reason for deactivation")]
        [StringLength(1000, ErrorMessage = "Reason must be less than 1000 characters")]
        public string RequestReason { get; set; } = string.Empty;
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: View model for displaying deactivation requests to users.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public class UserDeactivationRequestsViewModel
    {
        public List<DeactivationRequestDetail> DeactivationRequests { get; set; } = new List<DeactivationRequestDetail>();
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: View model for admin deactivation management page.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public class AdminDeactivationManagementViewModel
    {
        public List<DeactivationRequestDetail> PendingRequests { get; set; } = new List<DeactivationRequestDetail>();
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: View model for admin approval/rejection form.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public class AdminDeactivationActionViewModel
    {
        [Required(ErrorMessage = "Request ID is required")]
        public string DeactivationRequestID { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Admin notes must be less than 1000 characters")]
        public string AdminNotes { get; set; } = string.Empty;
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: View model for displaying all deactivation requests.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public class AdminAllDeactivationRequestsViewModel
    {
        public List<DeactivationRequestDetail> AllRequests { get; set; } = new List<DeactivationRequestDetail>();
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }
    }
}
