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

    ///    <Summary>
    ///    Creator: Asle Hagen
    ///    Created: 01/29/2026
    ///    Summary: Item Manager class to manage item methods
    ///    Last Updated By: Asle Hagen 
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
        ///    Creator: Asle Hagen
        ///    Created: 01/29/2026
        ///    Summary: Method to get items from database
        ///    Last Updated By: Asle Hagen 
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

        
    }
}
