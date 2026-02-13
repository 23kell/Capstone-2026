using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Interface to manage PerishableLocationType
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IPerishableLocationTypeManager
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Logic View All interface for PerishableLocationTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PerishableLocationType> GetPerishableLocationTypes();
    }
}
