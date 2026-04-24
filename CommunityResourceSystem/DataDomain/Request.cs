/// <summary>
/// Creator: Mouftaou Orou Dramani
/// Created: 01/29/2026
/// Summary: Request data model class
/// Last Updated By: Lawson Brandenburg
/// Last Updated: 04/19/2026
/// What Was Changed: Added display names for views.
/// </summary>
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class Request
    {
        public int RequestID { get; set; }
        public string UserID { get; set; }
        public int VolunteerID { get; set; }
        [DisplayName("Request Type")]
        public string RequestTypeID { get; set; }
        [DisplayName("Request Description")]
        public string RequestDescription { get; set; }
        [DisplayName("Starting Time")]
        public DateTime StartDateTime { get; set; }
        [DisplayName("Starting Address")]
        public string StartAddress { get; set; }
        [DisplayName("Ending Time")]
        public DateTime EndDateTime { get; set; }
        [DisplayName("Ending Address")]
        public string EndAddress { get; set; }
        public bool Active { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public DateTime? DateCancelled { get; set; }
        public int CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }

        [DisplayName("Cancellation Reason")]
        public string? CancellationReason { get; set; }

        [DisplayName("Request Status")]
        public string RequestStatus { get; set; }
    }

    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 04/15/2026
    /// Summary: The RequestVM which is used to hold the full name of the given user.
    /// Last Updated By: Lawson Brandenburg
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class RequestVM : Request
    {
        [DisplayName("Full Name")]
        public string FullName { get; set; }
    }
}
