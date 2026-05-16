using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/26/2026
    /// Summary: Interface for all business logic methods related to donation
    ///          requests and their line items.
    /// Last Updated By: Edward McKeown
    ///   Last Updated:    04/05/2026
    ///   What Was Changed: Added InsertPickupDeliveryDetail for UC-GRP-39 fix.
    /// </summary>
    /// 

    public interface IDonationRequestManager
    {
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Gets a pickup delivery detail by id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public PickupDeliveryDetail GetPickupDeliveryDetailByID(int pickupDeliveryDetailID);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdateDonationRequest(DonationRequest updatedDonationRequest, DonationRequest oldDonationRequest);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Deletes a donation request line by id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeleteDonationRequestLines(List<DonationRequestLine> donationRequestLines);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a pickup delivery detail
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdatePickupDeliveryDetail(PickupDeliveryDetail updatedDetail, PickupDeliveryDetail oldDetail);

        /// <summary>
        /// Creator:    Former Team Member
        /// Created:    02/26/2026
        /// Summary:    Validates inputs and creates a new donation request header,
        ///             returning the auto-generated DonationRequestID on success.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated:   03/04/2026
        /// What Was Changed: Added StreetAddress, City, State, ZipCode, IsActive
        /// Last Updated By: Cameron Bredberg
        /// Last Updated:   04/23/2026
        /// What Was Changed: corrected summary format
        /// </summary>
        /// <param name="userID">The UserID (GUID string) of the requesting user</param>
        /// <param name="statusID">The initial status of the request (e.g. "Pending")</param>
        /// <param name="pickupDeliveryDetailsID">The ID of the pickup/delivery detail record</param>
        /// <returns>The auto-generated DonationRequestID</returns>
        int InsertDonationRequest(string userID, string streetAddress, string city,
            string state, string zipCode, string statusID, int pickupDeliveryDetailsID,
            bool isActive = true);

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Validates inputs and inserts a single line item into a
        ///          donation request. Returns 1 on success.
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
        /// Summary: Retrieves all donation requests belonging to the given user.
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
        /// Summary: Retrieves all line items belonging to the given donation request.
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
        /// Summary: This method defines the retrieval of all AllDonationRequests objects.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: GetAllDonationRequests Initial Creation.
        List<DonationRequest> GetAllDonationRequests();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Retrieves a specific donation request by its ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added GetDonationRequestByID method
        /// </summary>
        /// <param name="donationRequestID">The ID of the donation request</param>
        /// <returns>The DonationRequest object with the specified ID</returns>
        DonationRequest GetDonationRequestByID(int donationRequestID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Cancels a donation request by updating its status.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added CancelDonationRequestByID method
        /// </summary>
        /// <param name="donationRequestID">The ID of the donation request to cancel</param>
        /// <returns>True if cancellation was successful, false otherwise</returns>
        bool CancelDonationRequestByID(int donationRequestID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Retrieves all donation requests for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added GetUserDonationRequests method
        /// </summary>
        /// <param name="userID">The UserID (GUID string) of the user</param>
        /// <returns>A list of DonationRequest objects for the user</returns>
        List<DonationRequest> GetUserDonationRequests(string userID);
		
		/// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates inputs and inserts a new PickupDeliveryDetail
        ///          record. Returns the auto-generated PickupDeliveryDetailID.
        ///          Throws ApplicationException if userID, streetAddress,
        ///          city, state, or zipCode are empty.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int InsertPickupDeliveryDetail(string userID, string streetAddress, string city,
            string state, string zipCode, string specialInstruction = "");

    }
}