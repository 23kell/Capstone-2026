using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Interface for volunteer request response data access methods.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public interface IVolunteerRequestResponseAccessor
    {
        VolunteerRequestResponse? SelectVolunteerRequestResponseByRequestAndVolunteer(int requestID, int volunteerID);

        int InsertVolunteerRequestResponse(int requestID, int volunteerID, string responseStatus, string? notes);

        int UpdateVolunteerRequestResponse(int requestID, int volunteerID, string responseStatus, string? notes);

        int UpdateRequestAcceptByVolunteer(int requestID, int volunteerID, int? modifiedBy);

        int UpdateRequestDeclineKeepOpen(int requestID);
    }
}
