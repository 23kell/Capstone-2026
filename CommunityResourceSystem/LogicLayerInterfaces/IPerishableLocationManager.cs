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
    /// Summary: Interface to manage PerishableLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added ReactivatePerishableLocation and GetPerishableLocationVMbyID
    /// </summary>
    public interface IPerishableLocationManager
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01   
        /// Summary: Selects a single PerishableLocation where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Added ReactivatePerishableLocation and GetPerishableLocationVMbyID
        /// </summary>
        public PerishableLocationVM GetPerishableLocationVMbyID(int perishableLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager View All interface for PerishableLocations
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PerishableLocation> GetPerishableLocations();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager View All interface for PerishableLocationVMs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PerishableLocationVM> GetPerishableLocationVMs();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager Add interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddPerishableLocation(PerishableLocation perishableLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager Edit interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditPerishableLocation(PerishableLocation perishableLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager Deactivate interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivatePerishableLocation(int perishableLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01  
        /// Summary: Manager Reactivate interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivatePerishableLocation(int perishableLocationID);

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Logs a new temperature reading for the
        ///          PerishableLocation with a matching ID.
        ///          Returns true if successful, false otherwise.
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        bool AddTemperatureLog(int perishableLocationID, string userID, double temperature);
    }
}
