using System;

namespace DataDomain
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Domain model for a Service Provider Application.
    ///                     Represents a prospective provider's submission that is
    ///                     held in the ServiceProviderApplication table pending
    ///                     admin review. Mirrors the fields on ServiceProvider but
    ///                     adds workflow fields: Status, ReviewNotes,
    ///                     ReviewedByUserID, ReviewedAt, and SubmittedAt.
    ///                     CRS-SP-81  — Submit Service Provider Application
    ///                     CRS-SYS-104 — View Pending Applications
    ///                     CRS-SYS-105 — View Application Details
    ///                     CRS-SYS-106 — Approve or Deny Application
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ServiceProviderApplication
    {
        // Primary Key — IDENTITY int; admin-facing only
        public int ApplicationID { get; set; }

        // Foreign Key to User table
        public string UserID { get; set; }

        // Organization Information — mirrors ServiceProvider columns
        public string OrganizationName { get; set; }
        public string ContactName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string ServiceType { get; set; }
        public string Description { get; set; }
        public string Website { get; set; }
        public string OperatingHours { get; set; }

        // Workflow fields
        // Status: "Pending" | "Approved" | "Denied"
        public string Status { get; set; }
        public string ReviewNotes { get; set; }
        public string ReviewedByUserID { get; set; }
        public DateTime? ReviewedAt { get; set; }

        // Audit fields
        public DateTime SubmittedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Default constructor. Sets Status to Pending and
        ///                     SubmittedAt / UpdatedAt to now.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ServiceProviderApplication()
        {
            Status = "Pending";
            SubmittedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Convenience property — returns true when Status is Pending.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool IsPending => Status.Equals("Pending", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns a short display string for debugging.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public override string ToString()
        {
            return $"[App #{ApplicationID}] {OrganizationName} — {ServiceType} ({Status})";
        }
    }
}