using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Business logic manager for volunteer request sign up operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository. Replaced DataDomain.Task alias with
    ///                   VolunteerOpportunity to eliminate System.Threading.Tasks.Task ambiguity.
    /// </summary>
    public class RequestSignUpManager : IRequestSignUpManager
    {
        private readonly IRequestSignUpAccessor _requestSignUpAccessor;
        private readonly ITaskAccessor _taskAccessor;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Default constructor creates concrete data access dependencies.
        /// </summary>
        public RequestSignUpManager()
        {
            _requestSignUpAccessor = new RequestSignUpAccessor();
            _taskAccessor = new TaskAccessor();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Injected constructor for unit testing with fake dependencies.
        /// </summary>
        public RequestSignUpManager(IRequestSignUpAccessor requestSignUpAccessor, ITaskAccessor taskAccessor)
        {
            _requestSignUpAccessor = requestSignUpAccessor
                ?? throw new ArgumentNullException(nameof(requestSignUpAccessor));
            _taskAccessor = taskAccessor
                ?? throw new ArgumentNullException(nameof(taskAccessor));
        }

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
        public bool SignUpVolunteer(int volunteerID, int taskID)
        {
            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            if (taskID <= 0)
            {
                throw new ValidationException("Task ID must be a valid positive number.");
            }

            VolunteerOpportunity? task = _taskAccessor.SelectTaskByID(taskID);
            if (task == null)
            {
                throw new InvalidOperationException("The selected task could not be found.");
            }

            if (!string.Equals(task.TaskStatus, "Active", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("The selected task is not available for sign up.");
            }

            RequestSignUp? existingSignUp =
                _requestSignUpAccessor.SelectRequestSignUpByVolunteerAndTask(volunteerID, taskID);

            if (existingSignUp != null && existingSignUp.Active)
            {
                throw new InvalidOperationException("This volunteer is already signed up for the selected task.");
            }

            bool hasConflict = _taskAccessor.CheckVolunteerTaskConflict(volunteerID, taskID);
            if (hasConflict)
            {
                throw new InvalidOperationException(
                    "The selected task conflicts with another scheduled volunteer task.");
            }

            int newSignUpID = _requestSignUpAccessor.InsertRequestSignUp(volunteerID, taskID);

            if (newSignUpID <= 0)
            {
                throw new InvalidOperationException("Volunteer sign up could not be completed.");
            }

            return true;
        }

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
        public bool UpdateSignUpStatus(int volunteerID, int taskID, string signUpStatus, string approvedBy)
        {
            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            if (taskID <= 0)
            {
                throw new ValidationException("Task ID must be a valid positive number.");
            }

            if (string.IsNullOrWhiteSpace(signUpStatus))
            {
                throw new ValidationException("Sign up status is required.");
            }

            string normalizedStatus = signUpStatus.Trim();
            string[] validStatuses = { "Pending", "Approved", "Rejected", "Cancelled" };

            if (!validStatuses.Contains(normalizedStatus))
            {
                throw new ValidationException("Sign up status is invalid.");
            }

            RequestSignUp? existingSignUp =
                _requestSignUpAccessor.SelectRequestSignUpByVolunteerAndTask(volunteerID, taskID);

            if (existingSignUp == null || !existingSignUp.Active)
            {
                throw new InvalidOperationException("No active sign up was found for the selected volunteer and task.");
            }

            if ((normalizedStatus == "Approved" || normalizedStatus == "Rejected") &&
                string.IsNullOrWhiteSpace(approvedBy))
            {
                throw new ValidationException("ApprovedBy is required for Approved or Rejected status.");
            }

            int rowsAffected = _requestSignUpAccessor.UpdateRequestSignUp(
                volunteerID, taskID, normalizedStatus, approvedBy);

            if (rowsAffected == 0)
            {
                throw new InvalidOperationException("Volunteer sign up status could not be updated.");
            }

            return true;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Cancels an active volunteer sign-up record by marking it inactive.
        ///          Throws InvalidOperationException if no active sign-up is found.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        public bool CancelSignUp(int volunteerID, int taskID)
        {
            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            if (taskID <= 0)
            {
                throw new ValidationException("Task ID must be a valid positive number.");
            }

            RequestSignUp? existingSignUp =
                _requestSignUpAccessor.SelectRequestSignUpByVolunteerAndTask(volunteerID, taskID);

            if (existingSignUp == null || !existingSignUp.Active)
            {
                throw new InvalidOperationException("No active sign up was found to cancel.");
            }

            int rowsAffected = _requestSignUpAccessor.DeleteRequestSignUp(volunteerID, taskID);

            if (rowsAffected == 0)
            {
                throw new InvalidOperationException("Volunteer sign up could not be cancelled.");
            }

            return true;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Returns all active sign-up records for the specified task ID.
        ///          Throws ValidationException if the task ID is not a positive number.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        public List<RequestSignUp> GetVolunteerSignUpsByTask(int taskID)
        {
            if (taskID <= 0)
            {
                throw new ValidationException("Task ID must be a valid positive number.");
            }

            return _requestSignUpAccessor.SelectVolunteerSignUpsByTask(taskID);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Returns all active sign-up records for the specified volunteer ID.
        ///          Throws ValidationException if the volunteer ID is not a positive number.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        public List<RequestSignUp> GetRequestSignUpsByVolunteer(int volunteerID)
        {
            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            return _requestSignUpAccessor.SelectRequestSignUpsByVolunteer(volunteerID);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Returns the sign-up record matching the given volunteer ID and task ID,
        ///          or null if no record exists. Throws ValidationException for invalid IDs.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/22/2026
        /// What Was Changed: Migrated to new repository.
        /// </summary>
        public RequestSignUp? GetRequestSignUpByVolunteerAndTask(int volunteerID, int taskID)
        {
            if (volunteerID <= 0)
            {
                throw new ValidationException("Volunteer ID must be a valid positive number.");
            }

            if (taskID <= 0)
            {
                throw new ValidationException("Task ID must be a valid positive number.");
            }

            return _requestSignUpAccessor.SelectRequestSignUpByVolunteerAndTask(volunteerID, taskID);
        }
    }
}
