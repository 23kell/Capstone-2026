using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    /// Last Updated By:	Cameron Bredberg
    /// Last Updated:		3/28/2026
    /// What Was Changed:	Added Data Annotations
    /// </summary>
    public class Volunteer
    {
        // Note: VolunteerID is NOT [Required] because it's auto-generated on insert
        // [StringLength(50, ErrorMessage = "Volunteer ID cannot exceed 50 characters")]
        public int VolunteerID { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        [StringLength(50, ErrorMessage = "User ID cannot exceed 50 characters")]
        public string UserID { get; set; }

        [Required(ErrorMessage = "Group ID is required")]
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

    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 04/24/2026
    /// Summary: View Model for Volunteer including User Email
    /// </summary>
    public class VolunteerVM : Volunteer
    {
        public string Email { get; set; }
    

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
