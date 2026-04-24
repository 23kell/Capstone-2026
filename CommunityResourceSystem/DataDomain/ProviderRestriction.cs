using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 2026-02-22
    /// Summary: A class for defining the Restrictions provided by a Service Provider.
    /// Last Updated By: Lawson Brandenburg
    /// Last Updated: 2026-04-19
    /// What Was Changed: Added display names for use in web views.
    /// </summary>
    public class ProviderRestriction
    {
        public int RestrictionID { get; set; }
        public string ProviderID { get; set; }
        public string UserID { get; set; }
        [DisplayName("Restriction Type")]
        public string RestrictionType { get; set; }
        [DisplayName("Restriction Reason")]
        public string RestrictionReason { get; set; }
        [DisplayName("Restriction Duration")]
        public DateTime? RestrictionDuration { get; set; }
        [DisplayName("Additional Notes")]
        public string AdditionalNotes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool Active { get; set; }
    }

    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 2026-02-22
    /// Summary: The ViewModel for ProviderRestriction.
    /// Last Updated By: Lawson Brandenburg
    /// Last Updated: 2026-04-19
    /// What Was Changed: Added display names and a converter.
    /// </summary>
    public class ProviderRestrictionVM : ProviderRestriction
    {
        public new string? ProviderID { get; set; }
        [DisplayName("Restriction Type")]
        public new string? RestrictionType { get; set; }
        [DisplayName("Full Name")]
        public string? FullName { get; set; }
        [DisplayName("Organization Name")]
        public string? OrganizationName { get; set; }

        [DisplayName("Restriction Status")]
        public string? StatusLabel => Active ? "Active" : "Inactive";

        [DisplayName("Expiration Date")]
        public string? ExpirationText =>
            RestrictionDuration == null
                ? "Permanent"
                : RestrictionDuration.Value.ToString("MM/dd/yyyy");
        public static ProviderRestrictionVM FromProviderRestriction(ProviderRestrictionVM restriction)
        {
            if (restriction == null)
            {
                return null;
            }
            return new ProviderRestrictionVM
            {
                RestrictionID = restriction.RestrictionID,
                ProviderID = restriction.ProviderID,
                RestrictionType = restriction.RestrictionType,
                UserID = restriction.UserID,
                RestrictionReason = restriction.RestrictionReason,
                RestrictionDuration = restriction.RestrictionDuration,
                AdditionalNotes = restriction.AdditionalNotes,
                Active = restriction.Active,
                FullName = restriction.FullName,
                OrganizationName = restriction.OrganizationName,

            };
        }
    }
}
