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
    /// Created: 03/02/2026
    /// Summary: This class provides business logic for shipper operations.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/02/2026
    /// Changes: ShipperManager Initial creation.
    /// </summary>
    public class ShipperManager : IShipperManager
    {
        private IShipperAccessor _shipperAccessor;

        public ShipperManager()
        {
            _shipperAccessor = new ShipperAccessor();
        }

        public ShipperManager(IShipperAccessor shipperAccessor)
        {
            _shipperAccessor = shipperAccessor;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method retrieves all shippers.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: GetAllShippers Initial creation.
        /// </summary>
        public List<Shipper> GetAllShippers()
        {
            try
            {
                return _shipperAccessor.SelectAllShippers();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve shippers.", ex);
            }
        }
    }
}
