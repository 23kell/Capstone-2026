using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 04/14/2026
    /// Summary: View model for meetings that contains a string of types for populating a 
    ///         drop down.
    /// Last Updated By: Lawson Bradenburg
    /// Last Updated: 04/14/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class MeetingViewModel : Meeting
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
        public int MaxCapacity { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool Active { get; set; }
        public int SponsorID { get; set; }
        public string? Notes { get; set; }
        public List<String>? MeetingTypes { get; set; }
    }
}
