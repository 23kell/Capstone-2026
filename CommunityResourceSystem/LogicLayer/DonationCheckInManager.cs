using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: Manager for DonationCheckIn operations
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/14/2026
    /// What Was Changed: Updated CompleteDonationCheckIn to use ItemManager
    /// </summary>
    public class DonationCheckInManager : IDonationCheckInManager
    {
        private IDonationCheckInAccessor _checkInAccessor;
        private ItemManager _itemManager;

        public DonationCheckInManager()
        {
            _checkInAccessor = new DonationCheckInAccessor();
            _itemManager = new ItemManager();
        }

        public DonationCheckInManager(IDonationCheckInAccessor checkInAccessor)
        {
            _checkInAccessor = checkInAccessor;
            _itemManager = new ItemManager();
        }

        public DonationCheckInManager(IDonationCheckInAccessor checkInAccessor, ItemManager itemManager)
        {
            _checkInAccessor = checkInAccessor;
            _itemManager = itemManager;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Add a new donation check-in record
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool AddDonationCheckIn(string donationCheckInID, string donationID, string receivingUserID,
            string itemID, int itemQuantity, string classification, decimal? temperature,
            string storageStatus, string storageLocation, string notes)
        {
            bool result = false;
            try
            {
                result = (1 == _checkInAccessor.InsertDonationCheckIn(
                    donationCheckInID, donationID, receivingUserID,
                    itemID, itemQuantity, classification, temperature,
                    storageStatus, storageLocation, notes));
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding donation check-in: " + ex.Message, ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get a donation check-in by ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationCheckIn GetDonationCheckInByID(string donationCheckInID)
        {
            DonationCheckIn checkIn = null;
            try
            {
                checkIn = _checkInAccessor.SelectDonationCheckInByID(donationCheckInID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving donation check-in: " + ex.Message, ex);
            }
            return checkIn;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get all donation check-ins
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationCheckIn> GetAllDonationCheckIns()
        {
            List<DonationCheckIn> checkIns = null;
            try
            {
                checkIns = _checkInAccessor.SelectAllDonationCheckIns();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all donation check-ins: " + ex.Message, ex);
            }
            return checkIns;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get donation check-ins by donation ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationCheckIn> GetDonationCheckInsByDonationID(string donationID)
        {
            List<DonationCheckIn> checkIns = null;
            try
            {
                checkIns = _checkInAccessor.SelectDonationCheckInsByDonationID(donationID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving donation check-ins: " + ex.Message, ex);
            }
            return checkIns;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Update a donation check-in (for error fixing)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdateDonationCheckIn(string donationCheckInID, string oldItemID, int oldItemQuantity,
            string oldClassification, decimal? oldTemperature, string oldStorageStatus,
            string oldStorageLocation, string oldNotes, string newItemID, int newItemQuantity,
            string newClassification, decimal? newTemperature, string newStorageStatus,
            string newStorageLocation, string newNotes)
        {
            bool result = false;
            try
            {
                result = (1 == _checkInAccessor.UpdateDonationCheckIn(
                    donationCheckInID, oldItemID, oldItemQuantity,
                    oldClassification, oldTemperature, oldStorageStatus,
                    oldStorageLocation, oldNotes, newItemID, newItemQuantity,
                    newClassification, newTemperature, newStorageStatus,
                    newStorageLocation, newNotes));
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating donation check-in: " + ex.Message, ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Deactivate a donation check-in record (error fixing)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateDonationCheckIn(string donationCheckInID)
        {
            bool result = false;
            try
            {
                result = (1 == _checkInAccessor.SoftDeleteDonationCheckIn(donationCheckInID));
            }
            catch (Exception ex)
            {
                throw new Exception("Error deactivating donation check-in: " + ex.Message, ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Update storage status
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdateStorageStatus(string donationCheckInID, string storageStatus)
        {
            bool result = false;
            try
            {
                result = (1 == _checkInAccessor.UpdateDonationCheckInStatus(donationCheckInID, storageStatus));
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating storage status: " + ex.Message, ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Log temperature for a check-in
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool LogTemperature(string donationCheckInID, string userID, decimal temperature, decimal correctTemperature)
        {
            bool result = false;
            try
            {
                result = (1 == _checkInAccessor.LogCheckInTemperature(donationCheckInID, userID, temperature, correctTemperature));
            }
            catch (Exception ex)
            {
                throw new Exception("Error logging temperature: " + ex.Message, ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Add check-in item to inventory
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool AddToInventory(string donationCheckInID, string itemID, int itemQuantity, int? itemLocationID, string classification)
        {
            bool result = false;
            try
            {
                result = (1 == _checkInAccessor.AddCheckInToInventory(donationCheckInID, itemID, itemQuantity, itemLocationID, classification));
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding to inventory: " + ex.Message, ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Complete the donation check-in process (update status + add to inventory)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added StorageStatus update after inventory addition to prevent
        ///                   double-completion. Only processes Pending check-ins.
        /// </summary>
        public bool CompleteDonationCheckIn(string donationCheckInID, string userID, decimal temperature,
            decimal correctTemperature, string storageStatus, int? itemLocationID)
        {
            bool result = false;
            try
            {
                var checkIn = _checkInAccessor.SelectDonationCheckInByID(donationCheckInID);
                if (checkIn == null)
                {
                    return false;
                }

                // Prevent double-completion: only process Pending check-ins
                if (checkIn.StorageStatus != "Pending")
                {
                    return true; // Already completed — not an error, just skip
                }

                if (!string.IsNullOrEmpty(checkIn.ItemID))
                {
                    var existingItem = _itemManager.GetAllItems().FirstOrDefault(i => i.ItemID == checkIn.ItemID && i.IsActive);
                    if (existingItem != null)
                    {
                        var oldItem = new Item
                        {
                            ItemID = existingItem.ItemID,
                            ItemLocationID = existingItem.ItemLocationID,
                            Weight = existingItem.Weight,
                            IsFragile = existingItem.IsFragile,
                            ItemTypeID = existingItem.ItemTypeID,
                            AvgValue = existingItem.AvgValue,
                            QtyOnHand = existingItem.QtyOnHand,
                            QtyReserved = existingItem.QtyReserved
                        };
                        existingItem.QtyOnHand += checkIn.ItemQuantity;
                        existingItem.ItemLocationID = itemLocationID ?? existingItem.ItemLocationID;

                        result = _itemManager.UpdateItemByID(checkIn.ItemID, oldItem, existingItem);
                    }
                    else
                    {
                        // Item not found in inventory — still mark check-in as complete
                        result = true;
                    }
                }
                else
                {
                    // No ItemID on check-in — still mark as complete
                    result = true;
                }

                // Update the check-in record's storage status so it can't be double-completed
                if (result)
                {
                    try
                    {
                        _checkInAccessor.UpdateDonationCheckInStatus(donationCheckInID, storageStatus ?? "In Storage");
                    }
                    catch { /* Status update is best-effort; inventory was already updated */ }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error completing donation check-in: " + ex.Message, ex);
            }
            return result;
        }
    }
}