using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Ethan Thompson
    /// Created: 02/26/2026
    /// Summary: Code representation of the DonationRequestLine table in CommunityDb.
    ///          Stores the line-item details of a donation request, including the
    ///          item being requested, quantity, whether it is perishable, and status.
    /// Last Updated By: Ethan Thompson
    /// Last Updated: 02/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestLine
    {
        public int DonationRequestID { get; set; }
        public string ItemID { get; set; }
        public int Quantity { get; set; }
        public bool Perishable { get; set; }
        public string StatusID { get; set; }
    }
}