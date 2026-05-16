using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;


namespace DataAccessFakes
{

    /// <Summary>
    /// Creator: Former Team Member
    /// Created: 01/29/2026
    /// Summary: Item class of fakes to represent items in inventory (not perishables) for testing
    /// Last Updated By: Former Team Member 
    /// Last Updated: 02/12/2026 
    /// What Was Changed: Removed batch stuff to separate batch and item accessors
    /// 
    /// Updated By: Nicole Shireman
    /// Updated On: 2026-03-07
    /// What Was Changed: Added 'm' to end of Weight and AvgValue in the constructor because they
    /// are both type decimal
    /// <Summary>

    public class ItemAccessorFake : IItemAccessor
    {
        public List<Item> _itemList = new List<Item>();
        public List<string> _itemTypes;
        public List<string> _itemIDList = new List<string>();



        public ItemAccessorFake()
        {


            _itemList.Add(new Item()
            {
                ItemID = "Black Coat",
                ItemLocationID = 1,
                ItemTypeID = "Coat",
                Weight = 10.0m,
                IsFragile = false,
                AvgValue = 80.0m,
                QtyOnHand = 3,
                QtyReserved = 4,
                ItemImage = null
            });
            _itemList.Add(new Item()
            {
                ItemID = "Black Gloves",
                ItemLocationID = 2,
                ItemTypeID = "Glove",
                Weight = 2.0m,
                IsFragile = false,
                AvgValue = 9.0m,
                QtyOnHand = 3,
                QtyReserved = 4,
                ItemImage = null
            });
            _itemList.Add(new Item()
            {
                ItemID = "Black Hat",
                ItemLocationID = 3,
                ItemTypeID = "Coat",
                Weight = 3.0m,
                IsFragile = false,
                AvgValue = 8.0m,
                QtyOnHand = 3,
                QtyReserved = 4,
                ItemImage = null
            });
            _itemTypes = new List<string>();
            _itemTypes.Add("Test1");
            _itemTypes.Add("Test2");
            _itemTypes.Add("Test3");


            /// <summary>
            /// Creator: Nicole Shireman
            /// Created: 3/22/2026
            /// Summary: Adding more items to _itemList for my test methods
            /// Last Updated By: Nicole Shireman
            /// Last Updated: 3/22/2026
            /// What was Changed: Initial Creation
            /// </summary>
            _itemList.Add(new Item()
            {
                ItemID = "Zim",
                ItemLocationID = 7,
                ItemTypeID = "Invading Alien",
                Weight = 25.0m,
                IsFragile = false,
                AvgValue = 250.0m,
                QtyOnHand = 1,
                QtyReserved = 1,
                ItemImage = null,
                IsActive = true
            });
            _itemList.Add(new Item()
            {
                ItemID = "Alien Buddy",
                ItemLocationID = 8,
                ItemTypeID = "Gir Robot",
                Weight = 33.0m,
                IsFragile = false,
                AvgValue = 350.0m,
                QtyOnHand = 1,
                QtyReserved = 1,
                ItemImage = null,
                IsActive = false
            });


            /// <Summary>
            /// Creator: Former Team Member, Caspian Wilson
            /// Created: 02/27/2026
            /// Summary: Method to fake access of database to return false item IDs
            /// Last Updated By: Caspian Wilson
            /// Last Updated: 02/27/2026 
            /// What Was Changed: Initial Creation
            /// <Summary>

            _itemIDList.Add("Gloink");
            _itemIDList.Add("Gummy Crocodile");
            _itemIDList.Add("Cassette");
            _itemIDList.Add("Spatula");
            _itemIDList.Add("Baseball Bat");
            _itemIDList.Add("Shotgun");
            _itemIDList.Add("Key");
        }



        /// <Summary>
        /// Creator: Former Team Member
        /// Created: 01/29/2026
        /// Summary: Method to fake access of database to return list of items
        /// Last Updated By: Former Team Member 
        /// Last Updated: 01/29/2026 
        /// What Was Changed: Initial Creation
        /// <Summary>

