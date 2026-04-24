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
    /// Summary: Interface for RequestSignUp data access methods.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public interface IRequestSignUpAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Inserts a new volunteer sign up for a task and returns the generated SignUpID.
        /// </summary>
        int InsertRequestSignUp(int volunteerID, int taskID);


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Updates the status of a volunteer sign up record.
        /// </summary>
        int UpdateRequestSignUp(int volunteerID, int taskID, string signUpStatus, string approvedBy);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Cancels (soft-deletes) an active volunteer sign up.
        /// </summary>
        int DeleteRequestSignUp(int volunteerID, int taskID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all active sign ups for a specific task.
        /// </summary>
        List<RequestSignUp> SelectVolunteerSignUpsByTask(int taskID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all active sign ups for a specific volunteer.
        /// </summary>
        List<RequestSignUp> SelectRequestSignUpsByVolunteer(int volunteerID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves a single sign up record matching the volunteer and task IDs.
        ///          Returns null if no record is found.
        /// </summary>
        RequestSignUp SelectRequestSignUpByVolunteerAndTask(int volunteerID, int taskID);
    }
}
