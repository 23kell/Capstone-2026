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
    }
}
