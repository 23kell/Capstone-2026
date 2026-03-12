using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/26/2026
    /// Summary: This interface contains methods for accessing shipment-related data.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/26/2026
    /// Changes: IShipmentAccessor Initial Creation.
    /// </summary>
    public interface IShipmentAccessor
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method defines the creation of a new shipment object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: InsertShipment Initial Creation.
        /// </summary>
        int InsertShipment(Shipment shipment);

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method defines the updating of an existing shipment object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: UpdateShipment Initial Creation.
        /// </summary>
        int UpdateShipment(Shipment newShipment, Shipment oldShipment);

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method defines retrieving all shipment objects.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: SelectAllShipments Initial Creation.
        /// </summary>
        List<ShipmentVM> SelectAllShipments();
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method defines retrieving only active shipment objects.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: SelectActiveShipments Initial Creation.
        /// </summary>
        List<ShipmentVM> SelectActiveShipments(bool isActive = true);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method defines deactivating an active shipment object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: DeactivateShipment Initial Creation.
        /// </summary>
        int DeactivateShipment(int shipmentId);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method defines reactivating a deactivated shipment object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/26/2026
        /// Changes: ActivateShipment Initial Creation.
        /// </summary>
        int ActivateShipment(int shipmentId);
    }
}




