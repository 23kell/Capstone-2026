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
    /// Summary: Interface for ItemLocation used with StorageLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added ReactivateItemLocation and SelectItemLocationVMByID
    /// </summary>
    public interface IItemLocationDataAccess
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01   
        /// Summary: Selects a single ItemLocation from the
        ///          database where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationVM SelectItemLocationVMByID(int itemLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access View All interface for a ItemLocations
        ///     Dictionary's Key is the ItemLocationID
        ///     Dictionary's Value is the ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, ItemLocation> SelectItemLocations();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access View All interface used to 
        /// constuct a List of ItemLocationVMs
        ///     Dictionary's Key is the ItemLocationID
        ///     Dictionary's Value is the partial Item
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, Item> SelectItemLocationComponents();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access Insert interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertItemLocation(ItemLocation itemLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access Update interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateItemLocation(ItemLocation itemLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Data Access Deactivate interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateItemLocation(int itemLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01  
        /// Summary: Data Access reactivate interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateItemLocation(int itemLocationID);
    }
}
