using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class DonationRequest
    {
        public int RequestID { get; set; }
        public string? UserID { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? Status { get; set; }
        public PickupDeliveryDetail? DeliveryDetail { get; set; }
        public DateTime RequestDate { get; set; }
        public bool Active { get; set; }
        public List<DonationRequestLine>? RequestLines { get; set; }
    }


    public class DonationRequestLine
    {
        public int DonationRequestLineID { get; set; }
        public string? ItemID { get; set; }
        public int Quantity { get; set; }
        public bool Perishable { get; set; }
        public string? Status { get; set; }
    }
}
