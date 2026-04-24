/// <summary>
/// Creator: Mouftaou Orou Dramani
/// Created: 01/29/2026
/// Summary: Interface for Request data access operations
/// Last Updated By: Mouftaou Orou Dramani
/// Last Updated: 02/05/2026
/// What Was Changed: Add the View all requests feature.
/// Last Updated By: Celeste Brammer
/// Last Updated: 03/13/2026
/// What Was Changed: Added the SelectRequestsByVolunteerID and RetractVolunteerRequestSignup methods
/// </summary>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    public interface IRequestAccessor
    {
        /// <summary>
        /// Cancels an active request by setting it to inactive and saving a cancellation reason
        /// </summary>
        /// <param name="requestId">The ID of the request to cancel.</param>
        /// <param name="cancellationReason">The reason the request is being cancelled.</param>
        /// <returns>The number of rows affected
        /// (1 if cancelled, 0 if not found or already inactive).
        /// </returns>
        int CancelRequest(int requestId, string cancellationReason);

        /// <summary>
        /// Retrieves all requests for a specific user
        /// </summary>
        /// <param name="userId"> The ID of the user whose requests should be
        /// returned
        /// </param>
        /// <returns></returns>
        List<Request> SelectRequestsByUser(string userId);

        /// <summary>
        /// Retrieves requests for a specific user filtered by active status.
        /// </summary>
        /// <param name="userId">The ID of the user whose requests should
        /// be returned</param>
        /// <param name="active">True to return active requests; false to
        /// cancelled/inactive requests.
        /// </param>
        /// <returns>List of requests matching the user and the status.</returns>
        List<Request> SelectRequestsByUserAndStatus(string userId, bool active);

        /// <summary>
        /// Retrieves a single request by its unique request ID.
        /// </summary>
        /// <param name="requestId">The ID of the request to retrieve</param>
        /// <returns>The matching request, or null if not found</returns>
        Request SelectRequestById(int requestId);

        /// <summary>
        /// Retrieves all active requests in the system
        /// </summary>
        /// <returns>A list of all active requests.</returns>
        List<Request> SelectAllActiveRequests();

        /// <summary>
        ///Inserts a new request into the data store.
        /// </summary>
        /// <param name="request">The request object to insert</param>
        /// <returns>The newly generated RequestID</returns>
        int InsertRequest(Request request);  
        
       /// <summary>
       /// Updates an existing request in the data store.
       /// </summary>
       /// <param name="request">The request object containing updated values</param>
       /// <returns>The number of rows affected (1 if updated, 0 if not found or not updateable)</returns>
        int UpdateRequest(Request request);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Returns all Requests with the specified VolunteerID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        List<Request> SelectRequestsByVolunteerID(int volunteerID);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Retracts a Volunteer's signup by changing the VolunteerID to 0
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        int RetractVolunteerRequestSignup(int requestID);

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: Retrieves all active requests and turns them into RequestVMs.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/12/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<RequestVM> SelectListOfActiveRequests();

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns all active Open requests that the given volunteer has
        ///          not already responded to (accepted or declined).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<Request> SelectOpenRequestsForVolunteer(int volunteerID);
    }

}
