using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/25/2026
    /// Summary: This class represents a Shipment within the system,
    ///          including all information related to it.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/25/2026
    /// Changes: Shipment Initial Creation.
    /// </summary>
    public class Shipment
    {
        public int ShipmentID { get; set; }                      // int IDENTITY(1000000,1) 
        public string UserID { get; set; } = string.Empty;       // nvarchar(50) 
        public int DonationRequestID { get; set; }                       // int 
        public int? ShipperID { get; set; }                      // int 
        public string? Instructions { get; set; }                // nvarchar(500) 
        public bool IsActive { get; set; }                       // bit
        public DateTime? SendOutTime { get; set; }               // datetime 
        public DateTime? ReceivedTime { get; set; }              // datetime 
        public decimal? LastRecordedTemp { get; set; }           // decimal(3,1) 
    }

    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 2026-02-25
    /// Summary: View model for Shipment that includes additional Shipment related data 
    ///          from related tables (Request, User, Shipper).
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/25/2026
    /// Changes: ShipmentVM Initial Creation.
    /// </summary>
    public class ShipmentVM : Shipment
    {
        public string? ShipperName { get; set; }                 // nvarchar(50) From Shipper table
        public string? RequesterFullName { get; set; }           // Requester's (GivenName + FamilyName)
        public string? RequestStreetAddress { get; set; }        // nvarchar(150) From Request table
        public string? RequestCity { get; set; }                 // nvarchar(100) From Request table
        public string? RequestState { get; set; }                // nvarchar(50) From Request table
        public string? RequestZipCode { get; set; }              //  nvarchar(10) From Request table
    }
}