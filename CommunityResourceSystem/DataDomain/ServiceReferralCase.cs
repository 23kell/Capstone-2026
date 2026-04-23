using System;

namespace DataDomain
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Domain class representing the ServiceReferralCase
    ///                   table. The Employee-actor analog of Referral — a
    ///                   social-worker-managed case opened on behalf of a
    ///                   client. Unlike Referral, this record has
    ///                   assignment, case-closure, and an optional link
    ///                   back to the civilian-submitted Referral that
    ///                   triggered it (SourceRecipientReferralID).
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCase
    {
        public int CaseID { get; set; }

        // Ownership
        public string ClientUserID { get; set; }
        public string CreatedByEmployeeID { get; set; }

        // Assignment (all optional)
        public string AssignedEmployeeID { get; set; }
        public string AssignedServiceProviderID { get; set; }
        public int? AssignedServiceListID { get; set; }

        // Content
        public string CaseTitle { get; set; }
        public string CaseDescription { get; set; }
        public string ReferralType { get; set; }
        public string Priority { get; set; }

        // Lifecycle
        public string Status { get; set; }
        public DateTime OpenedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public string ClosureReason { get; set; }
        public string ClosedByEmployeeID { get; set; }

        // Optional link to the civilian-submitted referral that triggered this case
        public int? SourceRecipientReferralID { get; set; }
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          ViewModel for ServiceReferralCase objects. Carries
    ///                   the joined display values (client display name,
    ///                   assigned employee display name, provider
    ///                   organization name) that the raw domain object
    ///                   does not hold.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseVM : ServiceReferralCase
    {
        public string ClientDisplayName { get; set; }
        public string AssignedEmployeeDisplayName { get; set; }
        public string AssignedProviderOrganizationName { get; set; }
        public string CreatedByEmployeeDisplayName { get; set; }
        public string ClosedByEmployeeDisplayName { get; set; }
    }
}
