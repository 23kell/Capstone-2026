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
    /// Creator: Lawson Brandenburg
    /// Created: 01/28/2026
    /// Summary: The data access fakes for testing the methods related to meetings.
    /// Last updated by: Cooper Wilson
    /// Last updated: 02/18/2026
    /// Changes: Updated MeetingDay for each meeting so it fits input requirements for creating or editing a meeting
    ///          and made meeting types for meeting match from the list of _meetingTypes
    /// </summary>
    public class MeetingAccessorFakes : IMeetingAccessor
    {
        List<Meeting> _meetings = new List<Meeting>();
        List<String> _meetingTypes = new List<String>();
        public MeetingAccessorFakes()
        {
            _meetingTypes.Add("AA");
            _meetingTypes.Add("AL");
            _meetingTypes.Add("AV");
            _meetings.Add(new Meeting()
            {
                MeetingID = 0,
                MeetingName = "Example1",
                MeetingType = "AA",
                MeetingDescription = "Example Description",
                MeetingAddress = "Example address",
                MeetingFrequency = "Example frequency",
                StartTime = new TimeOnly(12, 30),
                EndTime = new TimeOnly(13, 0),
                MeetingDay = "09/12/2002",
                MaxCapacity = 15,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true,
                SponsorID = 0,
                Notes = "None",
            });
            _meetings.Add(new Meeting
            {
                MeetingID = 200,
                MeetingName = "Name2",
                MeetingType = "AV",
                MeetingAddress = "Address2",
                MaxCapacity = 5,
                Limitations = "Some",
                MeetingDay = "10/15/2026",
                MeetingDescription = "description2",
                MeetingFrequency = "once",
                StartTime = TimeOnly.MinValue,
                EndTime = TimeOnly.MaxValue,
                Active = true,
                SponsorID = 100000,
                Notes = "No notes"
            });

            _meetings.Add(new Meeting
            {
                MeetingID = 300,
                MeetingName = "Name3",
                MeetingType = "AL",
                MeetingAddress = "Address3",
                MaxCapacity = 20,
                Limitations = "All",
                MeetingDay = "06/05/2026",
                MeetingDescription = "description3",
                MeetingFrequency = "weekly",
                StartTime = TimeOnly.MinValue,
                EndTime = TimeOnly.MaxValue,
                Active = true,
                SponsorID = 100000,
                Notes = "No notes"
            });

            _meetings.Add(new Meeting
            {
                MeetingID = 400,
                MeetingName = "Name4",
                MeetingType = "AA",
                MeetingAddress = "Address3",
                MaxCapacity = 20,
                Limitations = "All",
                MeetingDay = "06/04/2026",
                MeetingDescription = "description3",
                MeetingFrequency = "weekly",
                StartTime = TimeOnly.MinValue,
                EndTime = TimeOnly.MaxValue,
                Active = true,
                SponsorID = 100000,
                Notes = "No notes"
            });

            _meetings.Add(new Meeting
            {
                MeetingID = 500,
                MeetingName = "Name4",
                MeetingType = "AA",
                MeetingAddress = "Address3",
                MaxCapacity = 20,
                Limitations = "All",
                MeetingDay = "06/04/2026",
                MeetingDescription = "description3",
                MeetingFrequency = "weekly",
                StartTime = TimeOnly.MinValue,
                EndTime = TimeOnly.MaxValue,
                Active = false,
                SponsorID = 100000,
                Notes = "No notes"
            });
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/09/2026
        /// Summary: A method to imitate the deactivation of a feature.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int DeactivateMeetingByID(int id)
        {
            Meeting meetings = null;

            foreach (var meeting in _meetings)
            {
                if (meeting.MeetingID == id)
                {
                    meetings = meeting;
                }
            }
            if (meetings == null)
            {
                throw new ArgumentException("No meetings by that ID exist.");
            }

            meetings.Active = false;

            return meetings.MeetingID;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 01/28/2026
        /// Summary: The class for imitating the insert functionality for meetings.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 01/28/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int InsertMeeting(Meeting meeting)
        {
            if (meeting.MeetingID <= 0)
            {
                throw new ApplicationException();
            }


            _meetings.Add(new Meeting()
            {
                MeetingID = meeting.MeetingID,
                MeetingName = meeting.MeetingName,
                MeetingType = meeting.MeetingType,
                MeetingDescription = meeting.MeetingDescription,
                Limitations = meeting.Limitations,
                MeetingAddress = meeting.MeetingAddress,
                MeetingFrequency = meeting.MeetingFrequency,
                StartTime = meeting.StartTime,
                EndTime = meeting.EndTime,
                MeetingDay = meeting.MeetingDay,
                MaxCapacity = meeting.MaxCapacity,
                SponsorID = meeting.SponsorID,
                Notes = meeting.Notes,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

            return meeting.MeetingID;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/5/2026
        /// Summary: The class for imitating the selection of all MeetingTypes.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/5/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<string> SelectAllMeetingTypes()
        {
            List<string> meetingTypes = new List<string>();
            foreach (var type in _meetingTypes)
            {
                meetingTypes.Add(type);
            }
            if (meetingTypes == null)
            {
                throw new ArgumentException("No meeting types");
            }
            return meetingTypes;
        }

        /// Created: 2/9/2026
        /// Summary: A method for imitating selecting a single meeting by its ID.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        public Meeting SelectAMeetingByID(int id)
        {
            Meeting meetings = null;

            foreach (var meeting in _meetings)
            {
                if (meeting.MeetingID == id)
                {
                    meetings = meeting;
                }
            }
            if (meetings == null)
            {
                throw new ArgumentException("No meetings by that ID exist.");
            }

            return meetings;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Updates one of the meetings
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateMeeting(Meeting oldMeeting, Meeting newMeeting)
        {
            int result = 0;

            for (int i = 0; i < _meetings.Count; i++)
            {
                if (oldMeeting.MeetingID == _meetings[i].MeetingID)
                {
                    _meetings[i] = newMeeting;
                    result = 1;
                }
            }
            if (result == 0)
            {
                throw new Exception("Failed to update");
            }

            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Retrieves meetings by their active status
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Meeting> SelectMeetingsByActive(bool active = true)
        {
            List<Meeting> activeMeetings = new List<Meeting>();

            for (int i = 0; i < _meetings.Count; i++)
            {
                if (_meetings[i].Active == active)
                {
                    activeMeetings.Add(_meetings[i]);
                }
            }

            return activeMeetings;
        }
    }
}
