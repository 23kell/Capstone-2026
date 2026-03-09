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
    /// Created: 03/02/2026
    /// Summary: This interface defines business logic operations for shippers.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/02/2026
    /// Changes: IShipperManager Initial creation.
    /// </summary>
    public interface IShipperManager
    {
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method retrieves all shippers.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: GetAllShippers Initial creation.
        /// </summary>
        List<Shipper> GetAllShippers();
    }
}