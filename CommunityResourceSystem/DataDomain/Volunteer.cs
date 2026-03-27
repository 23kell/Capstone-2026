using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataDomain
{
    /// <summary>
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Class representing the Volunteer table
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
    /// </summary>
    public class Volunteer
    {
        public int VolunteerID { get; set; }
        public string UserID { get; set; }
        public int GroupID { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public string StatusID { get; set; }
        public string Website { get; set; }
        public string WillingnessDescription { get; set; }
        public int RequestsCompleted { get; set; }
        public int RequestsInProgress { get; set; }
        public string AvgRequestTime { get; set; }
        public DateTime SignedUp { get; set; }
        public string ReviewAvg { get; set; }
        public bool VolunteerHourTrack { get; set; }
        public int VolunteerHours { get; set; }
    }
}
