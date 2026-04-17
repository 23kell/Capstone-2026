
using DataDomain;
using DataAccessInterfaces;
using LogicLayerInterfaces;
using System.Text;
using System.Linq;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: Manages donation operations including creation, approval, and retrieval.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/14/2026
    /// What Was Changed: Auto-add approved donation items to accepted items list
    /// </summary>
    public class DonationManager : IDonationManager
    {
        private readonly IDonationAccessor _accessor;
        private readonly INotificationManager _notificationManager;
        private readonly IDonationNotificationService _donationNotificationService;
        private readonly ItemManager _itemManager;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor for DonationManager with dependency injection.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/14/2026
        /// What Was Changed: Added ItemManager for auto-adding accepted items
        /// </summary>
        /// <param name="accessor">The donation data accessor</param>
        /// <param name="notificationManager">The notification manager</param>
        /// <param name="donationNotificationService">The donation notification service</param>
        public DonationManager(IDonationAccessor accessor, INotificationManager notificationManager, IDonationNotificationService donationNotificationService = null)
        {
            _accessor = accessor;
            _notificationManager = notificationManager;
            _donationNotificationService = donationNotificationService ?? new DonationNotificationService();
            _itemManager = new ItemManager();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Parameterless constructor for DonationManager. Instantiates default accessors.
        /// </summary>
        public DonationManager()
        {
            _accessor = new DataAccessLayer.DonationAccessor();
            _notificationManager = new LogicLayer.NotificationManager();
            _donationNotificationService = new LogicLayer.DonationNotificationService();
            _itemManager = new ItemManager();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Adds a new donation to the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        
    /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="description">The donation description</param>
        /// <param name="DonationDate">The donation date</param>
        /// <param name="providerID">The provider ID</param>
        /// <param name="handoffType">The handoff type</param>
        /// <returns>The ID of the new donation</returns>
        public string AddDonation(string userId,string Email, string description, DateTime DonationDate, string providerID, string handoffType)
        {
            try
            {
                return _accessor.InsertDonationByUserID(userId,Email ,description, DonationDate, providerID, handoffType);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Adds a new donation with email parameter.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="Email">The user email</param>
        /// <param name="description">The donation description</param>
        /// <param name="DonationDate">The donation date</param>
        /// <param name="providerID">The provider ID</param>
        /// <param name="handoffType">The handoff type</param>
        /// <returns>The ID of the new donation</returns>
        public string AddDonationV2(string userId, string Email, string description, DateTime DonationDate, string providerID, string handoffType)
        {
            try
            {
                return _accessor.InsertDonationByUserID(userId, Email, description, DonationDate, providerID, handoffType);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Adds a new donation line to the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        
    /// </summary>
        /// <param name="donationLine">The donation line to add</param>
        /// <returns>The ID of the new donation line</returns>
        public int AddDonationLine(DonationLine donationLine)
        {
            try
            {
                return _accessor.InsertDonationByUserIDLine(donationLine);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add donation line.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all donations for a specific user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        
    /// </summary>
        /// <param name="userID">The user ID to retrieve donations for</param>
        /// <returns>A list of donations made by the specified user</returns>
        public List<Donation> GetDonationsByUser(string userID)
        {
            try
            {
                return _accessor.SelectDonationsByUserID(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve user donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all donations from the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        
    /// </summary>
        /// <returns>A list of all donations in the system</returns>
        public List<Donation> GetAllDonations()
        {
            try
            {
                return _accessor.SelectAllDonations();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve all donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves a specific donation by its ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to retrieve</param>
        /// <returns>The donation object with details, or null if not found</returns>
        public Donation? GetDonationByDonationID(string donationID)
        {
            try
            {
                return _accessor.SelectDonationByDonationID(donationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all donation lines for a specific donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        
    /// </summary>
        /// <param name="DonationID">The ID of the donation to retrieve lines for</param>
        /// <returns>A list of donation lines for the specified donation</returns>
        public List<DonationLine> GetDonationLines(string DonationID)
        {
            try
            {
                return _accessor.SelectDonationLinesByDonationID(DonationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve donation lines.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Edits an existing donation's information.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Added notification for paused/rescheduled donations
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to edit</param>
        /// <param name="Email">The updated email for the donation</param>
        /// <param name="userID">The ID of the user making the edit</param>
        /// <param name="oldDescription">The current description of the donation</param>
        /// <param name="newDescription">The new description for the donation</param>
        /// <returns>True if the donation was edited successfully</returns>
        public bool EditDonation(string donationID, string Email, string userID, string oldDescription, string newDescription)
        {
            try
            {
                // Get the donation details before editing to check status
                var donation = _accessor.SelectDonationByDonationID(donationID);
                
                bool success = _accessor.UpdateDonation(donationID, Email, userID, oldDescription, newDescription) > 0;
                
                // If edit was successful and donation was paused or pending (rescheduled), send notification to managers
                if (success && donation != null)
                {
                    if (donation.Status == "Paused" || donation.Status == "Pending")
                    {
                        // Send re-approval notification to managers
                        _notificationManager.CreateReApprovalNotification(donationID);
                    }
                }
                
                return success;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not edit donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Edits an existing donation line's information.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="oldLine">The current donation line</param>
        /// <param name="newLine">The updated donation line</param>
        /// <returns>True if the donation line was edited successfully</returns>
        public bool EditDonationLine(DonationLine oldLine, DonationLine newLine)
        {
            try
            {
                return _accessor.UpdateDonationLine(oldLine, newLine) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not edit donation line.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Approves a donation and notifies the user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to approve</param>
        /// <returns>True if the donation was successfully approved</returns>
        public bool ApproveDonation(string donationID)
        {
            try
            {
                // Get donation details before status change for notification
                var donation = GetDonationByDonationID(donationID);
                string oldStatus = donation?.Status ?? "Unknown";
                
                // Update donation status to Approved
                bool success = _accessor.UpdateDonationStatus(donationID, "Approved") > 0;

                // Auto-add donation items to accepted items list
                if (success)
                {
                    try
                    {
                        var donationLines = GetDonationLines(donationID);
                        if (donationLines != null && donationLines.Any())
                        {
                            var allItems = _itemManager.GetAllItems();

                            foreach (var line in donationLines)
                            {
                                // Determine the ID to use: use ItemID if available, else fallback to LineDescription
                                string effectiveItemID = !string.IsNullOrEmpty(line.ItemID) ? line.ItemID : line.LineDescription;
                                
                                if (string.IsNullOrEmpty(effectiveItemID)) continue; // Skip if both are null

                                var existingItem = allItems.FirstOrDefault(i => i.ItemID == effectiveItemID && i.IsActive);
                                if (existingItem == null)
                                {
                                    var newItem = new Item
                                    {
                                        ItemID = effectiveItemID,
                                        ItemLocationID = 1,
                                        ItemTypeID = "General",
                                        QtyOnHand = 0,
                                        QtyReserved = 0,
                                        IsActive = true,
                                        Weight = 0,
                                        IsFragile = false,
                                        AvgValue = 0
                                    };
                                    _itemManager.AddNewItem(newItem);
                                }
                            }
                        }
                    }
                    catch (Exception autoAddEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to auto-add accepted items: {autoAddEx.Message}");;
                    }
                }

                // Create approval notification for the user with enhanced real-time alerts
                if (success)
                {
                    if (donation != null && !string.IsNullOrEmpty(donation.UserID))
                    {
                        // Use the enhanced donation notification service for real-time alerts
                        try
                        {
                            var notificationResult = _donationNotificationService.CreateDonationStatusNotification(donationID, "Approved", oldStatus);
                            if (notificationResult.Success && notificationResult.RealTimeAlertSent)
                            {
                                System.Diagnostics.Debug.WriteLine($"Real-time alert sent for donation approval: {donationID}");
                            }
                        }
                        catch (Exception notificationEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to send enhanced approval notification: {notificationEx.Message}");
                            // Fallback to legacy notification
                            try
                            {
                                _notificationManager.CreateDonationApprovalNotification(donationID);
                            }
                            catch (Exception legacyEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"Failed to send legacy approval notification: {legacyEx.Message}");
                            }
                        }

                        // Send handoff notification (don't fail if this fails)
                        try
                        {
                            if (donation.HandoffType == "Pick-up" || donation.HandoffType == "Pickup")
                            {
                                _notificationManager.CreatePickUpConfirmationNotification(donationID);
                            }
                            else
                            {
                                _notificationManager.CreateDeliveryReminderNotification(donationID);
                            }
                        }
                        catch (Exception handoffNotificationEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to send handoff notification: {handoffNotificationEx.Message}");
                        }

                        // Create and save donation receipt for approved donation
                        try
                        {
                            var receiptResult = GenerateAndSendDonationReceiptForStatus(donationID, "Approved");
                            if (receiptResult.Success)
                            {
                                System.Diagnostics.Debug.WriteLine($"Donation receipt created and sent for approved donation {donationID}");
                                System.Diagnostics.Debug.WriteLine($"Receipt ID: {receiptResult.ReceiptID}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"Failed to create receipt for approved donation: {receiptResult.Message}");
                            }
                        }
                        catch (Exception receiptEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to create donation receipt: {receiptEx.Message}");
                        }

                        // Schedule drop-off time (don't fail if this fails)
                        try
                        {
                            var dropOffTimeManager = new DonationDropOffTimeManager();
                            var dropOffTime = new DonationDropOffTime()
                            {
                                DropOffTimeID = "DOT-" + Guid.NewGuid().ToString(),
                                UserID = donation.UserID,
                                DonationID = donationID,
                                DropOffDate = DateTime.Today.AddDays(1),
                                DropOffStartTime = new TimeSpan(9, 0, 0),
                                DropOffEndTime = new TimeSpan(11, 0, 0),
                                Status = "Booked",
                                Notes = "Approved donation handoff scheduled."
                            };

                            dropOffTimeManager.AddDropOffTime(dropOffTime);
                        }
                        catch (Exception scheduleEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to schedule drop-off time: {scheduleEx.Message}");
                        }
                    }
                }

                return success;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not approve donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Declines a donation and notifies the user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to decline</param>
        /// <returns>True if the donation was successfully declined</returns>
        public bool DeclineDonation(string donationID)
        {
            try
            {
                // Get donation details before status change for notification
                var donation = GetDonationByDonationID(donationID);
                string oldStatus = donation?.Status ?? "Unknown";
                
                // Update donation status to Declined
                bool success = _accessor.UpdateDonationStatus(donationID, "Declined") > 0;
                
                // Create decline notification for the user with enhanced real-time alerts
                if (success)
                {
                    try
                    {
                        // Use the enhanced donation notification service for real-time alerts
                        var notificationResult = _donationNotificationService.CreateDonationStatusNotification(donationID, "Declined", oldStatus);
                        if (notificationResult.Success && notificationResult.RealTimeAlertSent)
                        {
                            System.Diagnostics.Debug.WriteLine($"Real-time alert sent for donation decline: {donationID}");
                        }
                    }
                    catch (Exception notificationEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to send enhanced decline notification: {notificationEx.Message}");
                        // Fallback to legacy notification
                        try
                        {
                            _notificationManager.CreateDonationDeclineNotification(donationID);
                        }
                        catch (Exception legacyEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to send legacy decline notification: {legacyEx.Message}");
                        }
                    }
                }
                
                return success;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not decline donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Removes a donation from the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to remove</param>
        /// <returns>True if the donation was successfully removed</returns>
        public bool RemoveDonation(string donationID)
        {
            try
            {
                // Note: might need to delete lines first if no cascade delete
                _accessor.DeleteDonationLines(donationID);
                bool success = _accessor.DeleteDonation(donationID) > 0;
                
                // Create cancellation notification for successful donation removal
                if (success)
                {
                    try
                    {
                        _notificationManager.CreateCancellationNotification(donationID);
                    }
                    catch (Exception notificationEx)
                    {
                        // Log notification error but don't fail the deletion
                        System.Diagnostics.Debug.WriteLine($"Failed to create donation cancellation notification: {notificationEx.Message}");
                    }
                }
                
                return success;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not delete donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Deletes a donation line.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationLineID">The ID of the donation line to delete</param>
        /// <returns>True if the donation line was successfully deleted</returns>
        public bool DeleteDonationLine(int donationLineID)
        {
            try
            {
                return _accessor.DeleteDonationLine(donationLineID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not delete donation line.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/17/2026
        /// Summary: Completes a donation when it has been delivered or picked up.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to complete</param>
        /// <returns>True if the donation was successfully completed</returns>
        public bool CompleteDonation(string donationID)
        {
            try
            {
                // Get donation details before status change for notification
                var donation = GetDonationByDonationID(donationID);
                string oldStatus = donation?.Status ?? "Unknown";
                
                bool success = _accessor.UpdateDonationStatus(donationID, "Completed") > 0;
                
                // For "Area of Greatest Need" donations, add items to inventory on completion
                if (success && donation != null && donation.ProviderID == "47474747-4747-4747-4747-474747474747")
                {
                    try
                    {
                        var donationLines = GetDonationLines(donationID);
                        if (donationLines != null && donationLines.Any())
                        {
                            var allItems = _itemManager.GetAllItems();

                            foreach (var line in donationLines)
                            {
                                var existingItem = allItems.FirstOrDefault(i => i.ItemID == line.LineDescription && i.IsActive);
                                if (existingItem != null)
                                {
                                    // Update quantity - add line quantity to existing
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
                                    existingItem.QtyOnHand += line.ItemQuantity;
                                    _itemManager.UpdateItemByID(line.LineDescription, oldItem, existingItem);

                                    try
                                    {
                                        var receivingRecordManager = new ReceivingRecordManager();
                                        receivingRecordManager.AddReceivingRecord(
                                            null,
                                            existingItem.ItemID,
                                            donation.UserID,
                                            donation.UserID,
                                            DateTime.Now,
                                            "Donation Received: Area of Greatest Need",
                                            "Each",
                                            "Donation"
                                        );
                                    }
                                    catch (Exception rrEx)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"Failed to add receiving record for inventory update: {rrEx.Message}");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception inventoryEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to add items to inventory: {inventoryEx.Message}");
                    }
                }

                if (success)
                {
                    // Use the enhanced donation notification service for fulfillment notification with real-time alerts
                    try
                    {
                        var notificationResult = _donationNotificationService.CreateDonationFulfillmentNotification(donationID);
                        if (notificationResult.Success && notificationResult.RealTimeAlertSent)
                        {
                            System.Diagnostics.Debug.WriteLine($"Real-time alert sent for donation fulfillment: {donationID}");
                        }
                    }
                    catch (Exception notificationEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to send enhanced fulfillment notification: {notificationEx.Message}");
                        // Fallback to legacy notification
                        try
                        {
                            _notificationManager.CreateCompletionNotification(donationID);
                        }
                        catch (Exception legacyEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to send legacy completion notification: {legacyEx.Message}");
                        }
                    }
                    
                    // Create and save donation receipt for completed donation
                    try
                    {
                        var receiptResult = GenerateAndSendDonationReceiptForStatus(donationID, "Completed");
                        if (receiptResult.Success)
                        {
                            System.Diagnostics.Debug.WriteLine($"Donation receipt created and sent for completed donation {donationID}");
                            System.Diagnostics.Debug.WriteLine($"Receipt ID: {receiptResult.ReceiptID}");
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to create receipt for completed donation: {receiptResult.Message}");
                        }
                    }
                    catch (Exception receiptEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to create donation receipt: {receiptEx.Message}");
                    }
                }
                return success;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not complete donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets all pending donations that need manager approval.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <returns>A list of all pending donations awaiting approval</returns>
        public List<Donation> GetPendingDonations()
        {
            try
            {
                return _accessor.SelectDonationsByStatus("Pending");
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve pending donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets donations by status for filtering and management.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="status">The status to filter donations by (Pending, Approved, Declined, Completed)</param>
        /// <returns>A list of donations with the specified status</returns>
        public List<Donation> GetDonationsByStatus(string status)
        {
            try
            {
                return _accessor.SelectDonationsByStatus(status);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Could not retrieve donations by status '{status}'.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets detailed donation information including lines for review.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to get details for</param>
        /// <returns>A detailed donation object with all associated lines</returns>
        public DonationDetail GetDonationDetail(string donationID)
        {
            try
            {
                var donation = _accessor.SelectDonationByDonationID(donationID);
                if (donation == null)
                {
                    return null;
                }

                var donationLines = _accessor.SelectDonationLinesByDonationID(donationID);
                
                // Calculate additional details for management review
                var totalValue = donationLines.Sum(l => l.ItemQuantity * 10); // Estimated value
                var totalItemCount = donationLines.Sum(l => l.ItemQuantity);
                var hasPerishableItems = donationLines.Any(l => l.Perishable);
                var daysSinceCreated = (DateTime.Now - donation.DonationDate).Days;
                
                // Determine urgency level
                string urgencyLevel = "Low";
                if (daysSinceCreated > 7 || hasPerishableItems)
                {
                    urgencyLevel = "High";
                }
                else if (daysSinceCreated > 3)
                {
                    urgencyLevel = "Medium";
                }

                return new DonationDetail
                {
                    Donation = donation,
                    DonationLines = donationLines,
                    UserInfo = $"{donation.GivenName} {donation.FamilyName} ({donation.UserID})",
                    ProviderInfo = donation.HandoffType == "Pickup" ? "Customer Pickup" : "Drop-off Location",
                    TotalValue = totalValue,
                    TotalItemCount = totalItemCount,
                    HasPerishableItems = hasPerishableItems,
                    DaysSinceCreated = daysSinceCreated,
                    UrgencyLevel = urgencyLevel
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Could not retrieve donation details for ID '{donationID}'.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Approves multiple donations in batch for efficiency.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationIDs">List of donation IDs to approve</param>
        /// <returns>Dictionary mapping donation IDs to approval results</returns>
        public Dictionary<string, bool> ApproveMultipleDonations(List<string> donationIDs)
        {
            var results = new Dictionary<string, bool>();
            
            try
            {
                foreach (var donationID in donationIDs)
                {
                    try
                    {
                        bool success = ApproveDonation(donationID);
                        results[donationID] = success;
                    }
                    catch (Exception ex)
                    {
                        results[donationID] = false;
                        System.Diagnostics.Debug.WriteLine($"Failed to approve donation {donationID}: {ex.Message}");
                    }
                }
                
                return results;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not approve multiple donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Retrieves aggregated donation stats for a user by ID and email.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to get stats for</param>
        /// <param name="Email">The email of the user to get stats for</param>
        /// <returns>User donation statistics object with aggregated information</returns>
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Removes (deactivates) a donation line from the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationLineID">The ID of the donation line to delete</param>
        /// <returns>True if the donation line was successfully deleted</returns>
        public bool RemoveDonationLine(int donationLineID)
        {
            try
            {
                return _accessor.DeleteDonationLine(donationLineID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not delete donation line.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves aggregated donation stats for a user by ID and email.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to get stats for</param>
        /// <param name="Email">The email of the user to get stats for</param>
        /// <returns>User donation statistics object with aggregated information</returns>
        public UserDonationStats GetUserDonationStats(string userID, string Email)
        {
            try
            {
                return _accessor.SelectAggregatedDonationValueByUserID(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get donation stats.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all donations for a specific user by user ID and email.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        
    /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <param name="Email">The email of the user to get donations for</param>
        /// <returns>A list of donations made by the specified user</returns>
        public List<Donation> GetDonationsByUser(string userID, string Email)
        {
            try
            {
                return _accessor.SelectDonationsByUserID(userID, Email);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve user donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Reschedules a donation to a new date with validation and audit trail.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to reschedule</param>
        /// <param name="userID">The ID of the user requesting the reschedule</param>
        /// <param name="newDonationDate">The new scheduled date for the donation</param>
        /// <param name="reason">Optional reason for rescheduling</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult RescheduleDonation(string donationID, string userID, DateTime newDonationDate, string? reason = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(donationID))
                {
                    return DonationOperationResult.Failed("Donation ID is required");
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    return DonationOperationResult.Failed("User ID is required");
                }

                if (newDonationDate < DateTime.Today)
                {
                    return DonationOperationResult.Failed("Cannot reschedule to a past date");
                }

                var result = _accessor.RescheduleDonation(donationID, userID, newDonationDate, reason);
                
                // TODO: Add notification when generic SendNotification method is available
                // For now, the operation completes without notification

                return result;
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Error rescheduling donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Pauses a donation by changing status to 'Paused'.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to pause</param>
        /// <param name="userID">The ID of the user requesting the pause</param>
        /// <param name="reason">Optional reason for pausing</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult PauseDonation(string donationID, string userID, string? reason = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(donationID))
                {
                    return DonationOperationResult.Failed("Donation ID is required");
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    return DonationOperationResult.Failed("User ID is required");
                }

                var result = _accessor.PauseDonation(donationID, userID, reason);
                
                // TODO: Add notification when generic SendNotification method is available
                // For now, the operation completes without notification

                return result;
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Error pausing donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Resumes a paused donation by changing status back to 'Pending'.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to resume</param>
        /// <param name="userID">The ID of the user requesting the resume</param>
        /// <param name="reason">Optional reason for resuming</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult ResumeDonation(string donationID, string userID, string? reason = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(donationID))
                {
                    return DonationOperationResult.Failed("Donation ID is required");
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    return DonationOperationResult.Failed("User ID is required");
                }

                var result = _accessor.ResumeDonation(donationID, userID, reason);
                
                // TODO: Add notification when generic SendNotification method is available
                // For now, the operation completes without notification

                return result;
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Error resuming donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Gets donations that can be rescheduled (Pending/Approved status and future dates).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <returns>A list of reschedulable donations for the specified user</returns>
        public List<Donation> GetReschedulableDonationsByUser(string userID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userID))
                {
                    return new List<Donation>();
                }

                return _accessor.SelectReschedulableDonationsByUser(userID);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve reschedulable donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Gets paused donations for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to get paused donations for</param>
        /// <returns>A list of paused donations for the specified user</returns>
        public List<Donation> GetPausedDonationsByUser(string userID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userID))
                {
                    return new List<Donation>();
                }

                return _accessor.SelectPausedDonationsByUser(userID);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve paused donations.", ex);
            }
        }

        // Receipt-related methods for UC-DON-19

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Automatically generates and sends a donation receipt when a donation is completed.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the completed donation</param>
        /// <returns>Result object with success status and receipt ID</returns>
        public ReceiptOperationResult GenerateAndSendDonationReceipt(string donationID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(donationID))
                {
                    return ReceiptOperationResult.Failed("Donation ID is required");
                }

                // Get donation details to verify it's completed and get user information
                var donation = _accessor.SelectDonationByDonationID(donationID);
                if (donation == null)
                {
                    return ReceiptOperationResult.Failed("Donation not found");
                }

                if (donation.Status != "Completed")
                {
                    return ReceiptOperationResult.Failed("Donation must be completed to generate receipt");
                }

                // Generate receipt content
                var receiptContent = GenerateReceiptContent(donation);

                // Determine delivery method based on user preferences (default to email)
                var deliveryMethod = DetermineDeliveryMethod(donation);

                // Create the receipt using the accessor
                var result = _accessor.CreateDonationReceipt(
                    donationID, 
                    ReceiptType.Digital, 
                    deliveryMethod, 
                    receiptContent
                );

                if (result.Success && !string.IsNullOrEmpty(result.ReceiptID))
                {
                    // Create notification for the user
                    _notificationManager.CreateDonationReceiptNotification(result.ReceiptID!);
                    
                    // Attempt to deliver the receipt
                    DeliverReceipt(result.ReceiptID!);
                }

                return result;
            }
            catch (Exception ex)
            {
                return ReceiptOperationResult.Failed($"Error generating receipt: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/14/2026
        /// Summary: Generates and sends donation receipt for approved or completed donations.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/14/2026
        /// What Was Changed: Initial Creation - Receipt generation for approved/completed donations
        /// </summary>
        /// <param name="donationID">The ID of the donation</param>
        /// <param name="status">The current status of the donation ("Approved" or "Completed")</param>
        /// <returns>Result object with success status and receipt ID</returns>
        public ReceiptOperationResult GenerateAndSendDonationReceiptForStatus(string donationID, string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(donationID))
                {
                    return ReceiptOperationResult.Failed("Donation ID is required");
                }

                // Get donation details
                var donation = _accessor.SelectDonationByDonationID(donationID);
                if (donation == null)
                {
                    return ReceiptOperationResult.Failed("Donation not found");
                }

                // Verify donation status matches expected status
                if (donation.Status != status)
                {
                    return ReceiptOperationResult.Failed($"Donation status is '{donation.Status}', expected '{status}'");
                }

                // Generate receipt content
                var receiptContent = GenerateReceiptContent(donation, status);

                // Determine delivery method based on user preferences (default to email)
                var deliveryMethod = DetermineDeliveryMethod(donation);

                // Create the receipt using the accessor
                var result = _accessor.CreateDonationReceipt(
                    donationID, 
                    ReceiptType.Digital, 
                    deliveryMethod, 
                    receiptContent
                );

                if (result.Success && !string.IsNullOrEmpty(result.ReceiptID))
                {
                    // Create notification for the user
                    _notificationManager.CreateDonationReceiptNotification(result.ReceiptID!);
                    
                    // Attempt to deliver the receipt
                    DeliverReceipt(result.ReceiptID!);
                }

                return result;
            }
            catch (Exception ex)
            {
                return ReceiptOperationResult.Failed($"Error generating receipt for {status} donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/14/2026
        /// Summary: Generates receipt content with status-specific information.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/14/2026
        /// What Was Changed: Initial Creation - Status-specific receipt content
        /// </summary>
        /// <param name="donation">The donation to generate content for</param>
        /// <param name="status">The current status of the donation</param>
        /// <returns>Formatted receipt content</returns>
        private string GenerateReceiptContent(Donation donation, string status)
        {
            var content = new System.Text.StringBuilder();
            content.AppendLine("DONATION RECEIPT");
            content.AppendLine("==================");
            content.AppendLine($"Receipt ID: RCPT_{donation.DonationID}_{DateTime.Now:yyyyMMddHHmmss}");
            content.AppendLine($"Donation ID: {donation.DonationID}");
            content.AppendLine($"Date: {DateTime.Now:MM/dd/yyyy}");
            content.AppendLine($"Donor: {donation.GivenName} {donation.FamilyName}");
            content.AppendLine($"Email: {donation.Email}");
            content.AppendLine($"Status: {status}");
            content.AppendLine($"Donation Date: {donation.DonationDate:MM/dd/yyyy}");
            content.AppendLine($"Handoff Type: {donation.HandoffType}");
            
            if (!string.IsNullOrEmpty(donation.DonationDescription))
            {
                content.AppendLine($"Description: {donation.DonationDescription}");
            }

            if (!string.IsNullOrEmpty(donation.Notes))
            {
                content.AppendLine($"Notes: {donation.Notes}");
            }

            content.AppendLine("==================");
            
            // Status-specific message
            if (status == "Approved")
            {
                content.AppendLine("Your donation has been APPROVED!");
                content.AppendLine("Thank you for your generous donation!");
                content.AppendLine("This receipt confirms your donation has been approved and is being processed.");
            }
            else if (status == "Completed")
            {
                content.AppendLine("Your donation has been COMPLETED!");
                content.AppendLine("Thank you for your generous donation!");
                content.AppendLine("This receipt confirms your donation has been successfully completed.");
            }
            
            return content.ToString();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Processes pending receipts for automated delivery.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <returns>Number of receipts processed</returns>
        public int ProcessPendingReceipts()
        {
            try
            {
                var pendingReceipts = _accessor.GetPendingReceipts();
                int processedCount = 0;

                foreach (var receipt in pendingReceipts)
                {
                    try
                    {
                        DeliverReceipt(receipt.ReceiptID);
                        processedCount++;
                    }
                    catch (Exception ex)
                    {
                        // Log error but continue processing other receipts
                        _accessor.UpdateReceiptDeliveryStatus(
                            receipt.ReceiptID, 
                            DeliveryStatus.Failed, 
                            ex.Message
                        );
                    }
                }

                return processedCount;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error processing pending receipts.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves all donation receipts for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve receipts for</param>
        /// <returns>List of receipts for the user</returns>
        public List<DonationReceipt> GetUserReceipts(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentException("User ID is required");
            }

            try
            {
                return _accessor.GetUserReceipts(userID);
            }
            catch (Exception ex) when (!(ex is ArgumentException))
            {
                throw new ApplicationException("Could not retrieve user receipts.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves detailed information about a donation receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to retrieve</param>
        /// <returns>Receipt details with donation information, or null if not found</returns>
        public DonationReceipt? GetReceiptDetails(string receiptID)
        {
            if (string.IsNullOrWhiteSpace(receiptID))
            {
                throw new ArgumentException("Receipt ID is required");
            }

            try
            {
                return _accessor.GetReceiptDetails(receiptID);
            }
            catch (Exception ex) when (!(ex is ArgumentException))
            {
                throw new ApplicationException("Could not retrieve receipt details.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Generates receipt content for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donation">The donation to generate content for</param>
        /// <returns>Formatted receipt content</returns>
        private string GenerateReceiptContent(Donation donation)
        {
            var content = new StringBuilder();
            content.AppendLine("DONATION RECEIPT");
            content.AppendLine("================");
            content.AppendLine($"Receipt ID: RCPT_{DateTime.Now:yyyyMMddHHmmss}");
            content.AppendLine($"Donation ID: {donation.DonationID}");
            content.AppendLine($"Donation Date: {donation.DonationDate:yyyy-MM-dd}");
            content.AppendLine($"Donor: {donation.GivenName} {donation.FamilyName}");
            content.AppendLine($"Email: {donation.Email}");
            content.AppendLine($"Handoff Type: {donation.HandoffType}");
            content.AppendLine($"Status: {donation.Status}");
            content.AppendLine();
            content.AppendLine("Donation Details:");
            content.AppendLine($"Description: {donation.DonationDescription}");
            
            if (donation.DonationLines.Any())
            {
                content.AppendLine("Items:");
                foreach (var line in donation.DonationLines)
                {
                    content.AppendLine($"- {line.LineDescription} (Quantity: {line.ItemQuantity})");
                }
            }
            
            content.AppendLine();
            content.AppendLine("Thank you for your generous donation!");
            content.AppendLine($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            
            return content.ToString();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Generates a personalized thank you message.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donation">The donation to generate message for</param>
        /// <returns>Personalized thank you message</returns>
        private string GenerateThankYouMessage(Donation donation)
        {
            var firstName = !string.IsNullOrEmpty(donation.GivenName) ? donation.GivenName : "Valued Donor";
            return $"Dear {firstName}, thank you so much for your generous donation! Your contribution makes a real difference in our community. We sincerely appreciate your support and kindness.";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Determines the best delivery method for a receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donation">The donation to determine delivery method for</param>
        /// <returns>Preferred delivery method</returns>
        private DeliveryMethod DetermineDeliveryMethod(Donation donation)
        {
            // For now, default to email. In a real implementation, 
            // this would check user preferences
            return !string.IsNullOrEmpty(donation.Email) ? DeliveryMethod.Email : DeliveryMethod.Portal;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Attempts to deliver a receipt via the specified method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to deliver</param>
        private void DeliverReceipt(string receiptID)
        {
            try
            {
                var receipt = _accessor.GetReceiptDetails(receiptID);
                if (receipt == null)
                {
                    throw new InvalidOperationException("Receipt not found");
                }

                // Update status to retrying
                _accessor.UpdateReceiptDeliveryStatus(receiptID, DeliveryStatus.Retrying);

                // Simulate delivery attempt
                bool deliverySuccessful = SimulateReceiptDelivery(receipt);

                if (deliverySuccessful)
                {
                    _accessor.UpdateReceiptDeliveryStatus(receiptID, DeliveryStatus.Sent);
                }
                else
                {
                    _accessor.UpdateReceiptDeliveryStatus(
                        receiptID, 
                        DeliveryStatus.Failed, 
                        "Delivery service unavailable"
                    );
                }
            }
            catch (Exception ex)
            {
                _accessor.UpdateReceiptDeliveryStatus(
                    receiptID, 
                    DeliveryStatus.Failed, 
                    ex.Message
                );
                throw;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Simulates the delivery of a receipt (placeholder for actual delivery service).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receipt">The receipt to deliver</param>
        /// <returns>True if delivery was successful</returns>
        private bool SimulateReceiptDelivery(DonationReceipt receipt)
        {
            // This is a placeholder for actual delivery logic
            // In a real implementation, this would integrate with:
            // - Email service (SMTP, SendGrid, etc.)
            // - SMS service (Twilio, etc.)
            // - Portal notification system
            // - Print service for physical receipts
            
            // Simulate 90% success rate for demonstration
            return new Random().Next(100) < 90;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Updates the delivery status of a donation receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to update</param>
        /// <param name="deliveryStatus">New delivery status</param>
        /// <param name="errorMessage">Optional error message if delivery failed</param>
        /// <returns>Result object with success status and message</returns>
        public ReceiptOperationResult UpdateReceiptDeliveryStatus(string receiptID, DeliveryStatus deliveryStatus, string? errorMessage = null)
        {
            try
            {
                if (string.IsNullOrEmpty(receiptID))
                {
                    return ReceiptOperationResult.Failed("Receipt ID cannot be null or empty.");
                }

                return _accessor.UpdateReceiptDeliveryStatus(receiptID, deliveryStatus, errorMessage);
            }
            catch (Exception ex)
            {
                return ReceiptOperationResult.Failed($"Error updating receipt delivery status: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Gets donation receipt for a specific donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The donation ID to get receipt for</param>
        /// <returns>Donation receipt if found, null otherwise</returns>
        public DonationReceipt? GetDonationReceiptByDonationID(string donationID)
        {
            try
            {
                // For now, create a mock receipt since we don't have receipt storage
                var donation = GetDonationByDonationID(donationID);
                if (donation != null && (donation.Status == "Approved" || donation.Status == "Completed"))
                {
                    var receipt = new DonationReceipt
                    {
                        ReceiptID = "RCPT_" + donationID + "_" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        DonationID = donationID,
                        UserID = donation.UserID,
                        ReceiptType = ReceiptType.Digital,
                        DeliveryMethod = DeliveryMethod.Email,
                        RecipientEmail = donation.Email,
                        ReceiptContent = GenerateReceiptContent(donation),
                        DeliveryStatus = DeliveryStatus.Sent,
                        CreatedAt = DateTime.Now
                    };
                    
                    return receipt;
                }
                
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting donation receipt: {ex.Message}");
                return null;
            }
        }

        // Admin-only donation deactivation methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Creates a new donation deactivation request from a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID for the new deactivation request</param>
        /// <param name="donationID">The ID of the donation to deactivate</param>
        /// <param name="userID">The ID of the user requesting deactivation</param>
        /// <param name="requestReason">The reason for the deactivation request</param>
        /// <returns>Result object with success status and message</returns>
        public DeactivationRequestResult RequestDonationDeactivation(string deactivationRequestID, string donationID, string userID, string requestReason)
        {
            try
            {
                return _accessor.RequestDonationDeactivation(deactivationRequestID, donationID, userID, requestReason);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error requesting donation deactivation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves all pending deactivation requests for admin review.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>List of pending deactivation requests with user and donation details</returns>
        public List<DeactivationRequestDetail> GetPendingDeactivationRequests()
        {
            try
            {
                return _accessor.GetPendingDeactivationRequests();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving pending deactivation requests.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin approves and processes a deactivation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to approve</param>
        /// <param name="adminID">The ID of the admin approving the request</param>
        /// <param name="adminNotes">Admin notes for the approval</param>
        /// <returns>Result object with success status and message</returns>
        public DeactivationRequestResult AdminApproveDeactivation(string deactivationRequestID, string adminID, string adminNotes)
        {
            try
            {
                var result = _accessor.AdminApproveDeactivation(deactivationRequestID, adminID, adminNotes);
                
                // If approval was successful, send notification to user
                if (result.Success)
                {
                    try
                    {
                        // Get the request details to notify the user
                        var pendingRequests = _accessor.GetPendingDeactivationRequests();
                        var approvedRequest = pendingRequests.FirstOrDefault(r => r.DeactivationRequestID == deactivationRequestID);
                        
                        if (approvedRequest != null)
                        {
                            // Send notification to user about deactivation
                            _notificationManager.CreateCustomNotification(
                                approvedRequest.UserID,
                                "Donation Deactivated",
                                $"Your donation deactivation request has been approved. Donation ID: {approvedRequest.DonationID}",
                                "Donation"
                            );
                        }
                    }
                    catch (Exception notificationEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to send deactivation approval notification: {notificationEx.Message}");
                    }
                }
                
                return result;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error approving donation deactivation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin rejects a deactivation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to reject</param>
        /// <param name="adminID">The ID of the admin rejecting the request</param>
        /// <param name="adminNotes">Admin notes for the rejection</param>
        /// <returns>Result object with success status and message</returns>
        public DeactivationRequestResult AdminRejectDeactivation(string deactivationRequestID, string adminID, string adminNotes)
        {
            try
            {
                var result = _accessor.AdminRejectDeactivation(deactivationRequestID, adminID, adminNotes);
                
                // If rejection was successful, send notification to user
                if (result.Success)
                {
                    try
                    {
                        // Get the request details to notify the user
                        var pendingRequests = _accessor.GetPendingDeactivationRequests();
                        var rejectedRequest = pendingRequests.FirstOrDefault(r => r.DeactivationRequestID == deactivationRequestID);
                        
                        if (rejectedRequest != null)
                        {
                            // Send notification to user about rejection
                            _notificationManager.CreateCustomNotification(
                                rejectedRequest.UserID,
                                "Donation Deactivation Request Rejected",
                                $"Your donation deactivation request has been rejected. Reason: {adminNotes}. Donation ID: {rejectedRequest.DonationID}",
                                "Donation"
                            );
                        }
                    }
                    catch (Exception notificationEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to send deactivation rejection notification: {notificationEx.Message}");
                    }
                }
                
                return result;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error rejecting donation deactivation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves deactivation requests for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="userID">The ID of the user to get requests for</param>
        /// <returns>List of deactivation requests for the user</returns>
        public List<DeactivationRequestDetail> GetUserDeactivationRequests(string userID)
        {
            try
            {
                return _accessor.GetUserDeactivationRequests(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving user deactivation requests.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves all deactivation requests for admin reporting.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>List of all deactivation requests with full details</returns>
        public List<DeactivationRequestDetail> GetAllDeactivationRequests()
        {
            try
            {
                var requests = _accessor.GetAllDeactivationRequests();
                
                var userManager = new UserManager();
                
                foreach (var request in requests)
                {
                    try
                    {
                        var user = userManager.GetUser(request.UserID);
                        if (user != null)
                        {
                            request.GivenName = user.GivenName;
                            request.FamilyName = user.FamilyName;
                            request.UserEmail = user.Email;
                        }
                    }
                    catch { }
                    
                    try
                    {
                        var donation = GetDonationByDonationID(request.DonationID);
                        if (donation != null)
                        {
                            request.DonationDescription = donation.DonationDescription;
                            request.DonationDate = donation.DonationDate;
                            request.DonationStatus = donation.Status;
                            request.DonationActive = donation.Active;
                        }
                    }
                    catch { }
                    
                    if (!string.IsNullOrEmpty(request.AdminID))
                    {
                        try
                        {
                            var admin = userManager.GetUser(request.AdminID);
                            if (admin != null)
                            {
                                request.AdminName = $"{admin.GivenName} {admin.FamilyName}";
                                request.AdminEmail = admin.Email;
                            }
                        }
                        catch { }
                    }
                }
                
                return requests;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving all deactivation requests.", ex);
            }
        }
    }
}
