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
    /// Creator: Former Team Member
    /// Created: 01/26/2026
    /// Summary: Fake Data for the Course Announcements
    /// Last Updated By: Former Team Member
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class AnnouncementAccessorFake : IAnnouncementAccessor
    {

        List<Announcement> _announcements = new List<Announcement>();


        public AnnouncementAccessorFake()
        {
            // Fake announcemennt 1
            _announcements.Add(new Announcement
            {
                AnnouncementID = "dddddddd-dddd-dddd-dddd-dddddddddddd",
                AnnouncementTitle = "Faked Announcement 1",
                AnnouncementDetails = "Details of Faked Announcement 1",
                AnnouncementType = "Cancellation",
                Importance = "High",
                Location = "Cedar Rapids, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Iowa City Group 1",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
                AnnouncementTitle = "Faked Announcement 2",
                AnnouncementDetails = "Details of Faked Announcement 2",
                AnnouncementType = "General",
                Importance = "Medium",
                Location = "Iowa City, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "All Students",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                AnnouncementTitle = "Faked Announcement 3",
                AnnouncementDetails = "Details of Faked Announcement 3",
                AnnouncementType = "Update",
                Importance = "Low",
                Location = "Coralville, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 3",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "cccccccc-cccc-cccc-cccc-cccccccccccc",
                AnnouncementTitle = "Faked Announcement 4",
                AnnouncementDetails = "Details of Faked Announcement 4",
                AnnouncementType = "Reminder",
                Importance = "High",
                Location = "Dubuque, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 1",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "dddddddd-dddd-dddd-dddd-ddddddddddd1",
                AnnouncementTitle = "Faked Announcement 5",
                AnnouncementDetails = "Details of Faked Announcement 5",
                AnnouncementType = "Event",
                Importance = "Medium",
                Location = "Waterloo, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 1",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee",
                AnnouncementTitle = "Faked Announcement 6",
                AnnouncementDetails = "Details of Faked Announcement 6",
                AnnouncementType = "Cancellation",
                Importance = "Low",
                Location = "Cedar Rapids, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "ffffffff-ffff-ffff-ffff-ffffffffffff",
                AnnouncementTitle = "Faked Announcement 7",
                AnnouncementDetails = "Details of Faked Announcement 7",
                AnnouncementType = "General",
                Importance = "High",
                Location = "Des Moines, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "11111111-1111-1111-1111-111111111111",
                AnnouncementTitle = "Faked Announcement 8",
                AnnouncementDetails = "Details of Faked Announcement 8",
                AnnouncementType = "Update",
                Importance = "Medium",
                Location = "Ames, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "22222222-2222-2222-2222-222222222222",
                AnnouncementTitle = "Faked Announcement 9",
                AnnouncementDetails = "Details of Faked Announcement 9",
                AnnouncementType = "Reminder",
                Importance = "Low",
                Location = "Iowa City, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "33333333-3333-3333-3333-333333333333",
                AnnouncementTitle = "Faked Announcement 10",
                AnnouncementDetails = "Details of Faked Announcement 10",
                AnnouncementType = "Event",
                Importance = "High",
                Location = "Council Bluffs, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "44444444-4444-4444-4444-444444444444",
                AnnouncementTitle = "Faked Announcement 11",
                AnnouncementDetails = "Details of Faked Announcement 11",
                AnnouncementType = "General",
                Importance = "Medium",
                Location = "Cedar Falls, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "55555555-5555-5555-5555-555555555555",
                AnnouncementTitle = "Faked Announcement 12",
                AnnouncementDetails = "Details of Faked Announcement 12",
                AnnouncementType = "Update",
                Importance = "Low",
                Location = "Sioux City, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "66666666-6666-6666-6666-666666666666",
                AnnouncementTitle = "Faked Announcement 13",
                AnnouncementDetails = "Details of Faked Announcement 13",
                AnnouncementType = "Reminder",
                Importance = "High",
                Location = "Burlington, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "77777777-7777-7777-7777-777777777777",
                AnnouncementTitle = "Faked Announcement 14",
                AnnouncementDetails = "Details of Faked Announcement 14",
                AnnouncementType = "Event",
                Importance = "Medium",
                Location = "Fort Dodge, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "88888888-8888-8888-8888-888888888888",
                AnnouncementTitle = "Faked Announcement 15",
                AnnouncementDetails = "Details of Faked Announcement 15",
                AnnouncementType = "Cancellation",
                Importance = "Low",
                Location = "Marshalltown, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "99999999-9999-9999-9999-999999999999",
                AnnouncementTitle = "Faked Announcement 16",
                AnnouncementDetails = "Details of Faked Announcement 16",
                AnnouncementType = "General",
                Importance = "High",
                Location = "Mason City, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "aaaaaaaa-1111-aaaa-1111-aaaaaaaa1111",
                AnnouncementTitle = "Faked Announcement 17",
                AnnouncementDetails = "Details of Faked Announcement 17",
                AnnouncementType = "Update",
                Importance = "Medium",
                Location = "Ottumwa, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "bbbbbbbb-2222-bbbb-2222-bbbbbbbb2222",
                AnnouncementTitle = "Faked Announcement 18",
                AnnouncementDetails = "Details of Faked Announcement 18",
                AnnouncementType = "Reminder",
                Importance = "Low",
                Location = "Muscatine, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "cccccccc-3333-cccc-3333-cccccccc3333",
                AnnouncementTitle = "Faked Announcement 19",
                AnnouncementDetails = "Details of Faked Announcement 19",
                AnnouncementType = "Event",
                Importance = "High",
                Location = "Clinton, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "dddddddd-4444-dddd-4444-dddddddd4444",
                AnnouncementTitle = "Faked Announcement 20",
                AnnouncementDetails = "Details of Faked Announcement 20",
                AnnouncementType = "General",
                Importance = "Medium",
                Location = "Grinnell, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
            _announcements.Add(new Announcement
            {
                AnnouncementID = "eeeeeeee-5555-eeee-5555-eeeeeeee5555",
                AnnouncementTitle = "Faked Announcement 21",
                AnnouncementDetails = "Details of Faked Announcement 21",
                AnnouncementType = "Update",
                Importance = "Low",
                Location = "Pella, IA",
                BeginDisplayAt = new DateTime(2025, 1, 1, 10, 0, 0),
                EndDisplayAt = new DateTime(2025, 1, 8, 22, 0, 0),
                ImportantDateTime = new DateTime(2025, 1, 2, 11, 0, 0),
                GroupsName = "Class 2",
            });
        }


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Creates a new Course Announcement Fake
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/01/2026
        /// What Was Changed: Updated Parameters and Fake Announcment
        /// </summary>
        public int InsertAnnouncement(string announcementTitle, string announcementDetails, string announcementType, string importance, string location, DateTime? beginDisplayAt, DateTime? endDisplayAt, DateTime? importantDateTime, string groupsName)
        {
            int result = 0;

            // Create new announcement
            var newAnnouncement = new Announcement
            {
                AnnouncementID = Guid.NewGuid().ToString(),
                AnnouncementTitle = announcementTitle,
                AnnouncementDetails = announcementDetails,
                AnnouncementType = announcementType,
                Importance = importance,
                Location = location,
                BeginDisplayAt = beginDisplayAt,
                EndDisplayAt = endDisplayAt,
                ImportantDateTime = importantDateTime
            };

            _announcements.Add(newAnnouncement);

            // In the fake accessor, return 1 for success (rows affected)
            result = 1;
            return result;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/09/2026
        /// Summary: Selects an existing Course Announcement fake by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/09/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Announcement SelectAnnouncementByID(string id)
        {
            return _announcements.Find(annoucement => annoucement.AnnouncementID == id);
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Selects all existing Course Announcement Fakes
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public IEnumerable<Announcement> SelectAllAnnouncements()
        {
            return _announcements;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Updates an existing Course Announcement Fake by its ID
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateAnnouncement(string announcementID, string announcementTitle, string announcementDetails, string announcementType, string importance, string location, DateTime? beginDisplayAt, DateTime? endDisplayAt, DateTime? importantDateTime, string groupsName, string newAnnouncementTitle, string newAnnouncementDetails, string newAnnouncementType, string newImportance, string newLocation, DateTime? newBeginDisplayAt, DateTime? newEndDisplayAt, DateTime? newImportantDateTime, string newGroupsName)
        {
            int rows = 0;

            foreach (Announcement announcement in _announcements)
            {
                // Checks if the current announcement data matches the old announcememnt data
                if (
                        announcement.AnnouncementID == announcementID
                        && announcement.AnnouncementTitle == announcementTitle
                        && announcement.AnnouncementDetails == announcementDetails
                        && announcement.AnnouncementType == announcementType
                        && announcement.Importance == importance
                        && announcement.Location == location
                        && announcement.BeginDisplayAt == beginDisplayAt
                        && announcement.EndDisplayAt == endDisplayAt
                        && announcement.ImportantDateTime == importantDateTime
                        && announcement.GroupsName == groupsName
                    )
                {

                    // update rows affected
                    rows++;

                    // And update the announcement
                    announcement.AnnouncementTitle = newAnnouncementTitle;
                    announcement.AnnouncementDetails = newAnnouncementDetails;
                    announcement.AnnouncementType = newAnnouncementType;
                    announcement.Importance = newImportance;
                    announcement.Location = newLocation;
                    announcement.BeginDisplayAt = newBeginDisplayAt;
                    announcement.EndDisplayAt = newEndDisplayAt;
                    announcement.ImportantDateTime = newImportantDateTime;
                    announcement.GroupsName = newGroupsName;

                    break;
                }
            }

            // Returns the number of rows affected
            return rows;

        }
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Updates an existing Course Announcement Fake by its Group Name
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateAnnouncementByGroupsName()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns announcements from the seeded _announcements
        ///                     list ordered most recent first. When activeOnly is
        ///                     true, only rows currently within their display
        ///                     window are returned (mirrors sp_select_announcements).
        ///                     CRS-SP-63 / CRS-SP-64.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<Announcement> SelectAnnouncements(bool activeOnly)
        {
            DateTime now = DateTime.Now;

            IEnumerable<Announcement> query = _announcements;

            if (activeOnly)
            {
                query = query.Where(a =>
                    (!a.BeginDisplayAt.HasValue || a.BeginDisplayAt.Value <= now) &&
                    (!a.EndDisplayAt.HasValue || a.EndDisplayAt.Value >= now));
            }

            return query
                .OrderByDescending(a => a.BeginDisplayAt ?? DateTime.MinValue)
                .ToList();
        }

    }
}