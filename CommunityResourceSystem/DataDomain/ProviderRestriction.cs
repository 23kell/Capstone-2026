using System;
using System.Collections.Generic;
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
    /// Last Updated: 2026-02-22
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ProviderRestriction
    {
        public int RestrictionID { get; set; }
        public string ProviderID { get; set; }
        public string UserID { get; set; }
        public string RestrictionType { get; set; }
        public string RestrictionReason { get; set; }
        public DateTime? RestrictionDuration { get; set; }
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
    /// Last Updated: 2026-02-24
    /// What Was Changed: Removed unneccesary fields.
    /// </summary>
    public class ProviderRestrictionVM : ProviderRestriction
    {
            public string? ProviderID { get; set; }
            public string? RestrictionType { get; set; }
            public string? FullName { get; set; }
            public string? OrganizationName { get; set; }

            public string? StatusLabel => Active ? "Active" : "Inactive";

            public string? ExpirationText =>
                RestrictionDuration == null
                    ? "Permanent"
                    : RestrictionDuration.Value.ToString("MM/dd/yyyy");
    }
}
