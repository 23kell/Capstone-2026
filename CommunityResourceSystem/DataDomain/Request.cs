/// <summary>
/// Creator: Mouftaou Orou Dramani
/// Created: 01/29/2026
/// Summary: Request data model class
/// Last Updated By: Mouftaou Orou Dramani
/// Last Updated: 02/05/2026
/// What Was Changed: Add the View all requests feature.
/// </summary>
using System;
using System.Collections.Generic;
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
        public string RequestTypeID { get; set; }
        public string RequestDescription { get; set; }
        public DateTime StartDateTime { get; set; }
        public string StartAddress { get; set; }
        public DateTime EndDateTime { get; set; }
        public string EndAddress { get; set; }
        public bool Active { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public DateTime? DateCancelled { get; set; }
        public int CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public string? CancellationReason { get; set; }
    }
}
