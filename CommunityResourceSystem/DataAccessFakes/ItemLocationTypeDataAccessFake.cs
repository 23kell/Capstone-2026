using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Holds Fake Data about ItemLocationType
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ItemLocationTypeDataAccessFake : IItemLocationTypeDataAccess
    {
        private List<ItemLocationType> _itemLocationTypes;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Initialize private variables and fills them with sample data
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationTypeDataAccessFake() 
        { 
            _itemLocationTypes = new List<ItemLocationType>();
            _itemLocationTypes.Add(new ItemLocationType()
            {
                ItemLocationTypeID = "Test Type 1",
                Description = "Description",
            });
            _itemLocationTypes.Add(new ItemLocationType()
            {
                ItemLocationTypeID = "Test Type 2",
                Description = "Description 2",
            });
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Retrives the whole list of _itemLocationTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ItemLocationType> SelectItemLocationTypes()
        {
            List<ItemLocationType> results = new List<ItemLocationType>();

            results = _itemLocationTypes;

            return results;
        }
    }
}
