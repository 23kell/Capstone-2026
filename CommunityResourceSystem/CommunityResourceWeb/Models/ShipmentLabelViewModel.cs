using System;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 04/08/2026
    /// Summary: ViewModel for shipment label printing, containing all 
    ///          necessary information for the shipping label display.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 04/08/2026
    /// Changes: Initial creation for web shipment label feature.
    /// </summary>
    public class ShipmentLabelViewModel
    {
        public int ShipmentID { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ShipperName { get; set; } = string.Empty;
        public string RequesterFullName { get; set; } = string.Empty;
        public string StreetAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public DateTime? SendOutTime { get; set; }
        public DateTime? ReceivedTime { get; set; }
        public decimal? LastRecordedTemp { get; set; }
        public string Instructions { get; set; } = string.Empty;
        public DateTime GeneratedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Formatted destination address for display
        /// </summary>
        public string FormattedAddress => $"{StreetAddress}, {City}, {State} {ZipCode}";

        /// <summary>
        /// Formatted temperature display
        /// </summary>
        public string FormattedTemperature => LastRecordedTemp.HasValue 
            ? $"{LastRecordedTemp.Value:F1} °C" 
            : "N/A";

        /// <summary>
        /// Constructor that populates from ShipmentVM
        /// </summary>
        public ShipmentLabelViewModel(DataDomain.ShipmentVM shipment, DataDomain.DonationRequest request)
        {
            ShipmentID = shipment.ShipmentID;
            Status = shipment.IsActive ? "Active" : "Inactive";
            ShipperName = shipment.ShipperName ?? "N/A";
            RequesterFullName = shipment.RequesterFullName ?? "N/A";
            SendOutTime = shipment.SendOutTime;
            ReceivedTime = shipment.ReceivedTime;
            LastRecordedTemp = shipment.LastRecordedTemp;
            Instructions = shipment.Instructions ?? "None";

            if (request != null)
            {
                StreetAddress = request.StreetAddress ?? string.Empty;
                City = request.City ?? string.Empty;
                State = request.State ?? string.Empty;
                ZipCode = request.ZipCode ?? string.Empty;
            }
        }
    }
}
