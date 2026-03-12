using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/26/2026
    /// Summary: This class creates fake shipment data used for testing
    ///          functionality without connecting to the database.
    /// Last updated by:
    /// Last updated: 
    /// Changes: ShipmentAccessorFake Initial Creation.
    /// </summary>
    public class ShipmentAccessorFake : IShipmentAccessor
    {
        private List<Shipment> _shipments = new List<Shipment>();

        public ShipmentAccessorFake()
        {
            // Shipment 1 - delivered
            _shipments.Add(new Shipment()
            {
                ShipmentID = 1000000,
                UserID = "77777777-7777-7777-7777-777777777777",
                DonationRequestID = 10000,
                ShipperID = 1,
                Instructions = "Fragile items - handle with care",
                IsActive = true,
                SendOutTime = DateTime.Now.AddDays(5).AddHours(8),       // in 5 days  at 8:00 AM
                ReceivedTime = DateTime.Now.AddDays(5).AddHours(12).AddMinutes(30), // in 5 days  at 12:30 PM
                LastRecordedTemp = 20.5m
            });

            // Shipment 2 - delivered
            _shipments.Add(new Shipment()
            {
                ShipmentID = 1000001,
                UserID = "88888888-8888-8888-8888-888888888888",
                DonationRequestID = 10001,
                ShipperID = 2,
                Instructions = "Leave with reception",
                IsActive = true,
                SendOutTime = DateTime.Now.AddDays(4).AddHours(9).AddMinutes(15),  // in 4 days  at 9:15 AM
                ReceivedTime = DateTime.Now.AddDays(4).AddHours(11).AddMinutes(45), // in 4 days  at 11:45 AM
                LastRecordedTemp = null
            });

            // Shipment 3 - in transit
            _shipments.Add(new Shipment()
            {
                ShipmentID = 1000002,
                UserID = "99999999-9999-9999-9999-999999999999",
                DonationRequestID = 10002,
                ShipperID = 3,
                Instructions = "Perishable - keep refrigerated",
                IsActive = true,
                SendOutTime = DateTime.Now.AddDays(3).AddHours(7).AddMinutes(30), // in 3 days at 7:30 AM
                ReceivedTime = null,  // not yet received
                LastRecordedTemp = 4.0m
            });

            // Shipment 4 - completed 
            _shipments.Add(new Shipment()
            {
                ShipmentID = 1000003,
                UserID = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
                DonationRequestID = 10003,
                ShipperID = 4,
                Instructions = "Volunteer pickup",
                IsActive = true,
                SendOutTime = DateTime.Now.AddDays(2).AddHours(14),      // in 2 days at 2:00 PM
                ReceivedTime = DateTime.Now.AddDays(-2).AddHours(16).AddMinutes(20), // in 2 days at 4:20 PM
                LastRecordedTemp = 18.0m
            });

            // Shipment 5 -  not yet sent
            _shipments.Add(new Shipment()
            {
                ShipmentID = 1000004,
                UserID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                DonationRequestID = 10004,
                ShipperID = 5,
                Instructions = "Deliver to back entrance",
                IsActive = true,
                SendOutTime = null,         // not yet sent
                ReceivedTime = null,        // not yet received
                LastRecordedTemp = 22.3m
            });
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method creates a shipment object from the fake data.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: InsertShipment Initial Creation.
        /// </summary>
        public int InsertShipment(Shipment shipment)
        {
            int newShipmentId = 1000000;

            if (_shipments.Count > 0)
            {
                newShipmentId = _shipments.Max(s => s.ShipmentID) + 1;
            }
            shipment.ShipmentID = newShipmentId;

            _shipments.Add(new Shipment()
            {
                ShipmentID = shipment.ShipmentID,
                UserID = shipment.UserID,
                DonationRequestID = shipment.DonationRequestID,
                ShipperID = shipment.ShipperID,
                Instructions = shipment.Instructions,
                IsActive = shipment.IsActive,
                SendOutTime = shipment.SendOutTime,
                ReceivedTime = shipment.ReceivedTime,
                LastRecordedTemp = shipment.LastRecordedTemp
            });
            return newShipmentId;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method updates current shipment data with new data from the fake data.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: UpdateShipment Initial Creation.
        /// </summary>
        public int UpdateShipment(Shipment newShipment, Shipment oldShipment)
        {
            int result = 0;

            if (oldShipment == null)
            {
                throw new ArgumentNullException(nameof(oldShipment));
            }

            if (newShipment == null)
            {
                throw new ArgumentNullException(nameof(newShipment));
            }

            if (oldShipment.ShipmentID == newShipment.ShipmentID)
            {
                var existingShipment = _shipments.FirstOrDefault(s =>
                    s.UserID == oldShipment.UserID &&
                    s.DonationRequestID == oldShipment.DonationRequestID &&
                    s.ShipperID == oldShipment.ShipperID &&
                    s.Instructions == oldShipment.Instructions &&
                    s.IsActive == oldShipment.IsActive &&
                    s.SendOutTime == oldShipment.SendOutTime &&
                    s.ReceivedTime == oldShipment.ReceivedTime &&
                    s.LastRecordedTemp == oldShipment.LastRecordedTemp
                );

                if (existingShipment != null)
                {
                    existingShipment.UserID = newShipment.UserID;
                    existingShipment.DonationRequestID = newShipment.DonationRequestID;
                    existingShipment.ShipperID = newShipment.ShipperID;
                    existingShipment.Instructions = newShipment.Instructions;
                    existingShipment.IsActive = newShipment.IsActive;
                    existingShipment.SendOutTime = newShipment.SendOutTime;
                    existingShipment.ReceivedTime = newShipment.ReceivedTime;
                    existingShipment.LastRecordedTemp = newShipment.LastRecordedTemp;

                    result = 1;
                }
            }
            return result;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method retrieves all shipments from the fake data.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: SelectAllShipments Initial Creation.
        /// </summary>
        public List<ShipmentVM> SelectAllShipments()
        {
            List<ShipmentVM> shipments = new List<ShipmentVM>();

            foreach (Shipment s in _shipments) // loop over the source list
            {
                shipments.Add(new ShipmentVM()
                {
                    ShipmentID = s.ShipmentID,
                    UserID = s.UserID,
                    DonationRequestID = s.DonationRequestID,
                    ShipperID = s.ShipperID,
                    Instructions = s.Instructions,
                    IsActive = s.IsActive,
                    SendOutTime = s.SendOutTime,
                    ReceivedTime = s.ReceivedTime,
                    LastRecordedTemp = s.LastRecordedTemp,

                    // Fake display fields
                    ShipperName = "Test Shipper",
                    RequesterFullName = "Test User",
                    RequestStreetAddress = "123 Test St",
                    RequestCity = "Test City",
                    RequestState = "IA",
                    RequestZipCode = "00000"
                });
            }
            return shipments;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method retrieves only active shipments from the fake data.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: SelectActiveShipments Initial Creation.
        /// </summary>
        public List<ShipmentVM> SelectActiveShipments(bool isActive = true)
        {
            List<ShipmentVM> shipments = new List<ShipmentVM>();

            foreach (Shipment s in _shipments)
            {
                if (s.IsActive == isActive)
                {
                    shipments.Add(new ShipmentVM()
                    {
                        ShipmentID = s.ShipmentID,
                        UserID = s.UserID,
                        DonationRequestID = s.DonationRequestID,
                        ShipperID = s.ShipperID,
                        Instructions = s.Instructions,
                        IsActive = s.IsActive,
                        SendOutTime = s.SendOutTime,
                        ReceivedTime = s.ReceivedTime,
                        LastRecordedTemp = s.LastRecordedTemp,

                        ShipperName = "Test Shipper",
                        RequesterFullName = "Test User",
                        RequestStreetAddress = "123 Test St",
                        RequestCity = "Test City",
                        RequestState = "IA",
                        RequestZipCode = "00000"
                    });
                }
            }
            return shipments;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method deactivates a shipment from the fake data
        ///          based on the provided ID.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: DeactivateShipment Initial Creation.
        /// </summary>
        public int DeactivateShipment(int shipmentId)
        {
            int rows = 0;

            foreach (var sh in _shipments)
            {
                if (sh.ShipmentID == shipmentId && sh.IsActive)
                {
                    sh.IsActive = false;
                    rows = 1;
                    break;
                }
            }
            return rows;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method activates a shipment from the fake data
        ///          based on the provided ID.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: ActivateShipment Initial Creation.
        /// </summary>
        public int ActivateShipment(int shipmentId)
        {
            int rows = 0;

            foreach (var sh in _shipments)
            {
                if (sh.ShipmentID == shipmentId && !sh.IsActive)
                {
                    sh.IsActive = true;
                    rows = 1;
                    break;
                }
            }
            return rows;
        }
    }
}