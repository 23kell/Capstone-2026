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
    /// Summary: Holds Fake Data about ItemLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added implementation for ReactivateItemLocation and GetItemLocationVMByID
    /// </summary>
    public class ItemLocationDataAccessFake : IItemLocationDataAccess
    {
        private List<ItemLocation> _itemLocations;
        private List<Item> _items;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Initialize private variables and fills them with sample data
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-03
        /// What Was Changed: Added Active field to the fakes PerishableLocations
        /// </summary>
        public ItemLocationDataAccessFake()
        {
            _itemLocations = new List<ItemLocation>();
            _itemLocations.Add(new ItemLocation()
            {
                ItemLocationID = 1,
                ItemLocationTypeID = "Test Type 1",
                IsFull = false,
                MaxWeight = 100.0m,
                StorageSize = 100.0m,
                Active = true
            });
            _itemLocations.Add(new ItemLocation()
            {
                ItemLocationID = 2,
                ItemLocationTypeID = "Test Type 2",
                IsFull = false,
                MaxWeight = 100.0m,
                StorageSize = 100.0m,
                Active = true
            });
            _itemLocations.Add(new ItemLocation()
            {
                ItemLocationID = 3,
                ItemLocationTypeID = "Test Type 1",
                IsFull = true,
                MaxWeight = 100.0m,
                StorageSize = 100.0m,
                Active = false
            });
            _items = new List<Item>();
            _items.Add(new Item()
            {
                ItemID = "ItemID 1",
                ItemLocationID = 1,
                Weight = 2,
                QtyOnHand = 3,
            });
            _items.Add(new Item()
            {
                ItemID = "ItemID 2",
                ItemLocationID = 2,
                Weight = 2,
                QtyOnHand = 3,
            });
            _items.Add(new Item()
            {
                ItemID = "ItemID 3",
                ItemLocationID = 3,
                Weight = 2,
                QtyOnHand = 3,
            });
            _items.Add(new Item()
            {
                ItemID = "ItemID 4",
                Weight = 2,
                QtyOnHand = 3,
            });
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Inserts an ItemLocation into the _itemLocation list
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertItemLocation(ItemLocation itemLocation)
        {
            int count = 0;
            string[] validTypeIDs = { "Test Type 1", "Test Type 2" };

            if (!validTypeIDs.Contains(itemLocation.ItemLocationTypeID))
            {
                throw new Exception("Invalid ItemLocationTypeID");
            }

            if (itemLocation.MaxWeight < -9999999.99m || itemLocation.MaxWeight > 9999999.99m)
            {
                throw new Exception("Invalid MaxWeight");
            }

            if (itemLocation.StorageSize < -9999999.99m || itemLocation.StorageSize > 9999999.99m)
            {
                throw new Exception("Invalid StorageSize");
            }

            _itemLocations.Add(itemLocation);
            count = _itemLocations.Count;

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-02
        /// Summary: Updates the ItemLocation
        /// _itemLocation with the same ItemLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-03
        /// What Was Changed: Sets the active field
        /// </summary>
        public int UpdateItemLocation(ItemLocation itemLocation)
        {
            int count = 0;

            string[] validTypeIDs = { "Test Type 1", "Test Type 2" };

            if (!validTypeIDs.Contains(itemLocation.ItemLocationTypeID))
            {
                throw new Exception("Invalid ItemLocationTypeID");
            }

            if (itemLocation.MaxWeight < -9999999.99m || itemLocation.MaxWeight > 9999999.99m)
            {
                throw new Exception("Invalid MaxWeight");
            }

            if (itemLocation.StorageSize < -9999999.99m || itemLocation.StorageSize > 9999999.99m)
            {
                throw new Exception("Invalid StorageSize");
            }

            foreach (var location in _itemLocations)
            {
                if (location.ItemLocationID == itemLocation.ItemLocationID)
                {
                    location.ItemLocationTypeID = itemLocation.ItemLocationTypeID;
                    location.IsFull = itemLocation.IsFull;
                    location.StorageSize = itemLocation.StorageSize;
                    location.MaxWeight = itemLocation.MaxWeight;
                    location.Active = itemLocation.Active;
                    count = 1;
                    break;
                }
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-03
        /// Summary: Sets the Active field to false
        /// for the ItemLocation with a matching ItemLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateItemLocation(int itemLocationID)
        {
            int count = 0;

            foreach (var location in _itemLocations)
            {
                if (location.ItemLocationID == itemLocationID)
                {
                    count = 1;
                    location.Active = false;
                    break;
                }
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns all ItemLocations from _itemLocations
        /// with the key being the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, ItemLocation> SelectItemLocations()
        {
            Dictionary<int, ItemLocation> results = new Dictionary<int, ItemLocation>();

            // Converts the list to a dictionary where the ItemLocationID is the key,
            // and the location itself is the value
            results = _itemLocations.ToDictionary(location => location.ItemLocationID, location => location);

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns the Items from _items
        /// with the ItemLocationID as the key
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, Item> SelectItemLocationComponents()
        {
            Dictionary<int, Item> results = new Dictionary<int, Item>();

            foreach (var item in _items)
            {
                if (item.ItemLocationID != null)
                { 
                    results.Add((int)item.ItemLocationID, item);
                }
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Returns the ItemLocationVM where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationVM SelectItemLocationVMByID(int itemLocationID)
        {
            ItemLocation itemLocation = _itemLocations.Where(l => l.ItemLocationID == itemLocationID)
                                                      .FirstOrDefault();
            Item item = _items.Where(i => i.ItemLocationID == itemLocationID)
                              .FirstOrDefault();

            ItemLocationVM result = new ItemLocationVM() 
            {
                ItemLocationID = itemLocationID,
                ItemLocationTypeID = itemLocation.ItemLocationTypeID,
                IsFull = itemLocation.IsFull,
                MaxWeight = itemLocation.MaxWeight,
                StorageSize = itemLocation.StorageSize,
                Active = itemLocation.Active,
                ItemID = item.ItemID,
                CurrentWeight = (decimal) (item.Weight * item.QtyOnHand),
            };   

            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Reactivate the ItemLocation where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateItemLocation(int itemLocationID)
        {
            int count = 0;

            foreach (var location in _itemLocations)
            {
                if (location.ItemLocationID == itemLocationID)
                {
                    count = 1;
                    location.Active = true;
                    break;
                }
            }

            return count;
        }
    }
}
