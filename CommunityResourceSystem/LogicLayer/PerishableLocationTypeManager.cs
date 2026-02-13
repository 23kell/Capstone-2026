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
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Manage's the PerishableLocationTypes
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public class PerishableLocationTypeManager : IPerishableLocationTypeManager
    {
        IPerishableLocationTypeDataAccess _perishableLocationTypeData;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Default Constructor to initialize the data access layer
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationTypeManager()
        {
            _perishableLocationTypeData = new PerishableLocationTypeDataAccess();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Used to pass in DataAccessFakes or any IPerishableLocationTypeDataAccess
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationTypeManager(IPerishableLocationTypeDataAccess perishableLocationTypeData)
        {
            _perishableLocationTypeData = perishableLocationTypeData;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Gets a list of all PerishableLocationTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PerishableLocationType> GetPerishableLocationTypes()
        {
            List<PerishableLocationType> results = new List<PerishableLocationType>();

            try
            {
                results = _perishableLocationTypeData.SelectPerishableLocationTypes();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to retrieve a list of PerishableLocationTypes.", ex);
            }

            return results;
        }
    }
}
