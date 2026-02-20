using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;


namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Asle Hagen 
    /// Created: 1/29/2026
    /// Summary: Interface for Item Manager
    /// Last Updated By: Asle Hagen
    /// Last Updated: 1/29/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public interface IItemManager
    {
        public List<Item> GetAllItems();

        
    }
}
