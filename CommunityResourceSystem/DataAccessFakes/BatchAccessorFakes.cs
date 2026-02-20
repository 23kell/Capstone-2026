using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
   
       /// <Summary>
       /// Creator: Asle Hagen
       /// Created: 02/12/2026
       /// Summary: Perishable Batch class of fakes to represent items in inventory (not items) for testing
       /// Last Updated By: Asle Hagen 
       /// Last Updated: 02/12/2026 
       /// What Was Changed: Initital Creation, added getallperishablesbatches and getallperishablesbatchesbytype methods
       /// <Summary>
    
    public class BatchAccessorFakes : IBatchAccessor
    {
        List<PerishableBatch> _perishablesList = new List<PerishableBatch>();

        public BatchAccessorFakes() 
        {
            _perishablesList.Add(new PerishableBatch()
            {
                PerishableBatchID = 1,
                PerishableItemTypeID = "Fruits",
                PerishableLocationID = 1,
                ItemCount = 5,
                Description = "A batch of apples",
                ExpirationDate = new DateTime(2004, 1, 2),
                DateObtained = new DateTime(2004, 1, 1),
                Weight = (decimal)2.4,
                Fragile = true,
                Active = true
            });

            _perishablesList.Add(new PerishableBatch()
            {
                PerishableBatchID = 2,
                PerishableItemTypeID = "Fruits",
                PerishableLocationID = 1,
                ItemCount = 15,
                Description = "A batch of apples",
                ExpirationDate = new DateTime(2004, 1, 2),
                DateObtained = new DateTime(2004, 1, 1),
                Weight = (decimal)2.4,
                Fragile = true,
                Active = true
            });

            _perishablesList.Add(new PerishableBatch()
            {
                PerishableBatchID = 3,
                PerishableItemTypeID = "Fruits",
                PerishableLocationID = 1,
                ItemCount = 10,
                Description = "A batch of apples",
                ExpirationDate = new DateTime(2004, 1, 2),
                DateObtained = new DateTime(2004, 1, 1),
                Weight = (decimal)2.4,
                Fragile = true,
                Active = true
            });
            _perishablesList.Add(new PerishableBatch()
            {
                PerishableBatchID = 4,
                PerishableItemTypeID = "Veggies",
                PerishableLocationID = 2,
                ItemCount = 5,
                Description = "A batch of carrots",
                ExpirationDate = new DateTime(2004, 1, 2),
                DateObtained = new DateTime(2004, 1, 1),
                Weight = (decimal)2.4,
                Fragile = true,
                Active = true
            });
            _perishablesList.Add(new PerishableBatch()
            {
                PerishableBatchID = 5,
                PerishableItemTypeID = "Veggies",
                PerishableLocationID = 2,
                ItemCount = 12,
                Description = "A batch of carrots",
                ExpirationDate = new DateTime(2004, 1, 2),
                DateObtained = new DateTime(2004, 1, 1),
                Weight = (decimal)2.4,
                Fragile = true,
                Active = true
            });
        }

        
       /// <Summary>
       /// Creator: Asle Hagen
       /// Created: 02/10/2026
       /// Summary: Method to fake access of database that returns a list of perishable batches
       /// Last Updated By: Asle Hagen 
       /// Last Updated: 02/12/2026 
       /// What Was Changed: Moved from ItemAccessor to BatchAccessor
       /// <Summary>
        
        public List<PerishableBatch> GetAllPerishableBatches()
        {
            List<PerishableBatch> batches = _perishablesList;
            return batches;
        }

        
       /// <Summary>
       /// Creator: Asle Hagen
       /// Created: 02/12/2026
       /// Summary: Method to fake access of database that returns a list of perishable batches by type
       /// Last Updated By: Asle Hagen 
       /// Last Updated: 02/12/2026 
       /// What Was Changed: Moved from ItemAccessor to BatchAccessor
       /// <Summary>
        
        public List<PerishableBatch> GetPerishableBatchesByType(string perishableItemTypeID)
        {
            List<PerishableBatch> batchesByType = new List<PerishableBatch>();
            foreach (PerishableBatch batch in _perishablesList)
            {
                if (batch.PerishableItemTypeID == perishableItemTypeID)
                {
                    batchesByType.Add(batch);
                }
            }

            return batchesByType;
        }
    }
}
