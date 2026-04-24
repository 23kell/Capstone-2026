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
    /// Created: 03/09/2026
    /// Summary: Fake accessor for volunteer request response data used in unit testing.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class VolunteerRequestResponseAccessorFake : IVolunteerRequestResponseAccessor
    {
        private readonly List<VolunteerRequestResponse> _responses;

        public VolunteerRequestResponseAccessorFake()
        {
            _responses = new List<VolunteerRequestResponse>()
            {
                new VolunteerRequestResponse
                {
                    ResponseID = 100000,
                    RequestID = 2048,
                    VolunteerID = 1000000,
                    ResponseStatus = "Declined",
                    ResponseDate = DateTime.Now.AddDays(-1),
                    Notes = "Already unavailable at that time.",
                    Active = true
                }
            };
        }

        public VolunteerRequestResponse? SelectVolunteerRequestResponseByRequestAndVolunteer(int requestID, int volunteerID)
        {
            return _responses.FirstOrDefault(r => r.RequestID == requestID && r.VolunteerID == volunteerID);
        }

        public int InsertVolunteerRequestResponse(int requestID, int volunteerID, string responseStatus, string? notes)
        {
            if (_responses.Any(r => r.RequestID == requestID && r.VolunteerID == volunteerID))
            {
                return 0;
            }

            int newID = _responses.Count > 0 ? _responses.Max(r => r.ResponseID) + 1 : 100000;

            _responses.Add(new VolunteerRequestResponse
            {
                ResponseID = newID,
                RequestID = requestID,
                VolunteerID = volunteerID,
                ResponseStatus = responseStatus,
                ResponseDate = DateTime.Now,
                Notes = notes,
                Active = true
            });

            return newID;
        }

        public int UpdateVolunteerRequestResponse(int requestID, int volunteerID, string responseStatus, string? notes)
        {
            var response = _responses.FirstOrDefault(r => r.RequestID == requestID && r.VolunteerID == volunteerID);

            if (response == null)
            {
                return 0;
            }

            response.ResponseStatus = responseStatus;
            response.ResponseDate = DateTime.Now;
            response.Notes = notes;
            response.Active = true;

            return 1;
        }

        // Simulates always-success for accept/decline request updates
        public int UpdateRequestAcceptByVolunteer(int requestID, int volunteerID, int? modifiedBy)
        {
            return 1;
        }

        public int UpdateRequestDeclineKeepOpen(int requestID)
        {
            return 1;
        }
    }
}
