// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        ViewModel for the Subscription management page (CRS-SR-42).
// Last Updated By: Edward McKeown
// Last Updated:   03/27/2026
// What Was Changed: Added DataAnnotations.

using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the Subscription management page (CRS-SR-42).
    ///          Carries the user's current subscriptions and the list of
    ///          available groups they can still subscribe to.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/27/2026
    /// What Was Changed: Added DataAnnotations.
    /// </summary>
    public class SubscriptionViewModel
    {
        /// <summary>Group names the user is currently subscribed to.</summary>
        public List<string> MySubscriptions { get; set; } = new();

        /// <summary>Groups the user has NOT yet subscribed to.</summary>
        public List<string> AvailableGroups { get; set; } = new();

        /// <summary>
        /// The group name selected by the user for a subscribe or unsubscribe
        /// action. Bound from the form POST.
        /// </summary>
        [Required(ErrorMessage = "Please select a group.")]
        [MaxLength(50, ErrorMessage = "Group name cannot exceed 50 characters.")]
        [Display(Name = "Announcement Group")]
        public string? SelectedGroup { get; set; }
    }
}