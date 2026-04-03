
using LogicLayerInterfaces;
using DataDomain;
using DataAccessInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: Logic layer class for managing donation drop-off times for UC-CCW-05.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationDropOffTimeManager : IDonationDropOffTimeManager
    {
        private IDonationDropOffTimeAccessor _accessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Default constructor using the standard accessor.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public DonationDropOffTimeManager()
        {
            _accessor = new DataAccessLayer.DonationDropOffTimeAccessor();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Parameterized constructor for dependency injection.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public DonationDropOffTimeManager(IDonationDropOffTimeAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Retrieves all drop-off times for a specific user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<DonationDropOffTime> GetDropOffTimesByUser(string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _accessor.SelectDropOffTimesByUserID(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve drop-off times for user.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Retrieves a specific drop-off time by ID and user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public DonationDropOffTime? GetDropOffTimeByID(string dropOffTimeID, string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(dropOffTimeID))
                {
                    throw new ArgumentException("Drop-off time ID cannot be null or empty.", nameof(dropOffTimeID));
                }

                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _accessor.SelectDropOffTimeByID(dropOffTimeID, userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve drop-off time.", ex);
            }
        }
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Retrieves drop-off time by donation ID and user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public DonationDropOffTime? GetDropOffTimeByDonationID(string donationID, string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(donationID))
                {
                    throw new ArgumentException("Donation ID cannot be null or empty.", nameof(donationID));
                }

                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                return _accessor.SelectDropOffTimeByDonationID(donationID, userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve drop-off time for donation.", ex);
            }
        }
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Updates the status of a drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public bool UpdateDropOffTimeStatus(string dropOffTimeID, string userID, string status)
        {
            try
            {
                if (string.IsNullOrEmpty(dropOffTimeID))
                {
                    throw new ArgumentException("Drop-off time ID cannot be null or empty.", nameof(dropOffTimeID));
                }

                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                if (string.IsNullOrEmpty(status))
                {
                    throw new ArgumentException("Status cannot be null or empty.", nameof(status));
                }

                return _accessor.UpdateDropOffTimeStatus(dropOffTimeID, userID, status) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update drop-off time status.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Deletes (deactivates) a drop-off time for UC-CCW-05.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public bool DeleteDropOffTime(string dropOffTimeID, string userID)
        {
            try
            {
                if (string.IsNullOrEmpty(dropOffTimeID))
                {
                    throw new ArgumentException("Drop-off time ID cannot be null or empty.", nameof(dropOffTimeID));
                }

                if (string.IsNullOrEmpty(userID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(userID));
                }

                // Verify the drop-off time exists and belongs to the user before deletion
                var dropOffTime = _accessor.SelectDropOffTimeByID(dropOffTimeID, userID);
                if (dropOffTime == null)
                {
                    return false; // Drop-off time not found or doesn't belong to user
                }

                // Only allow deletion of available or booked times (not completed ones)
                if (dropOffTime.Status == "Completed")
                {
                    throw new InvalidOperationException("Cannot delete a completed drop-off time.");
                }

                return _accessor.DeleteDropOffTime(dropOffTimeID, userID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not delete drop-off time.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Adds a new drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public bool AddDropOffTime(DonationDropOffTime dropOffTime)
        {
            try
            {
                if (dropOffTime == null)
                {
                    throw new ArgumentNullException(nameof(dropOffTime));
                }

                if (string.IsNullOrEmpty(dropOffTime.DropOffTimeID))
                {
                    throw new ArgumentException("Drop-off time ID cannot be null or empty.", nameof(dropOffTime.DropOffTimeID));
                }

                if (string.IsNullOrEmpty(dropOffTime.UserID))
                {
                    throw new ArgumentException("User ID cannot be null or empty.", nameof(dropOffTime.UserID));
                }

                if (dropOffTime.DropOffEndTime <= dropOffTime.DropOffStartTime)
                {
                    throw new ArgumentException("End time must be after start time.", nameof(dropOffTime));
                }

                // Set default values
                if (string.IsNullOrEmpty(dropOffTime.Status))
                {
                    dropOffTime.Status = "Available";
                }

                dropOffTime.CreatedAt = DateTime.Now;
                dropOffTime.UpdatedAt = DateTime.Now;

                return _accessor.InsertDropOffTime(dropOffTime) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add drop-off time.", ex);
            }
        }
    }
}
