using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using DataAccessInterfaces;
using DataAccessInterfaces;
using DataAccessLayer;
using DataAccessLayer;
/// <summary>
/// Creator: Mouftaou Orou Dramani
/// Created: 01/29/2026
/// Summary: Implementation of Request business logic operations
/// Last Updated By: Mouftaou Orou Dramani
/// Last Updated: 02/05/2026
/// What Was Changed: Add the View all requests feature.
/// Last Updated By: Celeste Brammer
/// Last Updated: 03/13/2026
/// What Was Changed: Added the GetRequestsByVolunteerID and CancelRequestSignup methods
/// </summary>
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
using Request = DataDomain.Request;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 02/20/2026
    /// Summary: Request business logic manager. Provides validation and delegates
    ///          request operations to the data access layer through IRequestAccessor.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 02/20/2026
    /// What Was Changed: Added Create/Update/GetAllActive + documentation.
    /// </summary>
    public class RequestManager : IRequestManager
    {
        /// <summary>
        /// Data access dependency used by the RequestManager to execute database operations.
        /// </summary>
        private readonly IRequestAccessor _requestAccessor;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Default constructor. Uses the real RequestAccessor (database-backed).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        public RequestManager()
        {
            _requestAccessor = new RequestAccessor();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Constructor for dependency injection. Used for unit testing with fakes.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="requestAccessor">Injected IRequestAccessor implementation.</param>
        public RequestManager(IRequestAccessor requestAccessor)
        {
            _requestAccessor = requestAccessor;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Cancels an active request by setting Active=false and saving the cancellation reason.
        ///          Validates requestId and cancellationReason before calling the data access layer.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Validation rules + exception wrapping.
        /// </summary>
        /// <param name="requestId">The request ID to cancel.</param>
        /// <param name="cancellationReason">Reason for cancellation (required, max 1000 chars).</param>
        /// <returns>True if the request was cancelled; otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when requestId or reason is invalid.</exception>
        /// <exception cref="ApplicationException">Thrown when cancellation fails at the data layer.</exception>
        public bool CancelRequest(int requestId, string cancellationReason)
        {
            if (requestId <= 0)
                throw new ArgumentException("Request ID must be greater than zero.");

            if (string.IsNullOrWhiteSpace(cancellationReason))
                throw new ArgumentException("Cancellation reason is required.");

            if (cancellationReason.Length > 1000)
                throw new ArgumentException("Cancellation reason must be 1000 characters or less.");

            try
            {
                return _requestAccessor.CancelRequest(requestId, cancellationReason) == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to cancel request.", ex);
            }
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Retrieves all requests for a given user (active and cancelled).
        ///          Validates the userId before calling the data access layer.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>List of requests for the user.</returns>
        /// <exception cref="ArgumentException">Thrown if userId is blank.</exception>
        /// <exception cref="ApplicationException">Thrown when retrieval fails at the data layer.</exception>
        public List<Request> GetRequestsByUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User ID cannot be empty.");
            }

            try
            {
                return _requestAccessor.SelectRequestsByUser(userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve requests.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Retrieves requests for a user filtered by active/cancelled status.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="active">True = active requests; False = cancelled requests.</param>
        /// <returns>Filtered list of requests for the user.</returns>
        /// <exception cref="ArgumentException">Thrown if userId is blank.</exception>
        /// <exception cref="ApplicationException">Thrown when retrieval fails at the data layer.</exception>
        public List<Request> GetRequestsByUserAndStatus(string userId, bool active)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User ID cannot be empty.");
            }

            try
            {
                return _requestAccessor.SelectRequestsByUserAndStatus(userId, active);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve requests by status.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Retrieves the full details of a request by request ID.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <param name="requestId">The request ID.</param>
        /// <returns>The matching Request, or null if not found.</returns>
        /// <exception cref="ArgumentException">Thrown if requestId is not valid.</exception>
        /// <exception cref="ApplicationException">Thrown when retrieval fails at the data layer.</exception>
        public Request GetRequestDetails(int requestId)
        {
            if (requestId <= 0)
            {
                throw new ArgumentException("Request ID must be greater than zero.");
            }

            try
            {
                return _requestAccessor.SelectRequestById(requestId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve request details.", ex);
            }
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Retrieves all active requests in the system (not cancelled).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Documentation added.
        /// </summary>
        /// <returns>List of all active requests.</returns>
        /// <exception cref="ApplicationException">Thrown when retrieval fails at the data layer.</exception>
        public List<Request> GetAllActiveRequests()
        {
            try
            {
                return _requestAccessor.SelectAllActiveRequests();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve all active requests.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Creates a new request after validating required fields and basic business rules.
        ///          Delegates insertion to the data access layer and returns the new RequestID.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added create validation + defaults.
        /// </summary>
        /// <param name="request">The request to create.</param>
        /// <returns>The newly generated RequestID.</returns>
        public int CreateRequest(Request request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.UserID))
                throw new ArgumentException("UserID is required.");

            if (string.IsNullOrWhiteSpace(request.RequestTypeID))
                throw new ArgumentException("Request type is required.");

            if (string.IsNullOrWhiteSpace(request.RequestDescription))
                throw new ArgumentException("Description is required.");

            if (request.RequestDescription.Length > 250)
                throw new ArgumentException("Description must be 250 characters or less.");

            if (string.IsNullOrWhiteSpace(request.StartAddress) || string.IsNullOrWhiteSpace(request.EndAddress))
                throw new ArgumentException("Start and End address are required.");

            if (request.EndDateTime < request.StartDateTime)
                throw new ArgumentException("End date/time must be after Start date/time.");

            if (request.VolunteerID <= 0) request.VolunteerID = 1000000;

            if (request.CreatedBy <= 0) request.CreatedBy = 0;

            return _requestAccessor.InsertRequest(request);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Updates an existing request after validation. Returns true if 1 row is affected.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added shared validation method for save operations.
        /// </summary>
        /// <param name="request">The request containing updated values (must include RequestID).</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        public bool UpdateRequest(Request request)
        {
            ValidateRequestForSave(request, isUpdate: true);
            return _requestAccessor.UpdateRequest(request) == 1;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Shared validation logic used before inserting or updating a request.
        ///          Ensures required fields are present and string lengths are within DB limits.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Initial creation of shared validator.
        /// </summary>
        /// <param name="request">The request to validate.</param>
        /// <param name="isUpdate">True when validating for update (requires RequestID).</param>
        private static void ValidateRequestForSave(Request request, bool isUpdate)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (isUpdate && request.RequestID <= 0) throw new ArgumentException("RequestID is required for update.");

            if (string.IsNullOrWhiteSpace(request.UserID)) throw new ArgumentException("UserID is required.");
            if (string.IsNullOrWhiteSpace(request.RequestTypeID)) throw new ArgumentException("Request type is required.");
            if (request.RequestTypeID.Length > 50) throw new ArgumentException("Request type must be 50 characters or less.");

            if (string.IsNullOrWhiteSpace(request.RequestDescription)) throw new ArgumentException("Description is required.");
            if (request.RequestDescription.Length > 250) throw new ArgumentException("Description must be 250 characters or less.");

            if (string.IsNullOrWhiteSpace(request.StartAddress)) throw new ArgumentException("Start address is required.");
            if (request.StartAddress.Length > 250) throw new ArgumentException("Start address must be 250 characters or less.");

            if (string.IsNullOrWhiteSpace(request.EndAddress)) throw new ArgumentException("End address is required.");
            if (request.EndAddress.Length > 250) throw new ArgumentException("End address must be 250 characters or less.");

            if (request.EndDateTime <= request.StartDateTime)
                throw new ArgumentException("End date/time must be after Start date/time.");
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Returns all Requests with the specified VolunteerID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Request> GetRequestsByVolunteerID(int volunteerID)
        {
            List<Request> requests = new List<Request>();

            try
            {
                requests = _requestAccessor.SelectRequestsByVolunteerID(volunteerID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Request retrieval failed.", ex);
            }

            return requests;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Retracts a Volunteer's signup by changing the VolunteerID to 0
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public bool CancelRequestSignup(int requestID)
        {
            bool success = false;

            try
            {
                success = 1 == _requestAccessor.RetractVolunteerRequestSignup(requestID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to cancel signup.", ex);
            }

            return success;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns active Open requests the given volunteer has not yet responded to.
        ///          Delegates to SelectOpenRequestsForVolunteer in the data access layer.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Request> GetOpenRequestsForVolunteer(int volunteerID)
        {
            if (volunteerID <= 0)
                throw new ArgumentException("Volunteer ID must be greater than zero.");

            try
            {
                return _requestAccessor.SelectOpenRequestsForVolunteer(volunteerID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve open requests for volunteer.", ex);
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: Retrieves all active requests and turns them into RequestVMs.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/12/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<RequestVM> GetListOfActiveRequests()
        {
            List<RequestVM> requestVMs = new List<RequestVM>();

            try
            {
                requestVMs = _requestAccessor.SelectListOfActiveRequests();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("There was an issue getting all requests, " + ex);
            }

            return requestVMs;
        }
    }
}
