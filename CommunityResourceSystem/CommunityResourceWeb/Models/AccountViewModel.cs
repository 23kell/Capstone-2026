/// Creator:        Celeste Brammer
/// Created:        03/27/2026
/// Summary:        View model for the account creation form. Carries all info,
///                 including password, from the form
/// Last Updated By: Cameron Bredberg
/// Last Updated:    04/17/2026
/// What Was Changed: Remove street address restrictions so that people with apartments can register
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    public class AccountViewModel
    {
        [Required(ErrorMessage = "Given Name is required.")]
        [Display(Name = "Given Name")]
        [StringLength(100, ErrorMessage = "Given Name cannot exceed 100 characters")]
        public string GivenName { get; set; }

        [Required(ErrorMessage = "Family Name is required.")]
        [Display(Name = "Family Name")]
        [StringLength(100, ErrorMessage = "Family Name cannot exceed 100 characters")]
        public string FamilyName { get; set; }

        [Display(Name = "Phone Number")]
        [RegularExpression("^(\\+\\d{1,2}\\s?)?\\(?\\d{3}\\)?[\\s.-]?\\d{3}[\\s.-]?\\d{4}$", ErrorMessage = "Please enter a valid phone number")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "ZIP Code")]
        [Required(ErrorMessage = "ZIP Code is required")]
        [RegularExpression("^[0-9]{5}$|^[0-9]{5}-[0-9]{4}$", ErrorMessage = "Please enter a valid ZIP code")]
        public string ZipCode { get; set; }

        [Display(Name = "Street Address")]
        // [RegularExpression("^\\d+ [a-zA-Z. ]+", ErrorMessage = "Invalid street address (Enter in the pattern \"101 Example Road\")")]
        [StringLength(100, ErrorMessage = "Street Address cannot exceed 100 characters")]
        public string? StreetAddress { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [RegularExpression("^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$", ErrorMessage = "Please enter a valid Email address")]
        [StringLength(255, ErrorMessage = "Given Name cannot exceed 255 characters")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }
        // Password is hashed when sent to manager menthods
        [Required(ErrorMessage = "Password is required.")]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
