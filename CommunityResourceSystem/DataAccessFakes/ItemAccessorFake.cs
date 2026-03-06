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
       /// Creator: Asle Hagen
       /// Created: 01/29/2026
       /// Summary: Item class of fakes to represent items in inventory (not perishables) for testing
       /// Last Updated By: Asle Hagen 
       /// Last Updated: 02/12/2026 
       /// What Was Changed: Removed batch stuff to separate batch and item accessors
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
                Weight = 10.0,
                IsFragile = false,
                AvgValue = 80.0,
                QtyOnHand = 3,
                QtyReserved = 4,
                ItemImage = null
            });
            _itemList.Add(new Item()
            {
                ItemID = "Black Gloves",
                ItemLocationID = 2,
                ItemTypeID = "Glove",
                Weight = 2.0,
                IsFragile = false,
                AvgValue = 9.0,
                QtyOnHand = 3,
                QtyReserved = 4,
                ItemImage = null
            });
            _itemList.Add(new Item()
            {
                ItemID = "Black Hat",
                ItemLocationID = 3,
                ItemTypeID = "Coat",
                Weight = 3.0,
                IsFragile = false,
                AvgValue = 8.0,
                QtyOnHand = 3,
                QtyReserved = 4,
                ItemImage = null
            });
            _itemTypes = new List<string>();
            _itemTypes.Add("Test1");
            _itemTypes.Add("Test2");
            _itemTypes.Add("Test3");



            /// <Summary>
            /// Creator: Asle Hagen, Caspian Wilson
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
        /// Creator: Asle Hagen
        /// Created: 01/29/2026
        /// Summary: Method to fake access of database to return list of items
        /// Last Updated By: Asle Hagen 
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
        /// Creator: Asle Hagen, Caspian Wilson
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
    }
}
