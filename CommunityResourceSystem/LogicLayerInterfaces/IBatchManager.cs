using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{

    ///   <Summary>
    ///   Creator: Former Team Member
    ///   Created: 02/12/2026
    ///   Summary: Batch Interface class to access batch methods
    ///   Last Updated By: Former Team Member 
    ///   Last Updated: 02/12/2026 
    ///   What Was Changed: Inital Creation 
    ///   <Summary>

    public interface IBatchManager
    {
        public List<PerishableBatch> GetAllPerishableBatches();
        public List<PerishableBatch> GetPerishableBatchesByType(string perishableItemTypeID);
		
		/// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Gets a perishable batch by id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public PerishableBatchVM GetPerishableBatchByID(int perishableBatchID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Gets a list of perishable item type ids
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> GetPerishableItemTypeIDs();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Adds a new perishable batch into the database
        ///          returns the new id.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public int AddPerishableBatch(PerishableBatch perishableBatch);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Updates the PerishableBatch at the id.
        ///          Returns true if updated.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public bool EditPerishableBatch(PerishableBatch perishableBatch);

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 2026-04-23
        /// Summary: Deactivates or reactivates a perishable batch.
        ///          Pass active=false to deactivate, active=true to reactivate.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2026-04-23
        /// What Was Changed: Inital Creation
        /// </summary>
        public bool DeactivateReactivatePerishableBatchByID(int id, bool active);

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Deactivates a perishable batch by id.
        ///          Returns the number of rows affected.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public bool DeactivatePerishableBatch(int perishableBatchID);

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Reactivates a perishable batch by id.
        ///          Returns the number of rows affected.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public bool ReactivatePerishableBatch(int perishableBatchID);
    }
}