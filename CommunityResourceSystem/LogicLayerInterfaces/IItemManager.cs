using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;


namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Former Team Member 
    /// Created: 1/29/2026
    /// Summary: Interface for Item Manager
    /// Last Updated By: Former Team Member
    /// Last Updated: 1/29/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public interface IItemManager
    {
        public List<Item> GetAllItems();

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/19/2026
        /// Summary: Returns an IEnumerable collection of items matching the search criteria
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/19/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="name">The search term</param>
        /// <param name="items">The IEnumerable collection to search</param>
        /// <returns>The IEnumerable collection of items matching the search</returns>
        List<Item> SearchAcceptedDonationsByName(string name, IEnumerable<Item> items);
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
        List<Item> FilterAcceptedDonationsByItemType(string itemType, IEnumerable<Item> items);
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
        List<Item> SortAcceptedDonationsByName(IEnumerable<Item> items, bool ascending = true);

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
        List<string> GetItemTypeIDs();

        /// <summary>
        /// Creator: Former Team Member, Caspian Wilson
        /// Created: 2/27/2026
        /// Summary: Alternate for getallitems
        /// Last Updated By: Former Team Member
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation
        /// </summary>

        public List<string> GetAllItemIDs();

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/08/2026
        /// Summary: Adds a new item type to the list
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>bool value indicating whether or not itemType was added</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        public bool AddNewItemType(ItemType itemType);

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/08/2026
        /// Summary: Adds a new item to the list
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>bool value indicating whether or not item was added</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        public bool AddNewItem(Item item);

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Pick an item to view or update
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>the item to be viewed or updated</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        public Item GetItemByID(string id);

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Deactivate or Reactivate the item by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>bool value indicating whether or not item was deactivated or reactivated</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        bool DeactivateReactivateItemByID(string id, bool newActiveStatus);

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Update the item by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>bool value indicating whether or not item was updated by ID</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        bool UpdateItemByID(string id, Item oldItem, Item newItem);
    }
}
