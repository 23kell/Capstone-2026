using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Interface for request decision business logic methods.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public interface IRequestDecisionManager
    {
        bool AcceptRequest(int requestID, int volunteerID, int? modifiedBy, string? notes);

        bool DeclineRequest(int requestID, int volunteerID, string? notes);

        VolunteerRequestResponse? GetVolunteerRequestResponseByRequestAndVolunteer(int requestID, int volunteerID);
    }
}
