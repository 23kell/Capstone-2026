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
    /// Summary: Fake data access implementation for volunteer request sign up operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class RequestSignUpAccessorFake : IRequestSignUpAccessor
    {
        private readonly List<RequestSignUp> _signUps;

        public RequestSignUpAccessorFake()
        {
            _signUps = new List<RequestSignUp>()
            {
                new RequestSignUp()
                {
                    SignUpID = 100000,
                    VolunteerID = 1000000,
                    TaskID = 100000,
                    SignUpStatus = "Pending",
                    Active = true,
                    DateCreated = DateTime.Now.AddDays(-2),
                    DateModified = null,
                    ApprovedBy = null,
                    ApprovedDate = null
                },
                new RequestSignUp()
                {
                    SignUpID = 100001,
                    VolunteerID = 1000001,
                    TaskID = 100001,
                    SignUpStatus = "Approved",
                    Active = true,
                    DateCreated = DateTime.Now.AddDays(-3),
                    DateModified = DateTime.Now.AddDays(-1),
                    ApprovedBy = "33333333-3333-3333-3333-333333333333",
                    ApprovedDate = DateTime.Now.AddDays(-1)
                }
            };
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Inserts a new volunteer sign up for a task and returns the generated SignUpID.
        /// </summary>
        public int InsertRequestSignUp(int volunteerID, int taskID)
        {
            if (_signUps.Any(s => s.VolunteerID == volunteerID && s.TaskID == taskID && s.Active))
            {
                return 0;
            }

            int newID = _signUps.Count > 0 ? _signUps.Max(s => s.SignUpID) + 1 : 100000;

            _signUps.Add(new RequestSignUp()
            {
                SignUpID = newID,
                VolunteerID = volunteerID,
                TaskID = taskID,
                SignUpStatus = "Pending",
                Active = true,
                DateCreated = DateTime.Now
            });

            return newID;
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Updates the status of a volunteer sign up record.
        /// </summary>
        public int UpdateRequestSignUp(int volunteerID, int taskID, string signUpStatus, string approvedBy)
        {
            var signUp = _signUps.FirstOrDefault(s =>
                s.VolunteerID == volunteerID &&
                s.TaskID == taskID &&
                s.Active);

            if (signUp == null)
            {
                return 0;
            }

            signUp.SignUpStatus = signUpStatus;
            signUp.ApprovedBy = approvedBy;
            signUp.DateModified = DateTime.Now;

            if (signUpStatus == "Approved")
            {
                signUp.ApprovedDate = DateTime.Now;
            }

            return 1;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Cancels (soft-deletes) an active volunteer sign up.
        /// </summary>
        public int DeleteRequestSignUp(int volunteerID, int taskID)
        {
            var signUp = _signUps.FirstOrDefault(s =>
                s.VolunteerID == volunteerID &&
                s.TaskID == taskID &&
                s.Active);

            if (signUp == null)
            {
                return 0;
            }

            signUp.Active = false;
            signUp.SignUpStatus = "Cancelled";
            signUp.DateModified = DateTime.Now;

            return 1;
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all active sign ups for a specific task.
        /// </summary>
        public List<RequestSignUp> SelectVolunteerSignUpsByTask(int taskID)
        {
            return _signUps
                .Where(s => s.TaskID == taskID && s.Active)
                .ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all active sign ups for a specific volunteer.
        /// </summary>
        public List<RequestSignUp> SelectRequestSignUpsByVolunteer(int volunteerID)
        {
            return _signUps
                .Where(s => s.VolunteerID == volunteerID && s.Active)
                .ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves a single sign up record matching the volunteer and task IDs.
        ///          Returns null if no record is found.
        /// </summary>
        public RequestSignUp SelectRequestSignUpByVolunteerAndTask(int volunteerID, int taskID)
        {
            return _signUps.FirstOrDefault(s =>
                s.VolunteerID == volunteerID &&
                s.TaskID == taskID);
        }
    }
}
