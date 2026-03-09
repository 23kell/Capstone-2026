using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/27/2026
    /// Summary: This class provides business logic for shipment creation,
    ///          update, activation, deactivation, and retrieval.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/27/2026
    /// Changes: ShipmentManager Initial Creation.
    /// </summary>
    public class ShipmentManager : IShipmentManager
    {
        private IShipmentAccessor _shipmentAccessor;
        public ShipmentManager()
        {
            _shipmentAccessor = new ShipmentAccessor();
        }

        public ShipmentManager(IShipmentAccessor shipmentAccessor)
        {
            _shipmentAccessor = shipmentAccessor;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method Adds a new shipment to the system after validating required fields.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: AddShipment Initial Creation.
        /// </summary>
        public int AddShipment(Shipment newShipment)
        {
            if (newShipment == null)
                throw new ArgumentNullException(nameof(newShipment));

            // Validate required fields
            if (string.IsNullOrWhiteSpace(newShipment.UserID))
                throw new ApplicationException("UserID cannot be empty.");

            if (newShipment.DonationRequestID <= 0)
                throw new ApplicationException("RequestID must be a positive integer.");

            if (newShipment.SendOutTime.HasValue && newShipment.SendOutTime < DateTime.Now)
                throw new ApplicationException("SendOutTime cannot be in the past.");

            if (newShipment.SendOutTime.HasValue && newShipment.ReceivedTime.HasValue &&
                newShipment.ReceivedTime < newShipment.SendOutTime)
                throw new ApplicationException("ReceivedTime cannot be before SendOutTime.");

            int shipmentId = 0;

            try
            {
                shipmentId = _shipmentAccessor.InsertShipment(newShipment);

                if (shipmentId == 0)
                {
                    throw new ApplicationException("Insert failed, bad shipment data.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add shipment.", ex);
            }
            return shipmentId;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method updates an existing shipment after validating the new data.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: EditShipment Initial Creation.
        /// </summary>
        public bool EditShipment(Shipment newShipment, Shipment oldShipment)
        {
            bool result = false;

            if (newShipment == null)
                throw new ArgumentNullException(nameof(newShipment));
            if (oldShipment == null)
                throw new ArgumentNullException(nameof(oldShipment));

            if (string.IsNullOrWhiteSpace(newShipment.UserID))
                throw new ApplicationException("UserID cannot be empty.");

            if (newShipment.DonationRequestID <= 0)
                throw new ApplicationException("RequestID must be a positive integer.");

            if (newShipment.ReceivedTime.HasValue && newShipment.ReceivedTime > DateTime.Now)
                throw new ApplicationException("ReceivedTime cannot be in the future.");

            if (newShipment.SendOutTime.HasValue && newShipment.ReceivedTime.HasValue &&
                newShipment.ReceivedTime < newShipment.SendOutTime)
                throw new ApplicationException("ReceivedTime cannot be before SendOutTime.");

            try
            {
                result = (1 == _shipmentAccessor.UpdateShipment(newShipment, oldShipment));
                if (result == false)
                {
                    throw new ApplicationException(
                       "Update failed. The record may have been modified by another user.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to update shipment.", ex);
            }
            return result;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary:  This method retrieves all shipments (both active and inactive).
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: GetAllShipments Initial Creation.
        /// </summary>
        public List<ShipmentVM> GetAllShipments()
        {
            try
            {
                return _shipmentAccessor.SelectAllShipments();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve shipments.", ex);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method retrieves only shipments matching the given active status.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: GetActiveShipments Initial Creation.
        /// </summary>
        public List<ShipmentVM> GetActiveShipments(bool isActive = true)
        {
            try
            {
                return _shipmentAccessor.SelectActiveShipments(isActive);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve active shipments.", ex);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method deactivates an active shipment.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: DeactivateShipment Initial Creation.
        /// </summary>
        public bool DeactivateShipment(int shipmentId)
        {
            bool result = false;

            try
            {
                int rowsAffected = _shipmentAccessor.DeactivateShipment(shipmentId);
                result = (rowsAffected == 1);

                if (result == false)
                {
                    throw new ApplicationException(
                        "Shipment deactivation failed, shipment may not exist or already deactivated.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate shipment.", ex);
            }
            return result;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method activates an inactive shipment.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: ReactivateShipment Initial Creation.
        /// </summary>
        public bool ReactivateShipment(int shipmentId)
        {
            bool result = false;

            try
            {
                int rowsAffected = _shipmentAccessor.ActivateShipment(shipmentId);
                result = (rowsAffected == 1);

                if (result == false)
                {
                    throw new ApplicationException(
                        "Shipment reactivation failed, shipment may not exist or already active.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to reactivate shipment.", ex);
            }
            return result;
        }
    }
}

