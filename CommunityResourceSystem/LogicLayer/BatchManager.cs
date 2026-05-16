using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{

    ///    <Summary>
    ///    Creator: Former Team Member
    ///    Created: 02/12/2026
    ///    Summary: Batch Manager class to manage batch methods
    ///    Last Updated By: Former Team Member 
    ///    Last Updated: 02/12/2026 
    ///    What Was Changed: Inital Creation
    ///    <Summary>

    public class BatchManager : IBatchManager
    {
        private IBatchAccessor _batchAccessor;
        public BatchManager()
        {
            _batchAccessor = new BatchAccessor();
        }
        public BatchManager(IBatchAccessor batchAccessor)
        {
            _batchAccessor = batchAccessor;
        }


        ///   <Summary>
        ///   Creator: Former Team Member
        ///   Created: 02/10/2026
        ///   Summary: Method to get perishable batches from database
        ///   Last Updated By: Former Team Member 
        ///   Last Updated: 02/12/2026 
        ///   What Was Changed: Moved to BatchManager from ItemManager
        ///   <Summary>


        public List<PerishableBatch> GetAllPerishableBatches()
        {
            List<PerishableBatch> batches = null;
            try
            {
                batches = _batchAccessor.GetAllPerishableBatches();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("List Not Found." + ex);
            }

            return batches;
        }


        ///   <Summary>
        ///   Creator: Former Team Member
        ///   Created: 02/12/2026
        ///   Summary: Method to get perishable batches by type from database
        ///   Last Updated By: Former Team Member 
        ///   Last Updated: 02/12/2026 
        ///   What Was Changed: Inital Creation
        ///   <Summary>

        public List<PerishableBatch> GetPerishableBatchesByType(string perishableItemTypeID)
        {
            List<PerishableBatch> batches = null;
            try
            {
                batches = _batchAccessor.GetPerishableBatchesByType(perishableItemTypeID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("List Not Found." + ex);
            }

            return batches;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Gets a PerishableBatch with a matching PerishableBatchID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public PerishableBatchVM GetPerishableBatchByID(int perishableBatchID)
        {
            PerishableBatchVM result = null;

            try
            {
                result = _batchAccessor.SelectPerishableBatchByID(perishableBatchID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Could not find perishable batch with id {perishableBatchID}", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Adds a new PerishableBatch to the database
        ///          returns the new PerishableBatch's PerishableBatchID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public int AddPerishableBatch(PerishableBatch perishableBatch)
        {
            int newID = 0;

            try
            {
                newID = _batchAccessor.InsertPerishableBatch(perishableBatch);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add new perishable batch.", ex);
            }

            return newID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Edits an existing PerishableBatch
        ///          returns true if successfully updated false otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public bool EditPerishableBatch(PerishableBatch perishableBatch)
        {
            bool wasUpdated = false;

            try
            {
                wasUpdated = (1 == _batchAccessor.UpdatePerishableBatch(perishableBatch));
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to updated perishable batch with id {perishableBatch.PerishableBatchID}", ex);
            }

            return wasUpdated;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Gets a list of all distinct PerishableItemTypeIDs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> GetPerishableItemTypeIDs()
        {
            List<string> results = new List<string>();

            try
            {
                results = _batchAccessor.SelectPerishableItemTypeIDs();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to get a list of perishable item types.", ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/20/2026
        /// Summary: Method to deactivate or reactivate perishable batch
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-20
        /// What Was Changed: Inital Creation
        /// </summary>
        public bool DeactivateReactivatePerishableBatchByID(int id, bool active)
        {
            bool result = false;
            try
            {
                result = _batchAccessor.DeactivateReactivatePerishableBatchByID(id, active) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not deactivate batch." + ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Deactivates a perishable batch by its ID
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivatePerishableBatch(int perishableBatchID)
        {
            bool deactivated = false;
            try
            {
                int rowsAffected = _batchAccessor.DeactivatePerishableBatch(perishableBatchID);
                if (rowsAffected == 0)
                {
                    throw new ArgumentException("Perishable batch not found or already deactivated.");
                }
                deactivated = (rowsAffected == 1);
            }
            catch (Exception ex)
            {

                throw new ApplicationException($"Failed to deactivate perishable batch with id {perishableBatchID}", ex);
            }
            return deactivated;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Reactivates a perishable batch by its ID
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivatePerishableBatch(int perishableBatchID)
        {
            bool reactivated = false;
            try
            {
                int rowsAffected = _batchAccessor.ReactivatePerishableBatch(perishableBatchID);
                if (rowsAffected == 0)
                {
                    throw new ArgumentException("Perishable batch not found or already active.");
                }
                reactivated = (rowsAffected == 1);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to reactivate perishable batch with id {perishableBatchID}", ex);
            }
            return reactivated;
        }
    }
}