// Creator:        Edward McKeown
// Created:        03/09/2026
// Summary:        View model for the Account/Login form. Carries email and password
//                 from the POST body. Required validation mirrors WPF LoginPage input checks.
// Last Updated By: Edward McKeown
// Last Updated:    03/09/2026
// What Was Changed: Initial Creation.

using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/09/2026
    /// Summary: Carries the email and password fields submitted from the Login form.
    ///          DataAnnotations enforce the same validation rules as the WPF LoginPage.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/09/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>The user's email address used as their login identifier.</summary>
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        /// <summary>The user's plain-text password (hashed before being sent to the accessor).</summary>
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}