using System.ComponentModel.DataAnnotations;

namespace WpfPresentation.ViewModels
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: View model for admin approval/rejection form in WPF.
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
}
