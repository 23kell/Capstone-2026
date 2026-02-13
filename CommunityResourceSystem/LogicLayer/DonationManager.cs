using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayerInterfaces;
using DataAccessLayer;
using DataDomain;
using DataAccessInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/03/2026
    /// Summary: Logic layer class for managing donations and donation lines.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/03/2026
    /// What Was Changed: Fixed duplicate methods and standardized format.
    /// </summary>
    public class DonationManager : IDonationManager
    {
        private IDonationAccessor _accessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Default constructor using the standard accessor.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationManager()
        {
            _accessor = new DataAccessLayer.DonationAccessor();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Parameterized constructor for dependency injection.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationManager(IDonationAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Adds a new donation.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public string AddDonation(Donation donation)
        {
            try
            {
                return _accessor.InsertDonation(donation);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Adds a new donation using explicit parameters (4-parameter version).
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public string AddDonationV2(string userId, string description, DateTime donationDate, string providerID)
        {
            try
            {
                // Use empty string for email when not provided
                return _accessor.InsertDonationByUserID(userId, string.Empty, description, donationDate, providerID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add donation v2.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Adds a new donation using explicit parameters (5-parameter version).
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public string AddDonationV2(string userId, string Email, string description, DateTime donationDate, string providerID)
        {
            try
            {
                return _accessor.InsertDonationByUserID(userId, Email, description, donationDate, providerID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add donation v2.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Adds a new donation line.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Summary: Edits an existing donation.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditDonation(string donationID, string Email, string userID, string oldDescription, string newDescription)
        {
            try
            {
                return _accessor.UpdateDonation(donationID, Email, userID, oldDescription, newDescription) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Edits an existing donation line.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditDonationLine(DonationLine oldLine, DonationLine newLine)
        {
            try
            {
                return _accessor.UpdateDonationLine(oldLine, newLine) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update donation line.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves a donation by its ID.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Donation? GetDonationByDonationID(string donationID)
        {
            try
            {
                return _accessor.SelectDonationByDonationID(donationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not find donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves donation lines for a specific donation ID.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationLine> GetDonationLines(string donationID)
        {
            try
            {
                return _accessor.SelectDonationLinesByDonationID(donationID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not find donation lines.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves donations for a user by user ID only.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Donation> GetDonationsByUser(string userID)
        {
            try
            {
                return _accessor.SelectDonationsByUserID(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not find donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves donations for a user by email.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Donation> GetDonationsByUser(string userID, string Email)
        {
            try
            {
                return _accessor.SelectDonationsByUserID(userID, Email);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not find donations.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves aggregated donation stats for a user.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public UserDonationStats GetUserDonationStats(string userID)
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
        /// Summary: Retrieves aggregated donation stats for a user by email.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Summary: Removes a donation and its lines.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool RemoveDonation(string donationID)
        {
            try
            {
                // Note: might need to delete lines first if no cascade delete
                _accessor.DeleteDonationLines(donationID);
                return _accessor.DeleteDonation(donationID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not delete donation.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Removes a specific donation line.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
    }
}