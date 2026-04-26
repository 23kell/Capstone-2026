using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 02/27/2026   
    /// Summary: Data class for Receiving Records
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added Category field
    
    /// </summary>
    public class ReceivingRecord
    {
        public int ReceivingRecordID { get; set; }
        public int? PerishableBatchID { get; set; }
        public string? ItemID { get; set; }
        public string? DonorID { get; set; }
        public string? ReceivingUserID { get; set; }
        public DateTime DateReceived { get; set; }
        public string? Notes { get; set; }
        public string? Unit { get; set; }
        public bool Active { get; set; }
        public string? Category { get; set; }
    }
    public class ReceivingRecordVM : ReceivingRecord
    {
        public string Email { get; set; }
    }
}
