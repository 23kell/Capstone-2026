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
    /// Last Updated By: Edward McKeown
    /// Last Updated:    04/05/2026
    /// What Was Changed: Added InsertPickupDeliveryDetail for UC-GRP-39 fix.
    ///                   The submission flow now creates a PickupDeliveryDetail
    ///                   record first, then uses its returned ID when calling
    ///                   InsertDonationRequest.
    /// </summary>

    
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

        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Deactivates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool CancelDonationRequestByID(int donationRequestID)
        {
            bool deactivated = false;

            try
            {
                deactivated = 
                    _donationRequestAccessor
                        .DeactivateDonationRequestByID(donationRequestID)
                        == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation requests", ex);
            }

            return deactivated;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Gets a donation request by it's id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequest GetDonationRequestByID(int donationRequestId)
        {
            DonationRequest donationRequest = null;

            try
            {
                donationRequest = _donationRequestAccessor.SelectDonationRequestByID(donationRequestId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation request", ex);
            }

            return donationRequest;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Gets all of a users active donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> GetUserDonationRequests(string userId)
        {
            List<DonationRequest> donationRequests = new List<DonationRequest>();

            try
            {
                donationRequests = _donationRequestAccessor.SelectUserDonationRequests(userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation requests", ex);
			}

            return donationRequests;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Gets a pickup delivery detail by it's id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public PickupDeliveryDetail GetPickupDeliveryDetailByID(int pickupDeliveryDetailID)
        {
            PickupDeliveryDetail detail = null;

            try
            {
                detail = _donationRequestAccessor.SelectPickupDeliveryDetail(pickupDeliveryDetailID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve delivery details", ex);
            }

            return detail;
        }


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

        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a donation request, checking to make sure the data hasn't been 
        ///          altered by something else in between calling it
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdateDonationRequest(DonationRequest updatedDonationRequest, DonationRequest oldDonationRequest)
        {
            bool result = false;

            try
            {
                result = _donationRequestAccessor.UpdateDonationRequest(updatedDonationRequest, oldDonationRequest) == 1 ? true : false;
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to update donation request.", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Deletes all donation request lines entered
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeleteDonationRequestLines(List<DonationRequestLine> donationRequestLines)
        {
            bool result = false;

            try
            {
                int deletedLines = 0;
                for (int i = 0; i < donationRequestLines.Count; i++)
                {
                    deletedLines += _donationRequestAccessor.DeleteDonationRequestLine(donationRequestLines[i].DonationRequestID);
                }
                result = deletedLines == donationRequestLines.Count ? true : false;
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to delete all item requests.", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a pickup delivery detail
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdatePickupDeliveryDetail(PickupDeliveryDetail updatedDetail, PickupDeliveryDetail oldDetail)
        {
            bool result = false;

            if (updatedDetail != null && oldDetail != null)
            {
                try
                {
                    result = _donationRequestAccessor.UpdatePickupDeliveryDetail(updatedDetail, oldDetail) == 1 ? true : false;
                }
                catch (Exception ex)
                {

                    throw new ApplicationException("Failed to update pickup delivery detail.", ex);
                }
            }

            return result;
        }
		
		/// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates inputs and delegates to the accessor to insert
        ///          a new PickupDeliveryDetail record. Returns the
        ///          auto-generated PickupDeliveryDetailID on success.
        ///          Throws ApplicationException if userID, streetAddress,
        ///          city, state, or zipCode are empty.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertPickupDeliveryDetail(string userID, string streetAddress,
            string city, string state, string zipCode, string specialInstruction = "")
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ApplicationException("UserID is required.");
            }
            if (string.IsNullOrWhiteSpace(streetAddress))
            {
                throw new ApplicationException("Street address is required.");
            }
            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ApplicationException("City is required.");
            }
            if (string.IsNullOrWhiteSpace(state))
            {
                throw new ApplicationException("State is required.");
            }
            if (string.IsNullOrWhiteSpace(zipCode))
            {
                throw new ApplicationException("Zip code is required.");
            }

            try
            {
                return _donationRequestAccessor.InsertPickupDeliveryDetail(
                    userID, streetAddress, city, state, zipCode, specialInstruction ?? "");
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to create pickup/delivery detail.", ex);
            }
        }

    }
}