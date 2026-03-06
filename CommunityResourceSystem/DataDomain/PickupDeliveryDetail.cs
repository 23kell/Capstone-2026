using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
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
