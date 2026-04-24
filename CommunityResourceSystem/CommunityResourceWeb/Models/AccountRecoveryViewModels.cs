using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: ViewModel for Step 1 of the Account Recovery web flow (CMW-SYS-05).
    ///          Captures the user's email address so an OTP can be generated and sent.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: ViewModel for Step 2 of the Account Recovery web flow (CMW-SYS-05).
    ///          Captures the OTP code entered by the user. Email is carried forward
    ///          as a hidden field so the controller can look up the token.
    ///          FallbackOtp is populated by the controller when email delivery fails,
    ///          allowing the view to display the code directly in demo environments.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class VerifyOtpViewModel
    {
        [Required]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter the recovery code.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Code must be exactly 6 digits.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Code must be 6 numeric digits.")]
        [Display(Name = "Recovery Code")]
        public string OtpCode { get; set; }

        /// <summary>
        /// Populated when email delivery failed and the OTP is being shown on-screen.
        /// Null when the email was sent successfully.
        /// </summary>
        public string FallbackOtp { get; set; }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: ViewModel for Step 3 of the Account Recovery web flow (CMW-SYS-05).
    ///          Captures the new password and confirm password. UserID is carried
    ///          forward as a hidden field — it is set by the controller after OTP
    ///          verification and is not editable by the user.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ResetPasswordViewModel
    {
        [Required]
        public string UserID { get; set; }

        [Required(ErrorMessage = "New password is required.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must contain uppercase, lowercase, a number, and a special character (@$!%*?&).")]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Please confirm your new password.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm New Password")]
        public string ConfirmPassword { get; set; }
    }
}
