using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Former Team Member 
    /// Created: 2/12/2026
    /// Summary: Interface for Batch Accessor
    /// Last Updated By: Former Team Member
    /// Last Updated: 2/12/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public interface IBatchAccessor
    {
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 2026-04-10
        /// Summary: Select a perishable batch based on the id
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<PerishableBatch> GetAllPerishableBatches();
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Select a perishable batch based on the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<PerishableBatch> GetPerishableBatchesByType(string perishableItemTypeID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Select a perishable batch based on the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public PerishableBatchVM SelectPerishableBatchByID(int perishableBatchID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Selects distinct PerishableItemTypeIDs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectPerishableItemTypeIDs();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Inserts a new perishable batch
        ///          returns the new batch's id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public int InsertPerishableBatch(PerishableBatch perishableBatch);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Updates the PerishableBatch at the id.
        ///          Returns number of rows affected.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public int UpdatePerishableBatch(PerishableBatch perishableBatch);

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 2026-04-10
        /// Summary: Deactivates or reactivates a perishable batch by ID.
        ///          Pass active=false to deactivate, active=true to reactivate.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public int DeactivateReactivatePerishableBatchByID(int id, bool active);

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Deactivates the PerishableBatch at the id.
        ///          Returns number of rows affected.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public int DeactivatePerishableBatch(int perishableBatchID);

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Reactivates the PerishableBatch at the id.
        ///          Returns number of rows affected.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public int ReactivatePerishableBatch(int perishableBatchID);
    }
}
