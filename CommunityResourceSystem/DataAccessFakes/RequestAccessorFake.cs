/// <summary>
/// Creator: Mouftaou Orou Dramani
/// Created: 01/29/2026
/// Summary: Fake implementation of IRequestAccessor for testing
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
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 02/20/2026
    /// Summary: Fake data accessor for Request records used in unit tests.
    ///          Simulates database behavior in memory for create, update,
    ///          cancel, and select request operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 02/20/2026
    /// What Was Changed: Added seeded request test data for recipient request feature.
    /// </summary>
    public class RequestAccessorFake : IRequestAccessor
    {
        private readonly List<Request> _requests;
        private readonly List<RequestVM> _requestVMs;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Initializes the fake accessor with sample request data
        ///          for unit testing (active and cancelled requests).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added complete request fields (dates, addresses, createdBy).
        /// </summary>
        public RequestAccessorFake()
        {
            _requestVMs = new List<RequestVM>
            {
                new RequestVM
                {
                    RequestID = 100000,
                    FullName = "John Doe",
            UserID = "user001",
            VolunteerID = 1000020,
            RequestTypeID = "Food",
            RequestDescription = "Need food assistance",
            StartDateTime = DateTime.Now.AddDays(2).Date.AddHours(10),
            EndDateTime = DateTime.Now.AddDays(2).Date.AddHours(11),
            StartAddress = "116 3rd Ave SE, Cedar Rapids, IA 52401",
            EndAddress = "116 3rd Ave SE, Cedar Rapids, IA 52401",
            Active = true,
            DateCreated = DateTime.Now.AddDays(-5),
            CreatedBy = 1000000
                },
                new RequestVM
                {
                    RequestID = 100010,
                    FullName = "Jane Doe",
            UserID = "user001",
            VolunteerID = 1000000,
            RequestTypeID = "Food",
            RequestDescription = "Need food assistance",
            StartDateTime = DateTime.Now.AddDays(2).Date.AddHours(10),
            EndDateTime = DateTime.Now.AddDays(2).Date.AddHours(11),
            StartAddress = "116 3rd Ave SE, Cedar Rapids, IA 52401",
            EndAddress = "116 3rd Ave SE, Cedar Rapids, IA 52401",
            Active = false,
            DateCreated = DateTime.Now.AddDays(-5),
            CreatedBy = 1000000
                }

            };

            _requests = new List<Request>
            {
                new Request
        {
            RequestID = 100000,
            UserID = "user001",
            VolunteerID = 1000000,
            RequestTypeID = "Food",
            RequestDescription = "Need food assistance",
            StartDateTime = DateTime.Now.AddDays(2).Date.AddHours(10),
            EndDateTime = DateTime.Now.AddDays(2).Date.AddHours(11),
            StartAddress = "116 3rd Ave SE, Cedar Rapids, IA 52401",
            EndAddress = "116 3rd Ave SE, Cedar Rapids, IA 52401",
            Active = true,
            DateCreated = DateTime.Now.AddDays(-5),
            CreatedBy = 1000000,
            RequestStatus = "Open"
        },
        new Request
        {
            RequestID = 100001,
            UserID = "user001",
            VolunteerID = 1000001,
            RequestTypeID = "Transportation",
            RequestDescription = "Need ride to appointment",
            StartDateTime = DateTime.Now.AddDays(3).Date.AddHours(14),
            EndDateTime = DateTime.Now.AddDays(3).Date.AddHours(15),
            StartAddress = "103 2nd St SE, Cedar Rapids, IA 52401",
            EndAddress = "200 Mercy Dr, Cedar Rapids, IA 52402",
            Active = true,
            DateCreated = DateTime.Now.AddDays(-3),
            CreatedBy = 1000000,
            RequestStatus = "Open"
        },
        new Request
        {
            RequestID = 100005,
            UserID = "user001",
            VolunteerID = 1000002,
            RequestTypeID = "Legal",
            RequestDescription = "Need legal consultation",
            StartDateTime = DateTime.Now.AddDays(-8).Date.AddHours(9),
            EndDateTime = DateTime.Now.AddDays(-8).Date.AddHours(10),
            StartAddress = "123 Main St, Cedar Rapids, IA 52401",
            EndAddress = "123 Main St, Cedar Rapids, IA 52401",
            Active = false,
            DateCreated = DateTime.Now.AddDays(-10),
            DateCancelled = DateTime.Now.AddDays(-2),
            CancellationReason = "Plans changed",
            CreatedBy = 1000000,
            RequestStatus = "Open"
        }
    };
        }
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Inserts a new request into the in-memory list and returns the new RequestID.
        /// </summary>
        /// <param name="request">The request to insert</param>
        /// <returns>The new RequestID generated for the inserted request</returns>
        public int InsertRequest(Request request)
        {
            int newId = (_requests.Count == 0) ? 100000 : _requests.Max(r => r.RequestID) + 1;
            request.RequestID = newId;
            request.DateCreated = DateTime.Now;
            request.Active = true;

            _requests.Add(request);
            return newId;
        }
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Updates an existing ACTIVE request in the in-memory list.
        /// 
        /// </summary>
        /// <param name="request">The request containing the updated values</param>
        /// <returns> 1 if updated successfully; otherwise 0.</returns>
        public int UpdateRequest(Request request)
        {
            var existing = _requests.FirstOrDefault(r => r.RequestID == request.RequestID);
            if (existing == null || !existing.Active) return 0;

            existing.RequestTypeID = request.RequestTypeID;
            existing.RequestDescription = request.RequestDescription;
            existing.StartDateTime = request.StartDateTime;
            existing.StartAddress = request.StartAddress;
            existing.EndDateTime = request.EndDateTime;
            existing.EndAddress = request.EndAddress;
            existing.ModifiedBy = request.ModifiedBy;
            existing.DateModified = DateTime.Now;

            return 1;
        }
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Cancels an ACTIVE request by setting Active=false and storing cancellation info.
        /// </summary>
        /// <param name="requestId">The ID of the request to cancel</param>
        /// <param name="cancellationReason">The reason the request is being cancelled.</param>
        /// <returns></returns>
        public int CancelRequest(int requestId, string cancellationReason)
        {
            var request = _requests.FirstOrDefault(r => r.RequestID == requestId);

            if (request == null || !request.Active)
            {
                return 0;
            }

            request.Active = false;
            request.CancellationReason = cancellationReason;
            request.DateCancelled = DateTime.Now;

            return 1;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Returns all requests belonging to a specific user, sorted by DateCreated descending.
        /// </summary>
        /// <param name="userId">The user ID to filter requests by</param>
        /// <returns>A list of the user's requests (active + cancelled)</returns>
        public List<Request> SelectRequestsByUser(string userId)
        {
            return _requests
                .Where(r => r.UserID == userId)
                .OrderByDescending(r => r.DateCreated)
                .ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Returns requests for a user filtered by active status, sorted by DateCreated descending.
        /// </summary>
        /// <param name="userId">The user ID to filter requests by</param>
        /// <param name="active">True returns active requests; false returns cancelled ones</param>
        /// <returns>A filtered list of requests, newest first</returns>
        public List<Request> SelectRequestsByUserAndStatus(string userId, bool active)
        {
            return _requests
                .Where(r => r.UserID == userId && r.Active == active)
                .OrderByDescending(r => r.DateCreated)
                .ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Returns a single request by RequestID from the in-memory list.
        /// </summary>
        /// <param name="requestId">The request ID to look up</param>
        /// <returns>The matching request, or null if not found.</returns>
        public Request SelectRequestById(int requestId)
        {
            return _requests.FirstOrDefault(r => r.RequestID == requestId);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Returns all ACTIVE requests.
        /// </summary>
        /// <returns>A list of active requests, newest first.</returns>
        public List<Request> SelectAllActiveRequests()
        {
            return _requests.Where(r => r.Active).OrderByDescending(r => r.DateCreated).ToList();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/13/2026
        /// Summary: Returns all Requests with the specified VolunteerID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Request> SelectRequestsByVolunteerID(int volunteerID)
        {
            List<Request> requests = new List<Request>();

            foreach (var r in _requests)
            {
                if(r.VolunteerID == volunteerID)
                {
                    requests.Add(r);
                }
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
        public int RetractVolunteerRequestSignup(int requestID)
        {
            int rows = 0;

            for (int i = 0; i < _requests.Count; i++)
            {
                if (_requests[i].RequestID == requestID)
                {
                    _requests[i].VolunteerID = 0;
                    rows++;
                    break;
                }
            }

            return rows;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: The data access fake for getting all active requests.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/12/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<RequestVM> SelectListOfActiveRequests()
        {
            return _requestVMs.Where(r => r.Active).ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns active Open requests the volunteer has not responded to.
        ///          The fake filters by Active and RequestStatus only; the real DAL
        ///          also excludes declined requests via NOT EXISTS on VolunteerRequestResponse.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Request> SelectOpenRequestsForVolunteer(int volunteerID)
        {
            return _requests
                .Where(r => r.Active && r.RequestStatus == "Open")
                .OrderByDescending(r => r.DateCreated)
                .ToList();
        }
    }

}
