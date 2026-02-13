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
    /// Summary: Manage's the ItemLocations for StorageLocations
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ItemLocationManager : IItemLocationManager
    {
        IItemLocationDataAccess _itemLocationDataAccess;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Default Constructor to initialize the data access layer
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationManager()
        {
            _itemLocationDataAccess = new ItemLocationDataAccess();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Used to pass in DataAccessFakes or any IItemLocationDataAccess
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationManager(IItemLocationDataAccess itemLocationDataAccess)
        {
            _itemLocationDataAccess = itemLocationDataAccess;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Adds an ItemLocation to the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddItemLocation(ItemLocation itemLocation)
        {
            int newID = 0;

            if (itemLocation == null)
            {
                throw new ArgumentNullException("ItemLocation was null.");
            }

            try
            {
                newID = _itemLocationDataAccess.InsertItemLocation(itemLocation);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to create an Item Location.", ex);
            }

            return newID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-02
        /// Summary: Updated the ItemLocation in the database with 
        /// the same ID as the inputed ItemLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-02
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditItemLocation(ItemLocation itemLocation)
        {
            bool wasEdited = false;

            if (itemLocation == null)
            {
                throw new ArgumentNullException("ItemLocation was null.");
            }

            try
            {
                wasEdited = (1 == _itemLocationDataAccess.UpdateItemLocation(itemLocation));
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to edit the Item Location.", ex);
            }

            return wasEdited;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-03
        /// Summary: Deactivates the ItemLocation with a matching ID
        /// returns true if successful false otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateItemLocation(int itemLocationID)
        {
            bool wasDeactivated = false;

            try
            {
                wasDeactivated = (1 == _itemLocationDataAccess.DeactivateItemLocation(itemLocationID));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate an Item Location.", ex);
            }

            return wasDeactivated;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Gets a list of all the ItemLocations in the databse
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ItemLocation> GetItemLocations()
        {
            List<ItemLocation> results = new List<ItemLocation>();

            try
            {
                results = _itemLocationDataAccess.SelectItemLocations().Values.ToList();

            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of ItemLocations.", ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Gets a list of all ItemLocations in the database
        /// Then tries to create ItemLocationVMs out of them to display
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ItemLocationVM> GetItemLocationVMs()
        {
            List<ItemLocationVM> results = new List<ItemLocationVM>();
            ItemLocationVM newVM = new ItemLocationVM();

            try
            {
                // Gather all compnents used to make a list of ItemLocationVMs
                Dictionary<int, Item> items = _itemLocationDataAccess.SelectItemLocationComponents();
                Dictionary<int, ItemLocation> locations = _itemLocationDataAccess.SelectItemLocations();

                foreach (var entry in locations)
                {
                    // Fills all properties a ItemLocation has
                    newVM = new ItemLocationVM()
                    {
                        ItemLocationID = entry.Value.ItemLocationID,
                        ItemLocationTypeID = entry.Value.ItemLocationTypeID,
                        IsFull = entry.Value.IsFull,
                        MaxWeight = entry.Value.MaxWeight,
                        StorageSize = entry.Value.StorageSize,
                        Active = entry.Value.Active,
                    };

                    // Checks if there is an Item with a matching ItemLocationID
                    // Then sets all VM properties related to the Item
                    if (items.ContainsKey(entry.Key))
                    {
                        newVM.CurrentWeight = (decimal)items[entry.Key].Weight * items[entry.Key].QtyOnHand;
                        newVM.ItemID = items[entry.Key].ItemID;
                    }

                    results.Add(newVM);
                }

                results = results.OrderByDescending(location => location.Active).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to get a list of ItemLocationVMs.", ex);
            }

            return results;
        }
    }
}
