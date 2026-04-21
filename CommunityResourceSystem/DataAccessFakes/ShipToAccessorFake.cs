using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessInterfaces;

namespace DataAccessFakes
{
    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This class creates fake data used for testing ship to log-related 
    ///          functionality without connecting to the database.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation
    /// </summary>
    public class ShipToAccessorFake : IShipToAccessor
    {
        List<ShipTo> _shipToLogs = new List<ShipTo>();

        public ShipToAccessorFake()
        {
            _shipToLogs.Add(new ShipTo()
            {
                ShipToID = 1000000,
                UserID = "FakeUser01",
                StreetAddress = "123 Fake Street",
                City = "Cedar Rapids",
                State = "IA",
                Zip = "52401",
                Notes = "Leave at front door",
                Active = true
            });

            _shipToLogs.Add(new ShipTo()
            {
                ShipToID = 1000001,
                UserID = "FakeUser01",
                StreetAddress = "456 Fake Avenue",
                City = "Iowa City",
                State = "IA",
                Zip = "52240",
                Notes = "Ring doorbell",
                Active = true
            });

            _shipToLogs.Add(new ShipTo()
            {
                ShipToID = 1000002,
                UserID = "FakeUser02",
                StreetAddress = "789 Fake Boulevard",
                City = "Des Moines",
                State = "IA",
                Zip = "50301",
                Notes = "",
                Active = false
            });
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/25/2026
        /// Summary: This method inserts a ship to log into the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 03/25/2026
        /// Changes: Initial Creation
        /// </summary>
        public int InsertShipToLog(string userID, string streetAddress, string city, string state, string zip, string notes)
        {
            int result = 0;

            _shipToLogs.Add(new ShipTo()
            {
                ShipToID = _shipToLogs.Count + 1000000,
                UserID = userID,
                StreetAddress = streetAddress,
                City = city,
                State = state,
                Zip = zip,
                Notes = notes,
                Active = true
            });

            result = 1;

            return result;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/25/2026
        /// Summary: This method deactivates a ship to log in the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 03/25/2026
        /// Changes: Initial Creation
        /// </summary>
        public int DeactivateShipToLog(ShipTo selectedShipToLog)
        {
            int result = 0;

            foreach (var shipToLog in _shipToLogs)
            {
                if (shipToLog.ShipToID == selectedShipToLog.ShipToID)
                {
                    shipToLog.Active = false;
                    result++;
                    break;
                }
            }

            if (result == 0)
            {
                throw new ApplicationException("Ship to log not found");
            }

            return result;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/25/2026
        /// Summary: This method retrieves all active ship to logs from the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 03/25/2026
        /// Changes: Initial Creation
        /// </summary>
        public List<ShipTo> SelectAllActiveShipToLogs(string userID)
        {
            List<ShipTo> activeShipToLogs = new List<ShipTo>();

            foreach (ShipTo shipToLog in _shipToLogs)
            {
                if (shipToLog.Active && shipToLog.UserID == userID)
                {
                    activeShipToLogs.Add(shipToLog);
                }
            }

            if (activeShipToLogs.Count == 0)
            {
                throw new ApplicationException("Active ship to logs not found");
            }

            return activeShipToLogs;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/25/2026
        /// Summary: This method updates a ship to log in the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 03/25/2026
        /// Changes: Initial Creation
        /// </summary>
        public int UpdateShipToLog(ShipTo selectedShipToLog, ShipTo newShipToLog)
        {
            int result = 0;

            foreach (var shipToLog in _shipToLogs)
            {
                if (shipToLog.StreetAddress == selectedShipToLog.StreetAddress &&
                    shipToLog.City == selectedShipToLog.City &&
                    shipToLog.State == selectedShipToLog.State &&
                    shipToLog.Zip == selectedShipToLog.Zip &&
                    shipToLog.Notes == selectedShipToLog.Notes)
                {
                    shipToLog.StreetAddress = newShipToLog.StreetAddress;
                    shipToLog.City = newShipToLog.City;
                    shipToLog.State = newShipToLog.State;
                    shipToLog.Zip = newShipToLog.Zip;
                    shipToLog.Notes = newShipToLog.Notes;
                    result++;
                    break;
                }
            }

            if (result == 0)
            {
                throw new ApplicationException("Ship to log not found");
            }

            return result;
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 04/16/2026
        /// Summary: This method retrieves a specific ship to log from the fake data collection 
        ///          using its integer ID.
        /// Last updated by: Camren Munn
        /// Last updated: 04/16/2026
        /// Changes: Initial Creation
        /// </summary>
        public ShipTo SelectShipToByID(int shipToID)
        {
            ShipTo shipTo = null;

            foreach (var log in _shipToLogs)
            {
                if (log.ShipToID == shipToID)
                {
                    shipTo = log;
                    break;
                }
            }

            if (shipTo == null)
            {
                throw new ApplicationException("Shipping address not found");
            }

            return shipTo;
        }
    }
}