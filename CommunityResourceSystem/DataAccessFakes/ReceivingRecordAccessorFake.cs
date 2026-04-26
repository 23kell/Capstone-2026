using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{

    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/06/2026
    /// Summary: Tests related to Receiving Records
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/06/2026
    /// Changes: Initial Creation
    
    /// </summary>
    public class ReceivingRecordAccessorFake : IReceivingRecordAccessor
    {
        private List<ReceivingRecordVM> _receivingRecordsVM;
        private List<ReceivingRecord> _receivingRecords;
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: Tests related to Receiving Records
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation
        
    /// </summary>
        public ReceivingRecordAccessorFake()
        {
            _receivingRecords = new List<ReceivingRecord>();

            _receivingRecords.Add(new ReceivingRecord() 
            {
                ReceivingRecordID = 5,
                PerishableBatchID = 10019,
                ItemID = "Iron Ingot",
                DonorID = "Harold",
                ReceivingUserID = "Monique",
                DateReceived = DateTime.Now,
                Notes = null, 
                Unit = "110",
                Category = "Canned Goods"
            });
            _receivingRecords.Add(new ReceivingRecord()
            {
                ReceivingRecordID = 6,
                PerishableBatchID = 10002,
                ItemID = "Silver Ingot",
                DonorID = "Donothan",
                ReceivingUserID = "Serris",
                DateReceived = DateTime.Now,
                Notes = "Fragile in cold enviornments",
                Unit = "28",
                Category = "Frozen Goods"
            });
            _receivingRecords.Add(new ReceivingRecord()
            {
                ReceivingRecordID = 7,
                PerishableBatchID = 10001,
                ItemID = "Bronze Chestplate",
                DonorID = "Harold",
                ReceivingUserID = "Serris",
                DateReceived = DateTime.Now,
                Notes = "Eyestraining when wet",
                Unit = "134"
            });
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/12/2026
        /// Summary:  Test initialize for Delete Receiving Record
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/12/2026
        /// Changes: Initial Creation
        /// </summary>
        public int DeleteRestoreReceivingRecord(int receivingRecordID, bool active)
        {
            int count = 0;
            for (int r = 0; r < _receivingRecords.Count; r++)
            {
                if (_receivingRecords[r].ReceivingRecordID == receivingRecordID)
                {
                    _receivingRecords[r].Active = active;
                    count++;
                }
            }
            if (count == 0)
            {
                throw new ArgumentException("Could not find Receiving Record.");
            }
            return count;
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary:  Test initialize for Insert Receiving Record
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation

        /// </summary>
        public int InsertReceivingRecord(int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category)
        {
            int count = 0;
            try
            {
                if ((!perishableBatchID.HasValue || perishableBatchID >= 10000) && receivingUserID != null && donorID != null)
                {
                    _receivingRecords.Add(new ReceivingRecord()
                    {
                        ReceivingRecordID = _receivingRecords.Count,
                        PerishableBatchID = perishableBatchID,
                        ItemID = itemID,
                        DonorID = donorID,
                        ReceivingUserID = receivingUserID,
                        DateReceived = dateReceived,
                        Notes = notes,
                        Unit = unit,
                        Category = category
                    });
                    count++;
                    return count;
                }
                else
                {
                    throw new ArgumentException("Perishable Batch ID Cannot be less than 10000");
                }
            }
            catch (Exception e)
            {
                throw new ArgumentException("Could not add Receiving Record.");
            }
        }

      

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: Test for Select All Receiving Records
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation
        
    /// </summary>
        public List<ReceivingRecord> SelectAllReceivingRecords()
        {
            List<ReceivingRecord> records = [.. _receivingRecords];
            return records;
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/03/2026
        /// Summary: Test for Select All Receiving Records
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/03/2026
        /// Changes: Initial Creation
        /// </summary>
        public List<ReceivingRecordVM> SelectAllReceivingRecordsVM()
        {
            /*
            This may look weird at first, but all this code does is turn this:

            List<ReceivingRecordVM> records = new List<ReceivingRecordVM>();
            foreach (var record in _receivingRecordsVM)
            {
                records.Add(record);
            }
             
            into this:
            List<ReceivingRecordVM> records = [.. _receivingRecordsVM];

             */
            List<ReceivingRecordVM> records = [.. _receivingRecordsVM];
            return records;
        }




        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: Test for Select Receiving Record
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation

        /// </summary>
        public ReceivingRecord SelectReceivingRecord(int id)
        {
            foreach (ReceivingRecord r in _receivingRecords)
            {
                if (r.ReceivingRecordID == id)
                {
                    return r;
                }
            }
            throw new ArgumentException("Receiving record not found.");
        }





        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: Test for Update Receiving Record
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation
        
    /// </summary>
        public int UpdateReceivingRecord(int receivingRecordID, int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category)
        {

            int count = 0;
            for (int r = 0; r < _receivingRecords.Count; r++)
            {
                if (_receivingRecords[r].ReceivingRecordID == receivingRecordID && (!perishableBatchID.HasValue || perishableBatchID >= 10000) && receivingUserID != null && donorID != null)
                {
                    _receivingRecords[r].PerishableBatchID = perishableBatchID;
                    _receivingRecords[r].ItemID = itemID;
                    _receivingRecords[r].ReceivingUserID = receivingUserID;
                    _receivingRecords[r].DonorID = donorID;
                    _receivingRecords[r].DateReceived = dateReceived;
                    _receivingRecords[r].Notes = notes;
                    _receivingRecords[r].Unit = unit;
                    _receivingRecords[r].Category = category;
                    count++;
                }
            }
            if (count == 0)
            {
                throw new ArgumentException("Could not find Receiving Record.");
            }
            return count;
        }

        
    }
}
