using System;
using System.ComponentModel.DataAnnotations;

namespace DataDomain
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Domain class representing a recipient's subscription to an
    ///          announcement group. Links a UserID to a GroupsName from the
    ///          Announcement table. CRS-SR-42 (Subscribe for Announcements).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/27/2026
    /// What Was Changed: Added DataAnnotations for validation.
    /// </summary>
    public class AnnouncementSubscription
    {
        public int SubscriptionID { get; set; }

        [Required(ErrorMessage = "UserID is required.")]
        [MaxLength(128, ErrorMessage = "UserID cannot exceed 128 characters.")]
        public string UserID { get; set; }

        [Required(ErrorMessage = "GroupsName group name is required.")]
        [MaxLength(50, ErrorMessage = "GroupsName cannot exceed 50 characters.")]
        public string GroupsName { get; set; }

        public DateTime SubscribedAt { get; set; }

        public bool Active { get; set; }
    }
}