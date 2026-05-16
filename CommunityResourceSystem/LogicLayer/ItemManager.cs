using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicLayer
{

    ///    <Summary>
    ///    Creator: Former Team Member
    ///    Created: 01/29/2026
    ///    Summary: Item Manager class to manage item methods
    ///    Last Updated By: Former Team Member 
    ///    Last Updated: 01/29/2026 
    ///    What Was Changed: Inital Creation and GetAllItems method created
    ///    <Summary>

    public class ItemManager : IItemManager
    {
        private IItemAccessor _itemAccessor;
        public ItemManager()
        {
            _itemAccessor = new ItemAccessor();
        }
        public ItemManager(IItemAccessor itemAccessor)
        {
            _itemAccessor = itemAccessor;
        }


        ///    <Summary>
        ///    Creator: Former Team Member
        ///    Created: 01/29/2026
        ///    Summary: Method to get items from database
        ///    Last Updated By: Former Team Member 
        ///    Last Updated: 02/10/2026 
        ///    What Was Changed: Add try catch block for error handling
        ///    <Summary>

        public List<Item> GetAllItems()
        {
            List<Item> items = null;
            try
            {
                items = _itemAccessor.GetAllItems();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("List Not Found." + ex);
            }

            return items;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/25/2026
        /// Summary: Returns a list of ItemTypeIDs
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>A list of all ItemTypeIDs</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        public List<string> GetItemTypeIDs()
        {
            List<string> ids = new List<string>();

            try
            {
                ids = _itemAccessor.SelectItemTypeNames();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Item Type retrieval failed.", ex);
            }

            return ids;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/19/2026
        /// Summary: Returns an IEnumerable collection of items matching the search criteria
        ///          Returns all items if search is empty
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/19/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="name">The search term</param>
        /// <param name="items">The IEnumerable collection to search</param>
        /// <returns>The IEnumerable collection of items matching the search</returns>

        public List<Item> SearchAcceptedDonationsByName(string name, IEnumerable<Item> items)
        {
            List<Item> results = new List<Item>();
            if (name.Equals(""))
            {
                results = items.ToList();
            }
            else
            {
                Regex searchRegex = new Regex(name.ToLower());
                results = items.Where(i => searchRegex.IsMatch(i.ItemID.ToLower())).ToList();
            }
            return results;

        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/19/2026
        /// Summary: Returns an IEnumerable collection of items sorted by name
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/19/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="items">The IEnumerable collection to sort</param>
        /// <param name="ascending">Whether to sort in ascending order or not, defaulting to true</param>
        /// <returns>The IEnumerable collection of sorted items</returns>
        public List<Item> SortAcceptedDonationsByName(IEnumerable<Item> items, bool ascending = true)
        {
            List<Item> results = new List<Item>();

            if (ascending)
            {
                var ascendingSort = items.OrderBy(i => i.ItemID).ToList();
                results = ascendingSort;
            }
            else
            {
                var descendingSort = items.OrderByDescending(i => i.ItemID).ToList();
                results = descendingSort;
            }

            return results;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/19/2026
        /// Summary: Returns an IEnumerable collection of items matching the specified itemType
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/19/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="itemType">The itemType to filter for</param>
        /// <param name="items">The IEnumerable collection to filter</param>
        /// <returns>The IEnumerable collection of items with the specified itemType</returns>
        public List<Item> FilterAcceptedDonationsByItemType(string itemType, IEnumerable<Item> items)
        {
            var results = items.Where(i => i.ItemTypeID.Equals(itemType)).ToList();
            return results;
        }

        /// <summary>
        /// Creator: Former Team Member, Caspian Wilson
        /// Created: 2/27/2026
        /// Summary: Alternate for getallitems, gets them in a different order to correspond with a stored procedure.
        /// Last Updated By: Former Team Member
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public List<string> GetAllItemIDs()
        {
            List<string> items = null;
            try
            {
                items = _itemAccessor.GetAllItemIDs();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("List Not Found." + ex);
            }

            return items;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/08/2026
        /// Summary: Adds a new item type to the list
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public bool AddNewItemType(ItemType itemType)
        {
            bool added = false;
            int rowsAffected = 0;

            try
            {
                rowsAffected = _itemAccessor.InsertNewItemType(itemType);
                if (rowsAffected == 1)
                {
                    added = true;
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Item Type Not Added." + ex);
            }
            return added;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/08/2026
        /// Summary: Adds a new item to the list
        /// Last Updated By: Former Team Member
        /// Last Updated: 04/14/2026
        /// What Was Changed: Added error checking for item values
        /// </summary>
        public bool AddNewItem(Item item)
        {
            bool added = false;
            int rowsAffected = 0;
            List<Item> itemIDs = null;
            try
            {

                itemIDs = _itemAccessor.GetAllItems();
                foreach (Item id in itemIDs)
                {
                    if (id.ItemID.Equals(item.ItemID))
                    {
                        throw new ApplicationException("Item ID already exists. Please use a different ID");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to validate item ID." + ex);
            }

            if (item.ItemID == null || item.ItemID.ToString().Trim() == "")
            {
                throw new ApplicationException("Item ID cannot be empty.");
            }

            if (item.ItemTypeID == null)
            {
                throw new ApplicationException("Item Type ID cannot be empty string.");
            }

            if (item.ItemTypeID.ToString().Trim() == "")
            {
                throw new ApplicationException("Item Type ID cannot be empty string.");
            }

            if (item.QtyOnHand == int.MinValue)
            {
                throw new ApplicationException("Quantity on hand cannot be empty.");
            }

            try
            {
                rowsAffected = _itemAccessor.InsertNewItem(item);
                if (rowsAffected == 1)
                {
                    added = true;
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Item Not Added." + ex);
            }
            return added;

        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Gets an item by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public Item GetItemByID(string id)
        {
            Item item = null;
            

            try
            {
                item = _itemAccessor.SelectItemByID(id);
              }
            catch (Exception ex)
            {

                throw new ApplicationException("Item Not Found." + ex);
            }
            return item;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Deactivate or Reactivate an item by ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public bool DeactivateReactivateItemByID(string id, bool newActiveStatus)
        {
            bool updated = false;
            int rowsAffected = 0;

            try
            {
                rowsAffected = _itemAccessor.DeactivateReactivateItemByID(id, newActiveStatus);
                if (rowsAffected == 1)
                {
                    updated = true;
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Item Not Updated." + ex);
            }
            return updated;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Update an item by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public bool UpdateItemByID(string id, Item oldItem, Item newItem)
        {
            bool updated = false;
            int rowsAffected = 0;

            try
            {
                rowsAffected = _itemAccessor.UpdateItemByID(id, oldItem, newItem);
                if (rowsAffected == 1)
                {
                    updated = true;
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Item Not Updated." + ex);
            }
            return updated;
        }
    }
}
