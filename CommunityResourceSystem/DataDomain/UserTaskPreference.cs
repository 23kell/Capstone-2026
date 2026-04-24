using System;

namespace DataDomain
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Represents a user's saved preference for a particular task type.
    ///          Used by the Set Preferred Types of Tasks feature (CRS-VT-86) to
    ///          store which task types a user wants to receive notifications for
    ///          and to pre-filter the upcoming task list.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserTaskPreference
    {
        public string UserID { get; set; } = "";

        public string TaskType { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }
}
