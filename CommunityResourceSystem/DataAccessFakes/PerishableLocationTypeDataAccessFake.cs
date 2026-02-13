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
    /// Summary: Holds Fake Data about PerishableLocationType
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public class PerishableLocationTypeDataAccessFake : IPerishableLocationTypeDataAccess
    {
        List<PerishableLocationType> _perishableLocationTypes;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Initialize private variables and fills them with sample data
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationTypeDataAccessFake() 
        {
            _perishableLocationTypes = new List<PerishableLocationType>();
            _perishableLocationTypes.Add(new PerishableLocationType() 
            {
                PerishableLocationTypeID = "Perishable Type 1",
                Description = "Description"
            });
            _perishableLocationTypes.Add(new PerishableLocationType() 
            {
                PerishableLocationTypeID = "Perishable Type 2",
                Description = "Description 2"
            });
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Retrives the whole list of _perishableLocationTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PerishableLocationType> SelectPerishableLocationTypes()
        {
            List<PerishableLocationType> results = new List<PerishableLocationType>();

            results = _perishableLocationTypes;

            return results;
        }
    }
}
