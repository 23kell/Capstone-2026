using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Robert Biggart
    /// Created: 01/26/2026
    /// Summary: The Data Domain Model Class for Course Announcements
    /// Last Updated By: Robert Biggart
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class Announcement
    {
        public string AnnouncementID { get; set; }

        public string AnnouncementTitle { get; set; }

        public string AnnouncementDetails { get; set; }

        public string AnnouncementType { get; set; }

        public string Importance { get; set; }

        public string Location { get; set; }

        public DateTime? BeginDisplayAt { get; set; } = DateTime.Now; // Always Defaults if not set

        public DateTime? EndDisplayAt { get; set; }

        public DateTime? ImportantDateTime { get; set; }

        public string Addressees { get; set; } // Remove

    }
}
