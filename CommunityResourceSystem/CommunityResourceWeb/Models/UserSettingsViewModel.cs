// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        View model for the Account/Settings page (CRS-SYS-103).
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Carries user settings to and from the Settings Razor view.
    ///          Validation attributes keep the POST handler clean.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserSettingsViewModel
    {
        [Display(Name = "Enable message notifications")]
        public bool MessagesOptIn { get; set; } = true;

        [Required]
        [RegularExpression("light|dark", ErrorMessage = "Theme must be 'light' or 'dark'.")]
        [Display(Name = "Color theme")]
        public string Theme { get; set; } = "light";

        [Required]
        [RegularExpression("small|medium|large",
            ErrorMessage = "Font size must be 'small', 'medium', or 'large'.")]
        [Display(Name = "Font size")]
        public string FontSize { get; set; } = "medium";
    }
}