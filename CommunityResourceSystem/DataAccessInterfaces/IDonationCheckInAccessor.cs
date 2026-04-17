using System;
using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterfaces
{
    public interface IDonationCheckInAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for inserting a DonationCheckIn record
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int InsertDonationCheckIn(string donationCheckInID, string donationID, string receivingUserID, 
            string itemID, int itemQuantity, string classification, decimal? temperature, 
            string storageStatus, string storageLocation, string notes);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for selecting a DonationCheckIn record by ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        DonationCheckIn SelectDonationCheckInByID(string donationCheckInID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for selecting all DonationCheckIn records
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<DonationCheckIn> SelectAllDonationCheckIns();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for selecting DonationCheckIn records by Donation ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<DonationCheckIn> SelectDonationCheckInsByDonationID(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for updating a DonationCheckIn record (error fixing)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int UpdateDonationCheckIn(string donationCheckInID, string oldItemID, int oldItemQuantity, 
            string oldClassification, decimal? oldTemperature, string oldStorageStatus, 
            string oldStorageLocation, string oldNotes, string newItemID, int newItemQuantity, 
            string newClassification, decimal? newTemperature, string newStorageStatus, 
            string newStorageLocation, string newNotes);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for soft deleting a DonationCheckIn record (deactivating)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int SoftDeleteDonationCheckIn(string donationCheckInID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for updating storage status
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int UpdateDonationCheckInStatus(string donationCheckInID, string storageStatus);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for logging temperature
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int LogCheckInTemperature(string donationCheckInID, string userID, decimal temperature, decimal correctTemperature);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for adding check-in to inventory
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int AddCheckInToInventory(string donationCheckInID, string itemID, int itemQuantity, int? itemLocationID, string classification);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Interface for completing the donation check-in (temp log + status update + inventory)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool CompleteDonationCheckIn(string donationCheckInID, string userID, decimal temperature, 
            decimal correctTemperature, string storageStatus, int? itemLocationID);
    }
}