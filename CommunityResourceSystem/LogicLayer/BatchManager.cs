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
    ///    Creator: Asle Hagen
    ///    Created: 02/12/2026
    ///    Summary: Batch Manager class to manage batch methods
    ///    Last Updated By: Asle Hagen 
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
        ///   Creator: Asle Hagen
        ///   Created: 02/10/2026
        ///   Summary: Method to get perishable batches from database
        ///   Last Updated By: Asle Hagen 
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
        ///   Creator: Asle Hagen
        ///   Created: 02/12/2026
        ///   Summary: Method to get perishable batches by type from database
        ///   Last Updated By: Asle Hagen 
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
    }
}
