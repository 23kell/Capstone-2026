using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Asle Hagen 
    /// Created: 1/29/2026
    /// Summary: Interface for Item Accessor
    /// Last Updated By: Asle Hagen
    /// Last Updated: 1/29/2026
    /// What was Changed: Initial Creation and creation of GetAllItems
    /// </summary>
    public interface IItemAccessor
    {
        public List<Item> GetAllItems();

    }
}
