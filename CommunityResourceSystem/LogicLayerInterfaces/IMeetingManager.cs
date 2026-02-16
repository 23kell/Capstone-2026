using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    public interface IMeetingManager
    {
        public int AddMeeting(Meeting meeting);

        public List<String> GetAllMeetingTypes();

        public Meeting GetAMeetingByID(int id);
        public int DeactivateMeetingByID(int id);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Updates a meeting
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditMeeting(Meeting oldMeeting, Meeting newMeeting);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Gets all meetings based on their active status
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Meeting> GetMeetingsByActive(bool active = true);
    }
}
