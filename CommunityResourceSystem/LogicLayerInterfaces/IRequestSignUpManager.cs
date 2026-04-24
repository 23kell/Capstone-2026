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
    /// Summary: Interface for RequestSignUp business logic methods.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public interface IRequestSignUpManager
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Signs a volunteer up for a task after validating the volunteer ID,
        ///          task ID, task status, duplicate signup, and schedule conflict.
        ///          Returns true on success or throws an appropriate exception on failure.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        bool SignUpVolunteer(int volunteerID, int taskID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Updates the status of an active volunteer sign-up record.
        ///          Valid statuses are Pending, Approved, Rejected, and Cancelled.
        ///          ApprovedBy is required when the status is Approved or Rejected.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        bool UpdateSignUpStatus(int volunteerID, int taskID, string signUpStatus, string approvedBy);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Cancels an active volunteer sign-up record by marking it inactive.
        ///          Throws InvalidOperationException if no active sign-up is found.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        bool CancelSignUp(int volunteerID, int taskID);

        List<RequestSignUp> GetVolunteerSignUpsByTask(int taskID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Returns all active sign-up records for the specified volunteer ID.
        ///          Throws ValidationException if the volunteer ID is not a positive number.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        List<RequestSignUp> GetRequestSignUpsByVolunteer(int volunteerID);



        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Returns the sign-up record matching the given volunteer ID and task ID,
        ///          or null if no record exists. Throws ValidationException for invalid IDs.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        RequestSignUp? GetRequestSignUpByVolunteerAndTask(int volunteerID, int taskID);
    }
}
