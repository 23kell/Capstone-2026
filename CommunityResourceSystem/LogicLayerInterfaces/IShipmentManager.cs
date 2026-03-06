using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/27/2026
    /// Summary: This interface contains methods that define business logic operations
    ///          related to shipments.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/27/2026
    /// Changes: IShipmentManager Initial Creation.
    /// </summary>
    public interface IShipmentManager
    {
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method defines the creation of a new shipment.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: AddShipment Initial Creation.
        /// </summary>
        int AddShipment(Shipment shipment);
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method defines the updating of an existing shipment.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: EditShipment Initial Creation.
        /// </summary>
        bool EditShipment(Shipment newShipment, Shipment oldShipment);
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method defines the retrieval of all shipment objects (both active and inactive).
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: GetAllShipments Initial Creation.
        /// </summary>
        List<ShipmentVM> GetAllShipments();
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method defines the retrieval of only active shipment objects.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: GetActiveShipments Initial Creation.
        /// </summary>
        List<ShipmentVM> GetActiveShipments(bool active = true);
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method defines the deactivation of an active shipment based on the provided ID.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: DeactivateShipment Initial Creation.
        /// </summary>
        bool DeactivateShipment(int shipmentId);
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method defines the activation of an inactive shipment based on the provided ID.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: ReactivateShipment Initial Creation.
        /// </summary>
        bool ReactivateShipment(int shipmentId);
    }
}