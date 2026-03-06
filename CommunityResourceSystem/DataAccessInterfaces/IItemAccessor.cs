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
    /// Last Updated: 2/27/2026
    /// What was Changed: Created SelectItemTypeNames
    /// </summary>
    public interface IItemAccessor
    {
        /// <summary>
        /// Creator: Asle Hagen 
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
        /// Creator: Asle Hagen, Caspian Wilson 
        /// Created: 2/27/2026
        /// Summary: An alternate to the getallitems method that converts a decimal to a string instead.
        /// Last Updated By: Asle Hagen
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation and creation of GetAllItems
        /// </summary>
        public List<string> GetAllItemIDs();
    }
}
