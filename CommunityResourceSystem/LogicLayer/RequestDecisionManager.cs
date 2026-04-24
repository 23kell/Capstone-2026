using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System.ComponentModel.DataAnnotations;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Business logic manager for request accept and decline operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class RequestDecisionManager : IRequestDecisionManager
    {
        private readonly IVolunteerRequestResponseAccessor _responseAccessor;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Default constructor creates concrete data access dependency.
        /// </summary>
        public RequestDecisionManager()
        {
            _responseAccessor = new VolunteerRequestResponseAccessor();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Injected constructor for unit testing with fake dependency.
        /// </summary>
        public RequestDecisionManager(IVolunteerRequestResponseAccessor responseAccessor)
        {
            _responseAccessor = responseAccessor
                ?? throw new ArgumentNullException(nameof(responseAccessor));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Accepts a request for a volunteer. Creates a new response record if none
        ///          exists, or updates the existing one. Then marks the request as accepted.
        /// </summary>
        public bool AcceptRequest(int requestID, int volunteerID, int? modifiedBy, string? notes)
        {
            if (requestID <= 0)
            {
                throw new ValidationException("Request ID must be a valid positive number.");
            }

            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            VolunteerRequestResponse? existing =
                _responseAccessor.SelectVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);

            if (existing == null)
            {
                int newID = _responseAccessor.InsertVolunteerRequestResponse(
                    requestID,
                    volunteerID,
                    "Accepted",
                    notes);

                if (newID <= 0)
                {
                    throw new InvalidOperationException("The request response could not be created.");
                }
            }
            else
            {
                int updated = _responseAccessor.UpdateVolunteerRequestResponse(
                    requestID,
                    volunteerID,
                    "Accepted",
                    notes);

                if (updated == 0)
                {
                    throw new InvalidOperationException("The request response could not be updated.");
                }
            }

            int requestUpdated = _responseAccessor.UpdateRequestAcceptByVolunteer(requestID, volunteerID, modifiedBy);

            if (requestUpdated == 0)
            {
                throw new InvalidOperationException("The request could not be marked as accepted.");
            }

            return true;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Declines a request for a volunteer. Creates a new response record if none
        ///          exists, or updates the existing one. Keeps the request open for other volunteers.
        /// </summary>
        public bool DeclineRequest(int requestID, int volunteerID, string? notes)
        {
            if (requestID <= 0)
            {
                throw new ValidationException("Request ID must be a valid positive number.");
            }

            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            VolunteerRequestResponse? existing =
                _responseAccessor.SelectVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);

            if (existing == null)
            {
                int newID = _responseAccessor.InsertVolunteerRequestResponse(
                    requestID,
                    volunteerID,
                    "Declined",
                    notes);

                if (newID <= 0)
                {
                    throw new InvalidOperationException("The request response could not be created.");
                }
            }
            else
            {
                int updated = _responseAccessor.UpdateVolunteerRequestResponse(
                    requestID,
                    volunteerID,
                    "Declined",
                    notes);

                if (updated == 0)
                {
                    throw new InvalidOperationException("The request response could not be updated.");
                }
            }

            int requestUpdated = _responseAccessor.UpdateRequestDeclineKeepOpen(requestID);

            if (requestUpdated == 0)
            {
                throw new InvalidOperationException("The request decline action could not be completed.");
            }

            return true;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Returns the volunteer's response for a specific request, or null if none exists.
        /// </summary>
        public VolunteerRequestResponse? GetVolunteerRequestResponseByRequestAndVolunteer(int requestID, int volunteerID)
        {
            if (requestID <= 0)
            {
                throw new ValidationException("Request ID must be a valid positive number.");
            }

            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            return _responseAccessor.SelectVolunteerRequestResponseByRequestAndVolunteer(requestID, volunteerID);
        }
    }
}
