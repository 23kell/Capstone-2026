using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 02/27/2026   
    /// Summary: Interface methods for Receiving Record Manager
    /// Last Updated By: Caspian Wilson
    /// Last Updated: 2/27/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface IReceivingRecordManager
    {
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for adding receiving records
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        bool AddReceivingRecord(int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category);

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for getting a receiving record
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public ReceivingRecord RetriveReceivingRecord(int id);

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for retriving all receiving records
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<ReceivingRecord> RetriveAllReceivingRecords();
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for retriving all receiving records
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ReceivingRecordVM> RetriveAllReceivingRecordsVM();

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for editing Receiving records.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field

        /// </summary>
        public int EditReceivingRecord(int domainID, int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category);
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/12/2026   
        /// Summary: Method for toggling or deleting a receiving record
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 4/12/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ToggleReceivingRecord(int id, bool active);
    }
}
