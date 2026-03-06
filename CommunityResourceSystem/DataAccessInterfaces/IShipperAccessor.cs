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
    /// Created: 03/04/2026
    /// Summary: This interface contains methods for accessing shipper-related data.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 03/04/2026
    /// Changes: IShipperAccessor Initial Creation.
    /// </summary>
    public interface IShipperAccessor
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method defines retrieving all shipper objects.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: SelectAllShippers Initial Creation.
        /// </summary>
        List<Shipper> SelectAllShippers();

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method defines retrieving only active shipper objects.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: SelectActiveShippers Initial Creation.
        /// </summary>
        List<Shipper> SelectActiveShippers(bool isActive = true);

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method defines the creation of a new shipper object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: InsertShipper Initial Creation.
        /// </summary>
        int InsertShipper(Shipper shipper);

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method defines the updating of an existing shipper object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: UpdateShipper Initial Creation.
        /// </summary>
        int UpdateShipper(Shipper newShipper, Shipper oldShipper);

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method defines deactivating an active shipper object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: DeactivateShipper Initial Creation.
        /// </summary>
        int DeactivateShipper(int shipperId);

        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method defines reactivating a deactivated shipper object.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: ActivateShipper Initial Creation.
        /// </summary>
        int ActivateShipper(int shipperId);
    }
}