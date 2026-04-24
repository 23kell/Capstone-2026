using System;

namespace DataDomain
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Domain object representing a coordinator Group record
    ///          (CRS-VT-74 / CRS-VT-75). Maps to the [Group] table created
    ///          by Mohmed Ahmed in Events_db.sql.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class CoordinatorGroup
    {
        public int GroupID { get; set; }
        public string UserID { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}