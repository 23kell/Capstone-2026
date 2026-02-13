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
    /// Summary: Manage's the ItemLocationTypes
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ItemLocationTypeManager : IItemLocationTypeManager
    {
        IItemLocationTypeDataAccess _itemLoactionTypeDataAccess;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Default Constructor to initialize the data access layer
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationTypeManager() 
        { 
            _itemLoactionTypeDataAccess = new ItemLocationTypeDataAccess();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Used to pass in DataAccessFakes or any IItemLocationTypeDataAccess
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationTypeManager(IItemLocationTypeDataAccess itemLocationTypeDataAccess) 
        {
            _itemLoactionTypeDataAccess = itemLocationTypeDataAccess;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Gets a list of all ItemLocationTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ItemLocationType> GetItemLocationTypes()
        {
            List<ItemLocationType> results = new List<ItemLocationType>();

            try
            {
                results = _itemLoactionTypeDataAccess.SelectItemLocationTypes();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to retrieve a list of ItemLocationTypes.", ex);
            }

            return results;
        }
    }
}
