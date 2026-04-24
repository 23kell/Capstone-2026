using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Interface for PerishableLocation used with StorageLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added ReactivatePerishableLocation and SelectPerishableLocationVMbyID
    /// </summary>
    public interface IPerishableLocationDataAccess
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01   
        /// Summary: Selects a single PerishableLocation from the
        ///          database where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationVM SelectPerishableLocationVMbyID(int perishableLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access View All interface for a PerishableLocations
        ///     Dictionary's Key is the PerishableLocationID
        ///     Dictionary's Value is the PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int,PerishableLocation> SelectPerishableLocations();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access View All interface used to
        /// constuct a List of PerishableLocationVMs
        ///     Dictionary's Key is the PerishableLocationID
        ///     Dictionary's Value is the partial PerishableBatch
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int,PerishableBatch> SelectPerishableLocationComponents();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access View All interface used to 
        /// constuct a List of PerishableLocationVMs
        ///     Dictionary's Key is the PerishableLocationID
        ///     Dictionary's Value is a List of temperatures represented as doubles
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, List<double>> SelectPerishableLocationsTempLogs();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access Insert interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertPerishableLocation(PerishableLocation perishableLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access Update interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdatePerishableLocation(PerishableLocation perishableLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access Deactivate interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivatePerishableLocation(int perishableLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Data Access Reactivate interface for a PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivatePerishableLocation(int perishableLocationID);

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Inserts a new temperature log entry for the
        ///          PerishableLocation with a matching ID
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        int InsertTemperatureLog(int perishableLocationID, string userID, double temperature);
    }

}
