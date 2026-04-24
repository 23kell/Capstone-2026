using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/04/2026
    /// Summary: This class creates fake shipper data used for testing
    ///          functionality without connecting to the database.
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 04/23/2026
    /// Changes: Commented out unused methods
    /// </summary>
    public class ShipperAccessorFake : IShipperAccessor
    {
        private List<Shipper> _shippers = new List<Shipper>();

        public ShipperAccessorFake()
        {
            // Shipper 1 - active
            _shippers.Add(new Shipper()
            {
                ShipperID = 1,
                ShipperName = "FedEx",
                Description = "Fast shipping",
                IsActive = true
            });

            // Shipper 2 - active
            _shippers.Add(new Shipper()
            {
                ShipperID = 2,
                ShipperName = "UPS",
                Description = "Worldwide delivery",
                IsActive = true
            });

            // Shipper 3 - inactive
            _shippers.Add(new Shipper()
            {
                ShipperID = 3,
                ShipperName = "DHL",
                Description = "International express",
                IsActive = false
            });

            // Shipper 4 - active
            _shippers.Add(new Shipper()
            {
                ShipperID = 4,
                ShipperName = "USPS",
                Description = "Mail service",
                IsActive = true
            });

            // Shipper 5 - active, no description
            _shippers.Add(new Shipper()
            {
                ShipperID = 5,
                ShipperName = "Local Courier",
                Description = null,
                IsActive = true
            });
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Retrieves all shippers from the fake data.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: SelectAllShippers Initial Creation.
        /// </summary>
        public List<Shipper> SelectAllShippers()
        {
            return _shippers;
        }

        ///// <summary>
        ///// Creator: Mohmed Ahmed
        ///// Created: 03/04/2026
        ///// Summary: Retrieves only active or inactive shippers based on parameter.
        ///// Last Updated By: Mohmed Ahmed
        ///// Last Updated: 03/04/2026
        ///// Changes: SelectActiveShippers Initial Creation.
        ///// </summary>
        //public List<Shipper> SelectActiveShippers(bool isActive = true)
        //{
        //    return _shippers.Where(s => s.IsActive == isActive).ToList();
        //}

        /*
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Inserts a new shipper into the fake data.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: InsertShipper Initial Creation.
        /// </summary>
        public int InsertShipper(Shipper shipper)
        {
            int newShipperId = 1;

            if (_shippers.Count > 0)
            {
                newShipperId = _shippers.Max(s => s.ShipperID) + 1;
            }

            shipper.ShipperID = newShipperId;

            _shippers.Add(new Shipper()
            {
                ShipperID = shipper.ShipperID,
                ShipperName = shipper.ShipperName,
                Description = shipper.Description,
                IsActive = shipper.IsActive
            });

            return newShipperId;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Updates an existing shipper when the old state matches.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: UpdateShipper Initial Creation.
        /// </summary>
        public int UpdateShipper(Shipper newShipper, Shipper oldShipper)
        {
            int result = 0;

            if (oldShipper == null)
                throw new ArgumentNullException(nameof(oldShipper));
            if (newShipper == null)
                throw new ArgumentNullException(nameof(newShipper));

            // Ensure IDs match
            if (oldShipper.ShipperID == newShipper.ShipperID)
            {
                var existingShipper = _shippers.FirstOrDefault(s =>
                    s.ShipperID == oldShipper.ShipperID &&
                    s.ShipperName == oldShipper.ShipperName &&
                    s.Description == oldShipper.Description &&
                    s.IsActive == oldShipper.IsActive
                );

                if (existingShipper != null)
                {
                    existingShipper.ShipperName = newShipper.ShipperName;
                    existingShipper.Description = newShipper.Description;
                    existingShipper.IsActive = newShipper.IsActive;
                    result = 1;
                }
            }

            return result;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Deactivates a shipper (sets IsActive = false).
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: DeactivateShipper Initial Creation.
        /// </summary>
        public int DeactivateShipper(int shipperId)
        {
            int rows = 0;
            var shipper = _shippers.FirstOrDefault(s => s.ShipperID == shipperId && s.IsActive);

            if (shipper != null)
            {
                shipper.IsActive = false;
                rows = 1;
            }

            return rows;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Activates a shipper (sets IsActive = true).
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: ActivateShipper Initial Creation.
        /// </summary>
        public int ActivateShipper(int shipperId)
        {
            int rows = 0;
            var shipper = _shippers.FirstOrDefault(s => s.ShipperID == shipperId && !s.IsActive);

            if (shipper != null)
            {
                shipper.IsActive = true;
                rows = 1;
            }

            return rows;
        }
        */
    }
}