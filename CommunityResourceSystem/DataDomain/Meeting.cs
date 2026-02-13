using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 01/28/2026
    /// Summary: The data domain object representing a meeting.
    /// Last updated by: Lawson Brandenburg
    /// Last updated: 01/28/2026
    /// Changes: Initial Creation.
    /// </summary>
    public class Meeting
    {
        public int MeetingID { get; set; }
        public string MeetingName { get; set; }
        public string MeetingType { get; set; }
        public string Limitations { get; set; }
        public string MeetingDescription { get; set; }
        public string MeetingAddress { get; set; }
        public string MeetingFrequency { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string MeetingDay { get; set; }
        public int MaxCapacity { get; set;}
        public DateTime CreatedAt { get; set;}
        public DateTime UpdatedAt { get; set; }
        public bool Active { get; set; }
        public int SponsorID { get; set; }
        public string Notes { get; set; }
    }
}
