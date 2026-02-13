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

    }
}
