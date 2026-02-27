
using DataDomain;
using DataAccessInterfaces;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: Manages donation operations including creation, approval, and retrieval.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/23/2026
    /// What Was Changed: Added new methods for enhanced donation approval workflow
    /// </summary>
    public class DonationManager : IDonationManager
    {
        private readonly IDonationAccessor _accessor;
        private readonly INotificationManager _notificationManager;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor for DonationManager with dependency injection.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        /// </summary>
        /// <param name="accessor">The donation data accessor</param>
        /// <param name="notificationManager">The notification manager</param>
        public DonationManager(IDonationAccessor accessor, INotificationManager notificationManager)
        {
            _accessor = accessor;
            _notificationManager = notificationManager;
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
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation to edit</param>
        /// <param name="Email">The email associated with the donation</param>
        /// <param name="userID">The user ID associated with the donation</param>
        /// <param name="oldDescription">The current description of the donation</param>
        /// <param name="newDescription">The new description for the donation</param>
        /// <returns>True if the donation was edited successfully</returns>
        public bool EditDonation(string donationID, string Email, string userID, string oldDescription, string newDescription)
        {
            try
            {
                return _accessor.UpdateDonation(donationID, Email, userID, oldDescription, newDescription) > 0;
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
                // Update donation status to Approved
                bool success = _accessor.UpdateDonationStatus(donationID, "Approved") > 0;

                // Create approval notification for the user
                if (success)
                {
                    var donation = GetDonationByDonationID(donationID);
                    
                    if (donation != null && !string.IsNullOrEmpty(donation.UserID))
                    {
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

                        // Send handoff notification (don't fail if this fails)
                        try
                        {
                            if (donation.HandoffType == "Pick-up")
                            {
                                _notificationManager.CreatePickUpConfirmationNotification(donationID);
                            }
                            else
                            {
                                _notificationManager.CreateDeliveryReminderNotification(donationID);
                            }
                        }
                        catch (Exception notificationEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to send handoff notification: {notificationEx.Message}");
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
                // Update donation status to Declined
                bool success = _accessor.UpdateDonationStatus(donationID, "Declined") > 0;
                
                // Create decline notification for the user
                if (success)
                {
                    try
                    {
                        _notificationManager.CreateDonationDeclineNotification(donationID);
                    }
                    catch (Exception notificationEx)
                    {
                        // Log notification error but don't fail the decline
                        System.Diagnostics.Debug.WriteLine($"Failed to create donation decline notification: {notificationEx.Message}");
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
                bool success = _accessor.UpdateDonationStatus(donationID, "Completed") > 0;
                if (success)
                {
                    _notificationManager.CreateCompletionNotification(donationID);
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
    }
}
