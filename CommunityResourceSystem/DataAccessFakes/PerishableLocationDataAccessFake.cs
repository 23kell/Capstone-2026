using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Holds Fake Data about PerishableLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added implementation for ReactivatePerishableLocation and GetPerishableLocationVMbyID
    /// </summary>
    public class PerishableLocationDataAccessFake : IPerishableLocationDataAccess
    {
        List<PerishableLocation> _perishableLocations;
        List<PerishableBatch> _perishableBatch;
        List<TempLog> _tempLogs;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Initialize private variables and fills them with sample data
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-09
        /// What Was Changed: Added _perishableBatch, and _tempLogs fakes
        /// </summary>
        public PerishableLocationDataAccessFake()
        {
            _perishableLocations = new List<PerishableLocation>();
            _perishableLocations.Add(new PerishableLocation()
            {
                PerishableLocationID = 1,
                PerishableLocationTypeID = "Perishable Type 1",
                IsFull = false,
                MaxWeight = 100,
                StorageSize = 100,
                Active = true,
            });
            _perishableLocations.Add(new PerishableLocation()
            {
                PerishableLocationID = 2,
                PerishableLocationTypeID = "Perishable Type 2",
                IsFull = false,
                MaxWeight = 100,
                StorageSize = 100,
                Active = true,
            });
            _perishableLocations.Add(new PerishableLocation()
            {
                PerishableLocationID = 3,
                PerishableLocationTypeID = "Perishable Type 2",
                IsFull = true,
                MaxWeight = 100,
                StorageSize = 100,
                Active = false,
            });

            _perishableBatch = new List<PerishableBatch>();
            _perishableBatch.Add(new PerishableBatch()
            {
                PerishableItemTypeID = "Perishable Item Type 1",
                PerishableLocationID = 1,
                ItemCount = 10,
                ExpirationDate = DateTime.Parse("2026-02-09"),
                Weight = 5,
            });
            _perishableBatch.Add(new PerishableBatch()
            {
                PerishableItemTypeID = "Perishable Item Type 2",
                PerishableLocationID = 2,
                ItemCount = 10,
                ExpirationDate = DateTime.Parse("2024-06-03"),
                Weight = 5,
            });

            _tempLogs = new List<TempLog>();
            _tempLogs.Add(new TempLog()
            {
                PerishableLocationID = 1,
                Temperature = 40,
            });
            _tempLogs.Add(new TempLog()
            {
                PerishableLocationID = 1,
                Temperature = 48,
            });
            _tempLogs.Add(new TempLog()
            {
                PerishableLocationID = 1,
                Temperature = 42,
            });
            _tempLogs.Add(new TempLog()
            {
                PerishableLocationID = 2,
                Temperature = 30,
            });
            _tempLogs.Add(new TempLog()
            {
                PerishableLocationID = 3,
                Temperature = 0,
            });
            _tempLogs.Add(new TempLog()
            {
                PerishableLocationID = 3,
                Temperature = 2,
            });
            _tempLogs.Add(new TempLog()
            {
                PerishableLocationID = 3,
                Temperature = -2,
            });
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Inserts an PerishableLocation into the _perishableLocations list
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertPerishableLocation(PerishableLocation perishableLocation)
        {
            int count = 0;

            string[] validTypeIDs = { "Perishable Type 1", "Perishable Type 2", "Perishable Type 3" };

            if (!validTypeIDs.Contains(perishableLocation.PerishableLocationTypeID))
            {
                throw new Exception("Invalid PerishableLocationTypeID");
            }
            if (perishableLocation.MaxWeight < -9999999.99m || perishableLocation.MaxWeight > 9999999.99m)
            {
                throw new Exception("Invalid MaxWeight");
            }
            if (perishableLocation.StorageSize < -9999999.99m || perishableLocation.StorageSize > 9999999.99m)
            {
                throw new Exception("Invalid StorageSize");
            }

            _perishableLocations.Add(perishableLocation);
            count = _perishableLocations.Count;

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-02
        /// Summary: Updates the PerishableLocation
        /// _perishableLocations with the same PerishableLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-03
        /// What Was Changed: Sets the active field
        /// </summary>
        public int UpdatePerishableLocation(PerishableLocation perishableLocation)
        {
            int count = 0;

            string[] validTypeIDs = { "Perishable Type 1", "Perishable Type 2", "Perishable Type 3" };

            if (!validTypeIDs.Contains(perishableLocation.PerishableLocationTypeID))
            {
                throw new Exception("Invalid PerishableLocationTypeID");
            }
            if (perishableLocation.MaxWeight < -9999999.99m || perishableLocation.MaxWeight > 9999999.99m)
            {
                throw new Exception("Invalid MaxWeight");
            }
            if (perishableLocation.StorageSize < -9999999.99m || perishableLocation.StorageSize > 9999999.99m)
            {
                throw new Exception("Invalid StorageSize");
            }

            foreach (var location in _perishableLocations)
            {
                if (location.PerishableLocationID == perishableLocation.PerishableLocationID)
                {
                    location.PerishableLocationTypeID = perishableLocation.PerishableLocationTypeID;
                    location.IsFull = perishableLocation.IsFull;
                    location.StorageSize = perishableLocation.StorageSize;
                    location.MaxWeight = perishableLocation.MaxWeight;
                    location.Active = perishableLocation.Active;

                    count = 1;
                    break;
                }
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-03
        /// Summary: Sets the Active field to false for the 
        /// PerishableLocation with a matching PerishableLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivatePerishableLocation(int perishableLocationID)
        {
            int count = 0;

            foreach (var location in _perishableLocations)
            {
                if (location.PerishableLocationID == perishableLocationID)
                {
                    count = 1;
                    location.Active = false;
                    break;
                }
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns all PerishableLocations from _perishableLocations
        /// with the key being the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, PerishableLocation> SelectPerishableLocations()
        {
            Dictionary<int, PerishableLocation> results = new Dictionary<int, PerishableLocation>();

            results = _perishableLocations.ToDictionary(location => location.PerishableLocationID, location => location);

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns the PerishableBatch from _perishableBatch
        /// with the PerishableLocationID as the key
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, PerishableBatch> SelectPerishableLocationComponents()
        {
            Dictionary<int, PerishableBatch> results = new Dictionary<int, PerishableBatch>();

            results = _perishableBatch.ToDictionary(batch => batch.PerishableLocationID, batch => batch);

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns the TempLog Temperatures in a list of doubles as the value,
        /// and the key is the PerishableLocationID
        /// with the PerishableLocationID as the key
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, List<double>> SelectPerishableLocationsTempLogs()
        {
            Dictionary<int, List<double>> results = new Dictionary<int, List<double>>();

            foreach (var log in _tempLogs)
            {
                if (!results.ContainsKey(log.PerishableLocationID))
                {
                    results.Add(log.PerishableLocationID, new List<double>());
                }
                results[log.PerishableLocationID].Add(Convert.ToDouble(log.Temperature));
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Returns the PerishableLocationVM where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationVM SelectPerishableLocationVMbyID(int perishableLocationID)
        {
            PerishableLocation storageLocation = _perishableLocations.Where(l => l.PerishableLocationID == perishableLocationID)
                                                                     .FirstOrDefault();
            PerishableBatch batch = _perishableBatch.Where(i => i.PerishableLocationID == perishableLocationID)
                                                    .FirstOrDefault();

            PerishableLocationVM result = new PerishableLocationVM()
            {
                PerishableLocationID = perishableLocationID,
                PerishableLocationTypeID = storageLocation.PerishableLocationTypeID,
                IsFull = storageLocation.IsFull,
                MaxWeight = storageLocation.MaxWeight,
                StorageSize = storageLocation.StorageSize,
                Active = storageLocation.Active,
                CurrentWeight = (decimal)(batch.Weight * batch.ItemCount),
                PerishableItemTypeID = batch.PerishableItemTypeID,
                ItemCount = (int)batch.ItemCount,
                ExpirationDate = batch.ExpirationDate,
            };

            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Reactivate the ItemLocation where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivatePerishableLocation(int perishableLocationID)
        {
            int count = 0;

            foreach (var location in _perishableLocations)
            {
                if (location.PerishableLocationID == perishableLocationID)
                {
                    count = 1;
                    location.Active = true;
                    break;
                }
            }

            return count;
        }


        /// <summary>
        /// Creator: Camren Munn
        /// Created: 04/24/2026
        /// Summary: Fake implementation of InsertTemperatureLog
        ///          for unit testing purposes
        /// Last Updated By: Camren Munn
        /// Last Updated 04/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertTemperatureLog(int perishableLocationID, string userID, double temperature)
        {
            int count = 0;

            // Simulate a failed insert if any required value is missing
            if (perishableLocationID == 0 || string.IsNullOrWhiteSpace(userID))
            {
                return count;
            }

            count = 1;
            return count;
        }
    }
}
