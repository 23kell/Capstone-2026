using DataDomain;
using System;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: Interface for DonationCheckIn Manager
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IDonationCheckInManager
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Add a new donation check-in record
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool AddDonationCheckIn(string donationCheckInID, string donationID, string receivingUserID,
            string itemID, int itemQuantity, string classification, decimal? temperature,
            string storageStatus, string storageLocation, string notes);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get a donation check-in by ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        DonationCheckIn GetDonationCheckInByID(string donationCheckInID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get all donation check-ins
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<DonationCheckIn> GetAllDonationCheckIns();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Get donation check-ins by donation ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<DonationCheckIn> GetDonationCheckInsByDonationID(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Update a donation check-in (for error fixing)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool UpdateDonationCheckIn(string donationCheckInID, string oldItemID, int oldItemQuantity,
            string oldClassification, decimal? oldTemperature, string oldStorageStatus,
            string oldStorageLocation, string oldNotes, string newItemID, int newItemQuantity,
            string newClassification, decimal? newTemperature, string newStorageStatus,
            string newStorageLocation, string newNotes);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Deactivate a donation check-in record (error fixing)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool DeactivateDonationCheckIn(string donationCheckInID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Update storage status
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool UpdateStorageStatus(string donationCheckInID, string storageStatus);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Log temperature for a check-in
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool LogTemperature(string donationCheckInID, string userID, decimal temperature, decimal correctTemperature);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Add check-in item to inventory
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool AddToInventory(string donationCheckInID, string itemID, int itemQuantity, int? itemLocationID, string classification);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Complete the donation check-in process (log temp + update status + add to inventory)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool CompleteDonationCheckIn(string donationCheckInID, string userID, decimal temperature,
            decimal correctTemperature, string storageStatus, int? itemLocationID);
    }
}