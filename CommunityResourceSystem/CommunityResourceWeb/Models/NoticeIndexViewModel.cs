using DataDomain;
using System.Collections.Generic;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 04/07/2026
    /// Summary: ViewModel used to display and filter active Notice records in the Index view, including filter criteria and a list of notices.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/07/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public class NoticeIndexViewModel
    {
        /// <summary>
        /// The list of notices displayed in the Index view.
        /// </summary>
        public List<Notice> Notices { get; set; } = new List<Notice>();

        /// <summary>
        /// The selected target type filter (e.g., System, Course, Section).
        /// </summary>
        public string TargetType { get; set; }

        /// <summary>
        /// The selected target ID filter.
        /// </summary>
        public string TargetID { get; set; }
    }
}