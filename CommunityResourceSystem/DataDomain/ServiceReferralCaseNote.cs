using System;

namespace DataDomain
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Domain class representing a progress note attached
    ///                   to a ServiceReferralCase. Used by CRS-SYS-57
    ///                   (Update Referral Records with Progress Notes or
    ///                   Changes). Each note records the authoring employee
    ///                   and a timestamp — a case can have many notes.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseNote
    {
        public int NoteID { get; set; }
        public int CaseID { get; set; }
        public string AuthorEmployeeID { get; set; }
        public string NoteText { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          ViewModel for progress notes carrying the
    ///                   authoring employee's display name for rendering.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseNoteVM : ServiceReferralCaseNote
    {
        public string AuthorDisplayName { get; set; }
    }
}
