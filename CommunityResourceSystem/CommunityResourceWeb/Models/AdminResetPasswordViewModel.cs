// Creator:        Mouftaou Orou Dramani
// Created:        04/23/2026
// Summary:        View model for the Admin Reset Password form. Carries the target
//                 user's identity fields (read-only display) and the two password
//                 fields the admin types. Data-annotation validation enforces the
//                 8-character minimum and confirms the two entries match before the
//                 POST action is reached.

using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Carries the data needed by the Admin Reset Password confirmation
    ///          page: who is being reset (display only) and the new password
    ///          entered by the administrator (validated, never stored in plain text).
    /// </summary>
    public class AdminResetPasswordViewModel
    {
        [Required]
        public string UserID { get; set; } = "";

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "A new password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "Please confirm the new password.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
