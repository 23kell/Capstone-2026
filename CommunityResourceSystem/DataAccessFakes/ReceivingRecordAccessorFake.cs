using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
    public class ReceivingRecordAccessorFake : IReceivingRecordAccessor
    {
        private List<ReceivingRecord> _receivingRecords;

        public ReceivingRecordAccessorFake()
        {
            _receivingRecords = new List<ReceivingRecord>();

            _receivingRecords.Add(new ReceivingRecord() 
            {
                ReceivingRecordID = 5,
                PerishableBatchID = 3,
                ItemID = "Iron Ingot",
                DonorID = "Harold",
                ReceivingUserID = "Monique",
                DateReceived = DateTime.Now,
                Notes = null, 
                Unit = "110"
            });
            _receivingRecords.Add(new ReceivingRecord()
            {
                ReceivingRecordID = 6,
                PerishableBatchID = 3,
                ItemID = "Silver Ingot",
                DonorID = "Donothan",
                ReceivingUserID = "Serris",
                DateReceived = DateTime.Now,
                Notes = "Fragile in cold enviornments",
                Unit = "28"
            });
            _receivingRecords.Add(new ReceivingRecord()
            {
                ReceivingRecordID = 7,
                PerishableBatchID = 4,
                ItemID = "Bronze Chestplate",
                DonorID = "Harold",
                ReceivingUserID = "Serris",
                DateReceived = DateTime.Now,
                Notes = "Eyestraining when wet",
                Unit = "134"
            });
        }

        public int InsertReceivingRecord(int perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string notes, string unit)
        {
            int count = 0;
            try
            {
                _receivingRecords.Add(new ReceivingRecord()
                {
                    ReceivingRecordID = _receivingRecords.Count,
                    PerishableBatchID = perishableBatchID,
                    ItemID =itemID,
                    DonorID = donorID,
                    ReceivingUserID = receivingUserID,
                    DateReceived = dateReceived,
                    Notes = notes,
                    Unit = unit
                });
                count++;
                return count;
            }
            catch (Exception e)
            {
                throw new ArgumentException("Could not add Receiving Record.");
            }
        }

        public List<ReceivingRecord> SelectAllReceivingRecords()
        {
            List<ReceivingRecord> records = [.. _receivingRecords];
            return records;
        }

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

        public int UpdateReceivingRecord(int domainID, int perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string notes, string unit)
        {
            int count = 0;
            for (int r = 0; r < _receivingRecords.Count; r++)
            {
                if (_receivingRecords[r].ReceivingRecordID == domainID)
                {
                    _receivingRecords[r].PerishableBatchID = perishableBatchID;
                    _receivingRecords[r].ItemID = itemID;
                    _receivingRecords[r].ReceivingUserID = receivingUserID;
                    _receivingRecords[r].DonorID = donorID;
                    _receivingRecords[r].DateReceived = dateReceived;
                    _receivingRecords[r].Notes = notes;
                    _receivingRecords[r].Unit = unit;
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
