using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 03/06/2026
    /// Summary: This class represents shipping information
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    /// </summary>
    public class PickupDeliveryDetail
    {
        public int PickupDeliveryDetailID { get; set; }
        public string? UserID { get; set; }
        public string? Status { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? SpecialInstruction { get; set; }
    }
}
