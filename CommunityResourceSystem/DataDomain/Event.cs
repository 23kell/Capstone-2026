using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/05/2026
    /// Summary: This class represents an Event within the system,
    ///          including all information related to it.
    /// Last updated by:
    /// Last updated: 
    /// Changes: Event Initial Creation.
    /// </summary>
    public class Event
    {
        public int EventID { get; set; }                     // int IDENTITY(1000000,1)
        public string? UserID { get; set; }                  // nvarchar(50)
        public int GroupID { get; set; }                     // int
        public string? Location { get; set; }                // nvarchar(150)
        public DateTime EventDateTime { get; set; }          // datetime
        public int VolunteersRequested { get; set; }         // int
        public int VolunteersNeeded { get; set; }            // int
        public string? EventName { get; set; }               // nvarchar(50)
        public string? Description { get; set; }             // nvarchar(500)
        public bool IsActive { get; set; }                   // bit
        public string? Notes { get; set; }                   // nvarchar(500)
        public byte[]? Image { get; set; }                   // varbinary(max)
    }

    public class EventVM : Event
    {
        public string? GroupName { get; set; }
    }
}
