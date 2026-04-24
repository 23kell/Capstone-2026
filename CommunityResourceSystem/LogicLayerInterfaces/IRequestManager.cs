/// <summary>
/// Creator: Mouftaou Orou Dramani
/// Created: 01/29/2026
/// Summary: Interface for Request business logic operations
/// Last Updated By: Mouftaou Orou Dramani
/// Last Updated: 01/29/2026
/// What Was Changed: Initial Creation
/// Last Updated By: Celeste Brammer
/// Last Updated: 03/13/2026
/// What Was Changed: Added the GetRequestsByVolunteerID and CancelRequestSignup methods
/// </summary>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using DataDomain;
using Request = DataDomain.Request;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 01/29/2026
    /// Summary: Interface for Request business logic operations. Defines the contract
    ///          for recipient request features such as viewing, filtering, creating,
    ///          updating, and cancelling requests.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 02/20/2026
    /// What Was Changed: Added CreateRequest, UpdateRequest, and GetAllActiveRequests.
    /// </summary>
    public interface IRequestManager
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/30/2026
        /// Summary: Cancels an active request by its ID and saves the cancellation reason.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="requestId">The request ID to cancel.</param>
        /// <param name="cancellationReason">Reason for cancellation (required, max 1000 chars).</param>
        /// <returns>True if the request was cancelled; otherwise false.</returns>
        bool CancelRequest(int requestId, string cancellationReason);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/30/2026
        /// Summary: Retrieves all requests (active and cancelled) for a given user.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>List of requests belonging to the user.</returns>
        List<Request> GetRequestsByUser(string userId);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/30/2026
        /// Summary: Retrieves requests for a user filtered by active/cancelled status.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="active">True to return active requests; false to return cancelled requests.</param>
        /// <returns>Filtered list of requests for the user.</returns>
        List<Request> GetRequestsByUserAndStatus(string userId, bool active);


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/30/2026
        /// Summary: Retrieves full details for a single request by request ID.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="requestId">The request ID.</param>
        /// <returns>The matching Request, or null if not found.</returns>
        Request GetRequestDetails(int requestId);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Retrieves all active requests in the system (not cancelled).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added for staff/admin-style viewing.
        /// </summary>
        /// <returns>List of all active requests.</returns>
        List<Request> GetAllActiveRequests();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Creates a new request after validating required fields and business rules.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added CreateRequest for recipient feature expansion.
        /// </summary>
        /// <param name="request">Request object to create.</param>
        /// <returns>The newly generated RequestID.</returns>
        int CreateRequest(Request request);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Updates an existing request after validating required fields and business rules.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added UpdateRequest for recipient feature expansion.
        /// </summary>
        /// <param name="request">Request object containing updated values (must include RequestID).</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        bool UpdateRequest(Request request);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Returns all Requests with the specified VolunteerID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        List<Request> GetRequestsByVolunteerID(int volunteerID);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Retracts a Volunteer's signup by changing the VolunteerID to 0
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        bool CancelRequestSignup(int requestID);

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: Retrieves all active requests and turns them into RequestVMs.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/12/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<RequestVM> GetListOfActiveRequests();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns all active Open requests the given volunteer has not yet
        ///          responded to. Accepted requests are excluded by status; declined
        ///          requests are excluded per-volunteer so others still see them.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<Request> GetOpenRequestsForVolunteer(int volunteerID);
    }

}
