using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Former Team Member 
    /// Created: 1/29/2026
    /// Summary: Interface for Item Accessor
    /// Last Updated By: Former Team Member
    /// Last Updated: 1/29/2026
    /// What was Changed: Initial Creation and creation of GetAllItems
    /// Last Updated: 2/27/2026
    /// What was Changed: Created SelectItemTypeNames
    /// </summary>
    public interface IItemAccessor
    {
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 1/29/2026
        /// Summary: Method for Get All Items
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation and creation of GetAllItems
        /// </summary>
        public List<Item> GetAllItems();

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/25/2026
        /// Summary: Returns all unique ItemTypeIDs in the database
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>A list of all ItemTypeIDs</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        List<string> SelectItemTypeNames();

        /// <summary>
        /// Creator: Former Team Member, Caspian Wilson 
        /// Created: 2/27/2026
        /// Summary: An alternate to the getallitems method that converts a decimal to a string instead.
        /// Last Updated By: Former Team Member
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation and creation of GetAllItems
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
        /// <returns>int value indicating whether or not itemType was added</returns>
        public int InsertNewItemType(ItemType itemType);

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/08/2026
        /// Summary: Adds a new item to the list
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>int value indicating whether or not item was added</returns>
        public int InsertNewItem(Item item);


        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Selects an item by the ID.
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>An item by the ID</returns>
        public Item SelectItemByID(string id);

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Deactivates or Reactivates an item by the ID.
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns></returns>
        public int DeactivateReactivateItemByID(string id, bool newActiveStatus);

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 03/22/2026
        /// Summary: Updates an item by the ID.
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 03/22/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns></returns>
        public int UpdateItemByID(string id, Item oldItem, Item newItem);
    }
}
