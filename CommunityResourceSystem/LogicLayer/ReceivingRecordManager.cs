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
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 02/27/2026   
    /// Summary: Manager for receiving record
    /// Last Updated By: Caspian Wilson
    /// Last Updated: 2/27/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class ReceivingRecordManager : IReceivingRecordManager
    {
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: receiving record manager constructors
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public IReceivingRecordAccessor _recordAccessor;
        public ReceivingRecordManager()
        {
            _recordAccessor = new ReceivingRecordAccessor();
        }

        public ReceivingRecordManager(IReceivingRecordAccessor receivingRecordAccessor)
        {
            _recordAccessor = receivingRecordAccessor;
        }


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: method for adding receiving records
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public bool AddReceivingRecord(int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category)
        {
            bool result = false;

            try
            {
                result = (1 == _recordAccessor.InsertReceivingRecord(perishableBatchID, itemID, receivingUserID, donorID, dateReceived, notes, unit, category));
                if (!result)
                {
                    throw new ApplicationException("Duplicate record found.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create new user", ex);
            }

            return result;
        }


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for editing receiving records
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int EditReceivingRecord(int domainID, int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category)
        {
            int result = 0;

            try
            {
                result = (_recordAccessor.UpdateReceivingRecord(domainID, perishableBatchID, itemID, receivingUserID, donorID, dateReceived, notes, unit, category));
                if (result == 0)
                {
                    throw new ApplicationException("Duplicate record found.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update ", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for retrieving all receiving records.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>

        public List<ReceivingRecord> RetriveAllReceivingRecords()
        {
            List<ReceivingRecord> item = null;
            
            try
            {
            
                item = _recordAccessor.SelectAllReceivingRecords();
                
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Select all Receiving Records Failed", ex);
            }
            return item;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for getting a receiving record
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>

        public ReceivingRecord RetriveReceivingRecord(int id)
        {
            ReceivingRecord receivingRecord = null;

            try
            {
                receivingRecord = _recordAccessor.SelectReceivingRecord(id);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Select Receiving Record Failed.", ex);
            }
            return receivingRecord;
        }
    }
}
