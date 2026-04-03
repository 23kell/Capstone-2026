

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: This class represents a restricted user record, used for banning and other restrictions.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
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
        public string? Notes { get; set; }

        /// <summary>
        /// Gets the current status of the restriction
        
    /// </summary>
        public string Status
        {
            get
            {
                if (!Active) return "Lifted";
                if (ExpirationDate.HasValue && ExpirationDate.Value <= DateTime.Now) return "Expired";
                if (!ExpirationDate.HasValue) return "Permanent";
                return "Active";
            }
        }

        /// <summary>
        /// Gets the full name of the user (GivenName + FamilyName)
        
    /// </summary>
        public string FullName => string.IsNullOrEmpty(GivenName) && string.IsNullOrEmpty(FamilyName) 
            ? "Unknown" 
            : $"{GivenName} {FamilyName}".Trim();
    }
}
