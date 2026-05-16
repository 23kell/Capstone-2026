using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/26/2026
    /// Summary: Interface for all data access methods related to donation
    ///          requests and their line items.
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Added methods for deactivating and viewing donation requests
    /// Last Updated By: Edward McKeown
    ///   Last Updated:    04/05/2026
    ///   What Was Changed: Added InsertPickupDeliveryDetail for UC-GRP-39 fix.
    /// </summary>

    public interface IDonationRequestAccessor
    {
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Selects all of a users active donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> SelectUserDonationRequests(string userID);
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Selects a donation request by its id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequest SelectDonationRequestByID(int donationRequestID);
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Deactivates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateDonationRequestByID(int donationRequestID);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Selects a pickup delivery detail by it's id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public PickupDeliveryDetail SelectPickupDeliveryDetail(int pickupDeliveryDetailID);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateDonationRequest(DonationRequest updatedDonationRequest, DonationRequest oldDonationRequest);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Deletes a donation request line by its id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeleteDonationRequestLine(int donationRequestLineID);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a pickup delivery detail
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdatePickupDeliveryDetail(PickupDeliveryDetail updatedDetail, PickupDeliveryDetail oldDetail);
		
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Inserts a new donation request header record and returns
        ///          the auto-generated DonationRequestID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The UserID (GUID string) of the requesting user</param>
        /// <param name="statusID">The initial status of the request (e.g. "Pending")</param>
        /// <param name="pickupDeliveryDetailsID">The ID of the pickup/delivery detail record</param>
        /// <returns>The auto-generated DonationRequestID</returns>
        int InsertDonationRequest(string userID, string streetAddress, string city,
        string state, string zipCode, string statusID, int pickupDeliveryDetailsID,
        bool isActive);

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Inserts a single line item into the DonationRequestLine
        ///          table for the given donation request.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationRequestID">The ID of the parent donation request</param>
        /// <param name="itemID">The ItemID of the item being requested</param>
        /// <param name="quantity">The quantity of the item being requested</param>
        /// <param name="perishable">True if the item is perishable, false otherwise</param>
        /// <param name="statusID">The initial status of the line item (e.g. "Pending")</param>
        /// <returns>1 if the insert succeeded, 0 otherwise</returns>
        int InsertDonationRequestLine(int donationRequestID, string itemID, int quantity,
            bool perishable, string statusID);

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Retrieves all donation requests belonging to the given
        ///          user, ordered by most recently requested first.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The UserID (GUID string) of the user</param>
        /// <returns>A list of DonationRequest objects for the user</returns>
        List<DonationRequest> GetDonationRequestsByUser(string userID);

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Retrieves all line items belonging to the given
        ///          donation request.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationRequestID">The ID of the donation request</param>
        /// <returns>A list of DonationRequestLine objects for the request</returns>
        List<DonationRequestLine> GetDonationRequestLinesByRequestID(int donationRequestID);
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method retrieves all Donation Requests records from the database.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: SelectAllDonationRequests Initial creation.
        /// </summary>
        List<DonationRequest> SelectAllDonationRequests();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Retrieves all active donation requests that have expired based on days threshold
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        /// <param name="daysThreshold">Number of days after which a request is considered expired</param>
        /// <returns>List of expired donation requests with user email information</returns>
        List<ExpiredDonationRequestVM> SelectExpiredDonationRequests(int daysThreshold = 30);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Updates a donation request status to Expired
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        /// <param name="donationRequestID">The ID of the donation request to expire</param>
        /// <returns>1 if updated, 0 if not found or not eligible</returns>
        int UpdateDonationRequestToExpired(int donationRequestID);
		
		/// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Inserts a new PickupDeliveryDetail record and returns the
        ///          auto-generated PickupDeliveryDetailID. Must be called before
        ///          InsertDonationRequest so the caller has a valid FK value.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int InsertPickupDeliveryDetail(string userID, string streetAddress, string city,
            string state, string zipCode, string specialInstruction);

    }
}

