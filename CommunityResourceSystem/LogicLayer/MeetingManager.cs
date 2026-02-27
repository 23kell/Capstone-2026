using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayerInterfaces;
using DataDomain;
using DataAccessLayer;
using DataAccessInterfaces;
using System.Linq;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 01/28/2026
    /// Summary: The manager class for the meeting object.
    /// Last updated by: Lawson Brandenburg
    /// Last updated: 01/28/2026
    /// Changes: Initial Creation.
    /// </summary>
    public class MeetingManager : IMeetingManager
    {
        private IMeetingAccessor _meetingAccessor;
        public MeetingManager()
        {
            _meetingAccessor = new MeetingAccessor();
        }

        public MeetingManager(IMeetingAccessor meetingAccessor)
        {
            _meetingAccessor = meetingAccessor;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 01/28/2026
        /// Summary: A method which takes in a meeting and attempts to insert it
        /// into the database then returns the ID if successful or throws
        /// an exception is unsuccessful
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 01/28/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int AddMeeting(Meeting meeting)
        {
            int meetingID;

            try
            {
                meetingID = _meetingAccessor.InsertMeeting(meeting);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Adding a meeting failed. ", ex);
            }

            return meetingID;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/09/2026 
        /// Summary: A method to contact the data access and deactivate a meeting.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int DeactivateMeetingByID(int id)
        {
            int rows;

            try
            {
                rows = _meetingAccessor.DeactivateMeetingByID(id);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Deactivating a meeting failed.");
            }
            return rows;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/5/2026
        /// Summary: A method which returns a list of strings containing all meeting types.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/5/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<string> GetAllMeetingTypes()
        {
            List<String> meetingTypes;

            try
            {
                meetingTypes = _meetingAccessor.SelectAllMeetingTypes();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Selecting all meeting types failed. " + ex);
            }
            return meetingTypes;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/8/2026
        /// Summary: A method for talking to the accessor to get a meeting by ID and pass it back.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/8/2026
        /// Changes: Initial Creation.
        /// </summary>
        public Meeting GetAMeetingByID(int id)
        {
            Meeting meeting;

            try
            {
                meeting = _meetingAccessor.SelectAMeetingByID(id);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Selecting a meeting by id failed. " + ex);
            }

            return meeting;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Gets all meetings by their active status using an IMeetingAccessor
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Meeting> GetMeetingsByActive(bool active = true)
        {
            List<Meeting> meetings = null;

            try
            {
                meetings = _meetingAccessor.SelectMeetingsByActive(active);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Meetings not found", ex);
            }

            return meetings;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Updates a meeting
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditMeeting(Meeting oldMeeting, Meeting newMeeting)
        {
            bool result = false;

            try
            {
                result = (1 == _meetingAccessor.UpdateMeeting(oldMeeting, newMeeting));
                if (result == false)
                {
                    throw new ApplicationException("Update failed, bad data or data already altered.");
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Update Failed.", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/19/2026
        /// Summary: Sorts meetings by dates in an ascending order
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/19/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Meeting> SortMeetingsByDateAscending(List<Meeting> meetings)
        {
            List<Meeting> sortedMeetings = new List<Meeting>();
            if (meetings.Count <= 0)
            {
                throw new ArgumentException("No meetings found");
            }
            else
            {
                try
                {
                    sortedMeetings = meetings.OrderBy(meeting => DateTime.Parse(meeting.MeetingDay)).ToList();
                }
                catch (Exception ex)
                {
                    throw new FormatException(ex.Message);
                }
            }
            return sortedMeetings;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/19/2026
        /// Summary: Sorts meetings by dates in a descending order
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/19/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Meeting> SortMeetingsByDateDescending(List<Meeting> meetings)
        {
            List<Meeting> sortedMeetings = new List<Meeting>();
            if (meetings.Count <= 0)
            {
                throw new ArgumentException("No meetings found");
            }
            else
            {
                try
                {
                    sortedMeetings = meetings.OrderByDescending(meeting => DateTime.Parse(meeting.MeetingDay)).ToList();
                }
                catch (Exception ex)
                {
                    throw new FormatException(ex.Message);
                }
            }
            return sortedMeetings;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/19/2026
        /// Summary: Sorts meetings by type and then by name alphabetically
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/19/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Meeting> SortMeetingsByTypeThenNameAToZ(List<Meeting> meetings, string meetingType)
        {
            List<Meeting> sortedMeetings = new List<Meeting>();
            if (meetings.Count <= 0)
            {
                throw new ArgumentException("No meetings found");
            }
            else
            {
                try
                {
                    if (GetAllMeetingTypes().Contains(meetingType))
                    {
                        sortedMeetings = meetings
                            .OrderBy(meeting => meeting.MeetingName)
                            .Where(meeting => meeting.MeetingType.Equals(meetingType))
                            .ToList();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return sortedMeetings;
        }
    }
}
