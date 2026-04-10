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
    /// Summary: Interface to manage ItemLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added ReactivateItemLocation and GetItemLocationVMByID
    /// </summary>
    public interface IItemLocationManager
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01   
        /// Summary: Selects a single ItemLocation where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationVM GetItemLocationVMByID(int itemLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager View All interface for ItemLocations
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ItemLocation> GetItemLocations();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager View All interface for ItemLocationVMs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ItemLocationVM> GetItemLocationVMs();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager Add interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddItemLocation(ItemLocation itemLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager Edit interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditItemLocation(ItemLocation itemLocation);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26   
        /// Summary: Manager Deactivate interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateItemLocation(int itemLocationID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01   
        /// Summary: Manager reactivate interface for an ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateItemLocation(int itemLocationID);
    }
}
