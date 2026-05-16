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
    /// Creator: Former Team Member
    /// Created: 02/12/2026
    /// Summary: Perishable Batch class of fakes to represent items in inventory (not items) for testing
    /// Last Updated By: Former Team Member 
    /// Last Updated: 02/12/2026 
    /// What Was Changed: Initital Creation, added getallperishablesbatches and getallperishablesbatchesbytype methods
    /// <Summary>

    public class BatchAccessorFakes : IBatchAccessor
    {
        List<PerishableBatch> _perishablesList = new List<PerishableBatch>();
        List<PerishableBatchVM> _perishableVMs = new List<PerishableBatchVM>();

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

            _perishableVMs.Add(new PerishableBatchVM()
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
                Active = true,
                CorrectTemperature = (decimal)45.1,
                PerishableItemTypeImage = new byte[255],
                NuritionLabelImage =new byte[255],
            });
            _perishableVMs.Add(new PerishableBatchVM()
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
                Active = true,
                CorrectTemperature = (decimal)45.1,
                PerishableItemTypeImage = new byte[255],
                NuritionLabelImage = new byte[255],
            });
            _perishableVMs.Add(new PerishableBatchVM()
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
                Active = true,
                CorrectTemperature = (decimal)45.1,
                PerishableItemTypeImage = new byte[255],
                NuritionLabelImage = new byte[255],
            });
        }

        
       /// <Summary>
       /// Creator: Former Team Member
       /// Created: 02/10/2026
       /// Summary: Method to fake access of database that returns a list of perishable batches
       /// Last Updated By: Former Team Member 
       /// Last Updated: 02/12/2026 
       /// What Was Changed: Moved from ItemAccessor to BatchAccessor
       /// <Summary>
        
        public List<PerishableBatch> GetAllPerishableBatches()
        {
            List<PerishableBatch> batches = _perishablesList;
            return batches;
        }

        
       /// <Summary>
       /// Creator: Former Team Member
       /// Created: 02/12/2026
       /// Summary: Method to fake access of database that returns a list of perishable batches by type
       /// Last Updated By: Former Team Member 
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

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Returns a PerishableBatch with a matching ID from the fake data
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public PerishableBatchVM SelectPerishableBatchByID(int perishableBatchID)
        {
            PerishableBatchVM result = _perishableVMs.Where(batch => batch.PerishableBatchID == perishableBatchID)
                                                       .FirstOrDefault();
            if (result == null)
            {
                throw new Exception($"Could not find perishable batch with id {perishableBatchID}");
            }

            return result;
        }


        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Inserts a new PerishableBatch into 
        ///          _perishablesList
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public int InsertPerishableBatch(PerishableBatch perishableBatch)
        {
            int newID = 0;

            string[] validTypes = new string[] { "Fruits", "Veggies", "Dairy" };
            int[] validLocationIDs = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            if (!validTypes.Contains(perishableBatch.PerishableItemTypeID))
            {
                throw new Exception("PerishabeItemTypeID is invalid.");
            }

            if (!validLocationIDs.Contains(perishableBatch.PerishableLocationID))
            {
                throw new Exception("PerishableLocationID is invalid.");
            }

            _perishablesList.Add(perishableBatch);
            newID = _perishablesList.Count;

            return newID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Updates an existing PreishableBatch from the _perishableBatch list
        ///          where the PerishableBatchID match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdatePerishableBatch(PerishableBatch perishableBatch)
        {
            int count = 0;

            string[] validTypes = new string[] { "Fruits", "Veggies", "Dairy" };
            int[] validLocationIDs = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            if (!validTypes.Contains(perishableBatch.PerishableItemTypeID))
            {
                throw new Exception("PerishabeItemTypeID is invalid.");
            }

            if (!validLocationIDs.Contains(perishableBatch.PerishableLocationID))
            {
                throw new Exception("PerishableLocationID is invalid.");
            }

            for (int i = 0; i < _perishablesList.Count; i++)
            {
                if (_perishablesList[i].PerishableBatchID == perishableBatch.PerishableBatchID)
                {
                    _perishablesList[i] = perishableBatch;
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Gets a list of all distinct PerishableItemTypeIDs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectPerishableItemTypeIDs()
        {
            List<string> results = new List<string>();
            results = _perishablesList.Select(b => b.PerishableItemTypeID).Distinct().ToList();
            return results;
        }

		/// <Summary>
        /// Creator: Former Team Member, Caspian Wilson
        /// Created: 04/20/2026
        /// Summary: Delete/restore a perishable batch, or rather deactivate/reactivate
        /// Last Updated By: Former Team Member 
        /// Last Updated: 04/20/2026 
        /// What Was Changed: Moved from ItemAccessor to BatchAccessor
        /// <Summary>
        public int DeactivateReactivatePerishableBatchByID(int id, bool active)
        {
            int updated = 0;

            foreach (PerishableBatch item in _perishablesList)
            {
                if (item.PerishableBatchID == id)
                {
                    item.Active = active;
                    updated = 1;
                    break;
                }
            }

            return updated;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Deactivates an existing PerishableBatch from the _perishablesList
        ///          where the PerishableBatchID matches
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivatePerishableBatch(int perishableBatchID)
        {
            int count = 0;

            for (int i = 0; i < _perishablesList.Count; i++)
            {
                if (_perishablesList[i].PerishableBatchID == perishableBatchID)
                {
                    if (_perishablesList[i].Active == true)
                    {
                        _perishablesList[i].Active = false;
                        count++;
                    }
                    break;
                }
            }

            return count;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Reactivates a deactivated PerishableBatch from the _perishablesList
        ///          where the PerishableBatchID matches
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivatePerishableBatch(int perishableBatchID)
        {
            int count = 0;

            for (int i = 0; i < _perishablesList.Count; i++)
            {
                if (_perishablesList[i].PerishableBatchID == perishableBatchID)
                {
                    if (_perishablesList[i].Active == false)
                    {
                        _perishablesList[i].Active = true;
                        count++;
                    }
                    break;
                }
            }

            return count;
        }
    }
}