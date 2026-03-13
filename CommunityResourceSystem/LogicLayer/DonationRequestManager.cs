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
    /// Creator: Ethan Thompson
    /// Created: 02/26/2026
    /// Summary: Manages all donation request business logic, communicating
    ///          between the presentation layer and the data access layer.
    /// Last Updated By: Ethan Thompson
    /// Last Updated: 02/26/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationRequestManager : IDonationRequestManager
    {
        private IDonationRequestAccessor _donationRequestAccessor;

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Default constructor that initializes the manager with a
        ///          real DonationRequestAccessor.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public DonationRequestManager()
        {
            _donationRequestAccessor = new DonationRequestAccessor();
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Constructor for dependency injection. Accepts an
        ///          IDonationRequestAccessor, used for testing with fakes.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationRequestAccessor">The accessor to use for data access</param>
        public DonationRequestManager(IDonationRequestAccessor donationRequestAccessor)
        {
            _donationRequestAccessor = donationRequestAccessor;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Validates inputs and inserts a new donation request header.
        ///          Throws ApplicationException if userID or statusID are empty,
        ///          or if pickupDeliveryDetailsID is invalid.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Added corresponding header and validations for fields to match IDonationRequestManager changes.
        
    /// </summary>
        public int InsertDonationRequest(string userID, string streetAddress, string city,
            string state, string zipCode, string statusID, int pickupDeliveryDetailsID,
            bool isActive = true)
        {
            int newDonationRequestID = 0;

            if (string.IsNullOrEmpty(userID))
            {
                throw new ApplicationException("User ID cannot be empty.");
            }

            if (string.IsNullOrEmpty(streetAddress))
            {
                throw new ApplicationException("Street address cannot be empty.");
            }

            if (string.IsNullOrEmpty(city))
            {
                throw new ApplicationException("City cannot be empty.");
            }

            if (string.IsNullOrEmpty(state))
            {
                throw new ApplicationException("State cannot be empty.");
            }

            if (string.IsNullOrEmpty(zipCode))
            {
                throw new ApplicationException("Zip code cannot be empty.");
            }

            if (string.IsNullOrEmpty(statusID))
            {
                throw new ApplicationException("Status cannot be empty.");
            }

            if (pickupDeliveryDetailsID <= 0)
            {
                throw new ApplicationException("A valid pickup or delivery option must be selected.");
            }

            try
            {
                newDonationRequestID = _donationRequestAccessor.InsertDonationRequest(
                    userID, streetAddress, city, state, zipCode,
                    statusID, pickupDeliveryDetailsID, isActive);
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to insert donation request.", ex);
            }

            return newDonationRequestID;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Validates inputs and inserts a single line item for a
        ///          donation request. Throws ApplicationException if itemID is
        ///          empty, quantity is less than 1, or statusID is empty.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int InsertDonationRequestLine(int donationRequestID, string itemID, int quantity,
            bool perishable, string statusID)
        {
            int rows = 0;

            if (donationRequestID <= 0)
            {
                throw new ApplicationException("A valid donation request ID is required.");
            }

            if (string.IsNullOrEmpty(itemID))
            {
                throw new ApplicationException("Item ID cannot be empty.");
            }

            if (quantity < 1)
            {
                throw new ApplicationException("Quantity must be at least 1.");
            }

            if (string.IsNullOrEmpty(statusID))
            {
                throw new ApplicationException("Status cannot be empty.");
            }

            try
            {
                rows = _donationRequestAccessor.InsertDonationRequestLine(
                    donationRequestID, itemID, quantity, perishable, statusID);
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to insert donation request line.", ex);
            }

            return rows;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Retrieves all donation requests for the given user.
        ///          Throws ApplicationException if userID is empty.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<DonationRequest> GetDonationRequestsByUser(string userID)
        {
            var donationRequests = new List<DonationRequest>();

            if (string.IsNullOrEmpty(userID))
            {
                throw new ApplicationException("User ID cannot be empty.");
            }

            try
            {
                donationRequests = _donationRequestAccessor.GetDonationRequestsByUser(userID);
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation requests.", ex);
            }

            return donationRequests;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Retrieves all line items for the given donation request.
        ///          Throws ApplicationException if donationRequestID is invalid.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<DonationRequestLine> GetDonationRequestLinesByRequestID(int donationRequestID)
        {
            var lines = new List<DonationRequestLine>();

            if (donationRequestID <= 0)
            {
                throw new ApplicationException("A valid donation request ID is required.");
            }

            try
            {
                lines = _donationRequestAccessor.GetDonationRequestLinesByRequestID(donationRequestID);
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation request lines.", ex);
            }

            return lines;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method retrieves all Donation Requests.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: GetAllDonationRequests Initial creation.
        
    /// </summary>
        public List<DonationRequest> GetAllDonationRequests()
        {
            List<DonationRequest> requests = new List<DonationRequest>();

            try
            {
                requests = _donationRequestAccessor.SelectAllDonationRequests();
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve all donation requests.", ex);
            }

            return requests;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Retrieves a specific donation request by its ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added GetDonationRequestByID method implementation
        /// </summary>
        /// <param name="donationRequestID">The ID of the donation request</param>
        /// <returns>The DonationRequest object with the specified ID</returns>
        public DonationRequest GetDonationRequestByID(int donationRequestID)
        {
            try
            {
                return _donationRequestAccessor.SelectDonationRequestByID(donationRequestID);
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to retrieve donation request with ID {donationRequestID}.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Cancels a donation request by updating its status.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added CancelDonationRequestByID method implementation
        /// </summary>
        /// <param name="donationRequestID">The ID of the donation request to cancel</param>
        /// <returns>True if cancellation was successful, false otherwise</returns>
        public bool CancelDonationRequestByID(int donationRequestID)
        {
            try
            {
                int result = _donationRequestAccessor.DeactivateDonationRequestByID(donationRequestID);
                return result > 0;
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to cancel donation request with ID {donationRequestID}.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Retrieves all donation requests for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added GetUserDonationRequests method implementation
        /// </summary>
        /// <param name="userID">The UserID (GUID string) of the user</param>
        /// <returns>A list of DonationRequest objects for the user</returns>
        public List<DonationRequest> GetUserDonationRequests(string userID)
        {
            try
            {
                return _donationRequestAccessor.GetDonationRequestsByUser(userID);
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to retrieve donation requests for user {userID}.", ex);
            }
        }
    }
}