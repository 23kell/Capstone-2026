using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    public interface IMeetingAccessor
    {
        public int InsertMeeting(Meeting meeting);
        public List<String> SelectAllMeetingTypes();

        public Meeting SelectAMeetingByID(int id);
        public int DeactivateMeetingByID(int id);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Attempts to update a meeting with new info
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int UpdateMeeting(Meeting oldMeeting, Meeting newMeeting);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Retrieves all meetings by their active status
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<Meeting> SelectMeetingsByActive(bool active = true);

    }
}