        public List<Item> GetAllItems()
        {
            List<Item> items = _itemList;
            return items;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/25/2026
        /// Summary: Mocks the connection with the db and
        ///          returns _itemTypes
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>A list of ItemTypeIDs as strings</returns>
        public List<string> SelectItemTypeNames()
        {
            return _itemTypes;
        }

        /// <Summary>
        /// Creator: Former Team Member, Caspian Wilson
        /// Created: 01/29/2026
        /// Summary: Method to fake access of database to return list of items
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 02/27/2026
        /// What Was Changed: Initial Creation
        /// <Summary>
        public List<string> GetAllItemIDs()
        {
            List<string> items = _itemIDList;
            return items;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 3/08/2026
        /// Summary: Method to fake access of database to add new item types
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/08/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int InsertNewItemType(ItemType itemType)
        {
            int isAdded = 0;
            int oldItemTypeCount = _itemTypes.Count;

            string? itemTypeList = _itemTypes.Find(i => i == itemType.ItemTypeID);

            if (itemTypeList == null)
            {
                _itemTypes.Add(itemType.ItemTypeID);
            }
            if (_itemTypes.Count == oldItemTypeCount + 1)
            {
                isAdded = 1;
            }
            else
            {
                throw new Exception("Adding item type failed.");
            }
            return isAdded;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 3/08/2026
        /// Summary: Method to fake access of database to add new items
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/08/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int InsertNewItem(Item item)
        {
            int isAdded = 0;
            int oldItemCount = _itemList.Count;

            Item itemList = _itemList.Find(i => i.ItemID == item.ItemID);

            if (itemList == null)
            {
                _itemList.Add(new Item()
                {
                    ItemID = "Stapler",
                    ItemLocationID = 4,
                    ItemTypeID = "Office Supply",
                    Weight = 2.0m,
                    IsFragile = false,
                    AvgValue = 12.0m,
                    QtyOnHand = 7,
                    QtyReserved = 1,
                    ItemImage = null
                });
            }
            if (_itemList.Count == oldItemCount + 1)
            {
                isAdded = 1;
            }
            else
            {
                throw new Exception("Adding item failed.");
            }
            return isAdded;

        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 3/22/2026
        /// Summary: Method to fake access of database to select an item by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public Item SelectItemByID(string id)
        {
            foreach (Item item in _itemList)
            {
                if (item.ItemID == id)
                {
                    return item;
                }
            }
            throw new ArgumentException("Item not found!");
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 3/22/2026
        /// Summary: Method to fake access of database to deactivate or reactivate an item by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int DeactivateReactivateItemByID(string id, bool newActiveStatus)
        {
            int updated = 0;

            foreach (Item item in _itemList)
            {
                if (item.ItemID == id)
                {
                    item.IsActive = newActiveStatus;
                    updated = 1;
                    break;
                }
            }

            return updated;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 3/22/2026
        /// Summary: Method to fake access of database to update an item by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int UpdateItemByID(string id, Item oldItem, Item newItem)
        {
            int updated = 0;

            foreach (Item item in _itemList)
            {
                if (item.ItemID == id && item.Weight == oldItem.Weight && item.IsFragile == oldItem.IsFragile &&
                    item.ItemTypeID == oldItem.ItemTypeID && item.AvgValue == oldItem.AvgValue &&
                    item.QtyOnHand == oldItem.QtyOnHand && item.QtyReserved == oldItem.QtyReserved)
                {
                    item.Weight = newItem.Weight;
                    item.IsFragile = newItem.IsFragile;
                    item.ItemTypeID = newItem.ItemTypeID;
                    item.AvgValue = newItem.AvgValue;
                    item.QtyOnHand = newItem.QtyOnHand;
                    item.QtyReserved = newItem.QtyReserved;

                    updated = 1;
                    break;
                }
            }

            return updated;
        }
    }
}
