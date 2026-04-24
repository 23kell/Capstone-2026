using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Manage's the PerishableLocations for StorageLocations
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added implementation for ReactivatePerishableLocation and GetPerishableLocationVMbyID
    /// </summary>
    public class PerishableLocationManager : IPerishableLocationManager
    {
        IPerishableLocationDataAccess _perishableLocationDataAccess;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Default Constructor to initialize the data access layer
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationManager()
        {
            _perishableLocationDataAccess = new PerishableLocationDataAccess();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Used to pass in DataAccessFakes or any IPerishableLocationDataAccess
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationManager(IPerishableLocationDataAccess perishableLocationDataAccess)
        {
            _perishableLocationDataAccess = perishableLocationDataAccess;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Add a PerishableLocation to the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddPerishableLocation(PerishableLocation perishableLocation)
        {
            int newID = 0;

            if (perishableLocation == null)
            {
                throw new ArgumentNullException("PerishableLocation was null.");
            }

            try
            {
                newID = _perishableLocationDataAccess.InsertPerishableLocation(perishableLocation);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to create a Perishable Location.", ex);
            }

            return newID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-02
        /// Summary: Updated the PerishableLocation in the database with 
        /// the same ID as the inputed PerishableLocation
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-02
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditPerishableLocation(PerishableLocation perishableLocation)
        {
            bool wasEdited = false;

            if (perishableLocation == null)
            {
                throw new ArgumentNullException("PerishableLocation was null.");
            }

            try
            {
                wasEdited = (1 == _perishableLocationDataAccess.UpdatePerishableLocation(perishableLocation));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to edit the Perishable Location.", ex);
            }

            return wasEdited;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-03
        /// Summary: Deactivates the PerishableLocation with a matching ID
        /// returns true if successful false otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivatePerishableLocation(int perishableID)
        {
            bool wasDeactivated = false;

            try
            {
                wasDeactivated = (1 == _perishableLocationDataAccess.DeactivatePerishableLocation(perishableID));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate a Persishable Location.", ex);
            }

            return wasDeactivated;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Gets a list of all the PerishableLocations in the databse
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PerishableLocation> GetPerishableLocations()
        {
            List<PerishableLocation> resuts = new List<PerishableLocation>();

            try
            {
                resuts = _perishableLocationDataAccess.SelectPerishableLocations().Values.ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of PerishableLocations.", ex);
            }

            return resuts;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Gets a list of all PerishableLocations in the database
        /// Then tries to create PerishableLocationsVMs out of them to display
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PerishableLocationVM> GetPerishableLocationVMs()
        {
            List<PerishableLocationVM> results = new List<PerishableLocationVM>();
            PerishableLocationVM newVM = null;

            try
            {
                // Gather all components for the list of PerishableLocationVMs
                Dictionary<int,PerishableLocation> locations = _perishableLocationDataAccess.SelectPerishableLocations();
                Dictionary<int,PerishableBatch> batchs = _perishableLocationDataAccess.SelectPerishableLocationComponents();
                Dictionary<int,List<double>> tempLogs = _perishableLocationDataAccess.SelectPerishableLocationsTempLogs();

                foreach (var entry in locations)
                {
                    // Fills all properties a PerishableLocation has
                    newVM = new PerishableLocationVM()
                    { 
                        PerishableLocationID = entry.Value.PerishableLocationID,
                        PerishableLocationTypeID = entry.Value.PerishableLocationTypeID,
                        IsFull = entry.Value.IsFull,
                        MaxWeight = entry.Value.MaxWeight,
                        StorageSize = entry.Value.StorageSize,
                        Active = entry.Value.Active,
                    };

                    // Checks if there is a PerishableBatch with a matching PerishableLocationID
                    // Then sets all VM properties related to the PerishableBatch
                    if (batchs.ContainsKey(entry.Key))
                    { 
                        newVM.CurrentWeight = (decimal)(batchs[entry.Key].Weight * batchs[entry.Key].ItemCount);
                        newVM.PerishableItemTypeID = batchs[entry.Key].PerishableItemTypeID;
                        newVM.ItemCount = (int)batchs[entry.Key].ItemCount;
                        newVM.ExpirationDate = batchs[entry.Key].ExpirationDate;
                    }

                    // Checks if there is a List<double> with a matching PerishableLocationID key
                    if (tempLogs.ContainsKey(entry.Key))
                    {
                        newVM.TempLog = tempLogs[entry.Key];
                    }

                    results.Add(newVM);
                }

                results = results.OrderByDescending(location => location.Active).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of PerishableLocationVMs.", ex);
            }

            return results;
        }
        
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Gets a single PerishableLocationVM based on the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public PerishableLocationVM GetPerishableLocationVMbyID(int perishableLocationID)
        {
            PerishableLocationVM itemLocation = null;

            try
            {
                itemLocation = _perishableLocationDataAccess.SelectPerishableLocationVMbyID(perishableLocationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to get a perishable location by id.", ex);
            }

            return itemLocation;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Reactivates the PerishableLocation with a matching ID
        /// returns true if successful false otherwise
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivatePerishableLocation(int perishableLocationID)
        {
            bool wasReactivated = false;

            try
            {
                wasReactivated = (1 == _perishableLocationDataAccess.ReactivatePerishableLocation(perishableLocationID));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to reactivate an Item Location.", ex);
            }

            return wasReactivated;
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Logs a new temperature reading for the
        ///          PerishableLocation with a matching ID.
        ///          Returns true if successful, false otherwise.
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool AddTemperatureLog(int perishableLocationID, string userID, double temperature)
        {
            bool wasAdded = false;

            try
            {
                wasAdded = (1 == _perishableLocationDataAccess.InsertTemperatureLog(perishableLocationID, userID, temperature));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to log temperature for the perishable location.", ex);
            }

            return wasAdded;
        }
    }
}
