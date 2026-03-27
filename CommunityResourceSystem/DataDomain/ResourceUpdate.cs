using System;
using System.ComponentModel.DataAnnotations;

namespace DataDomain
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Domain class for a ResourceUpdate — a communication posted
    ///          about a ServiceList program. Links to ServiceList via
    ///          ServiceListID. ServiceName is a join field from ServiceList.
    ///          CRS-SP-45, CRS-SP-46, CRS-SP-47.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/27/2026
    /// What Was Changed: Added DataAnnotations for validation.
    /// </summary>
    public class ResourceUpdate
    {
        public int ResourceUpdateID { get; set; }

        [Required(ErrorMessage = "ServiceListID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ServiceListID must be a positive integer.")]
        public int ServiceListID { get; set; }

        // Join field from ServiceList — not validated here
        public string ServiceName { get; set; }

        [Required(ErrorMessage = "Update title is required.")]
        [MaxLength(200, ErrorMessage = "Update title cannot exceed 200 characters.")]
        public string UpdateTitle { get; set; }

        [Required(ErrorMessage = "Update body is required.")]
        public string UpdateBody { get; set; }

        [Required(ErrorMessage = "Update type is required.")]
        [MaxLength(50, ErrorMessage = "Update type cannot exceed 50 characters.")]
        public string UpdateType { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool Active { get; set; }

        // Detail-only fields — populated by sp_select_resource_update_by_id
        [Url(ErrorMessage = "Website link must be a valid URL.")]
        [MaxLength(500, ErrorMessage = "Website link cannot exceed 500 characters.")]
        public string? WebsiteLink { get; set; }

        [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
        [MaxLength(255, ErrorMessage = "Email cannot exceed 255 characters.")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Phone must be a valid phone number.")]
        [MaxLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        public string? Phone { get; set; }
    }
}