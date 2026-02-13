using System;

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: This class represents a restricted user record, used for banning and other restrictions.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/12/2026
    /// What Was Changed: Added GivenName, FamilyName, and PhoneNumber properties for displaying user details.
    /// </summary>
    public class RestrictedUser
    {
        public int RestrictedUserID { get; set; }
        public string UserID { get; set; } = string.Empty;
        public string RestrictedByUserID { get; set; } = string.Empty;
        public string RestrictionType { get; set; } = string.Empty;
        public string? RestrictionReason { get; set; }
        public DateTime RestrictedAt { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? RestrictionScope { get; set; }
        public string? Email { get; set; }
        public string? GivenName { get; set; }
        public string? FamilyName { get; set; }
        public string? PhoneNumber { get; set; }
        public bool Active { get; set; } = true;

        /// <summary>
        /// Gets the full name of the user (GivenName + FamilyName)
        /// </summary>
        public string FullName => string.IsNullOrEmpty(GivenName) && string.IsNullOrEmpty(FamilyName) 
            ? "Unknown" 
            : $"{GivenName} {FamilyName}".Trim();
    }
}
