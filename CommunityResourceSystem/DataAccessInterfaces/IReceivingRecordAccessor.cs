using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    public interface IReceivingRecordAccessor
    {
        /// <summary>
        /// Creator: Caspian Wilson 
        /// Created: 2/27/2026
        /// Summary: Interface for Item Accessor InsertReceivingRecord
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What was Changed: Added Category field
        
    /// </summary>
        public int InsertReceivingRecord(int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category);
        /// <summary>
        /// Creator: Caspian Wilson 
        /// Created: 2/27/2026
        /// Summary: Interface for Item Accessor SelectReceivingRecord
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation
        
    /// </summary>
        public ReceivingRecord SelectReceivingRecord(int id);
        /// <summary>
        /// Creator: Caspian Wilson 
        /// Created: 2/27/2026
        /// Summary: Interface for Item Accessor SelectAllReceivingRecords
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation
        
    /// </summary>
        public List<ReceivingRecord> SelectAllReceivingRecords();
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/03/2026   
        /// Summary: Method setup for obtaining all receiving records
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ReceivingRecordVM> SelectAllReceivingRecordsVM();
        /// <summary>
        /// Creator: Caspian Wilson 
        /// Created: 2/27/2026
        /// Summary: Interface for Item Accessor UpdateReceivingRecord
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What was Changed: Added Category field

        /// </summary>
        public int UpdateReceivingRecord(int receivingRecordID, int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category);


        /// <summary>
        /// Creator: Caspian Wilson 
        /// Created: 3/26/2026
        /// Summary: Interface for Receiving Record Accessor DeleteRestoreReceivingRecord
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 3/26/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int DeleteRestoreReceivingRecord(int receivingRecordID, bool active);
    }
}
