using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 01/26/2026
    /// Summary: The course Annnouncement Interface
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Added SelectAnnouncements to back the list page and
    ///                   the sidebar "recent announcements" feature.
    ///                   CRS-SP-63 / CRS-SP-64.
    /// </summary>
    public interface IAnnouncementAccessor
    {
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Inserts a new Course Announcement
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int InsertAnnouncement(
            string announcementTitle,
            string announcementDetails,
            string announcementType,
            string importance,
            string location,
            DateTime? beginDisplayAt,
            DateTime? endDisplayAt,
            DateTime? importantDateTime,
            string groupsName
            );

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Updates an existing Course Announcement by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int UpdateAnnouncement(
            // Record Search Key
            string announcementID,

            // Existing Values
            string announcementTitle,
            string announcementDetails,
            string announcementType,
            string importance,
            string location,
            DateTime? beginDisplayAt,
            DateTime? endDisplayAt,
            DateTime? importantDateTime,
            string groupsName,

            // New Values
            string newAnnouncementTitle,
            string newAnnouncementDetails,
            string newAnnouncementType,
            string newImportance,
            string newLocation,
            DateTime? newBeginDisplayAt,
            DateTime? newEndDisplayAt,
            DateTime? newImportantDateTime,
            string newGroupsName
            );

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/09/2026
        /// Summary: Selects an existing Course Announcement by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/09/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Announcement SelectAnnouncementByID(string announcementID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Selects announcements ordered most recent first
        ///                     (BeginDisplayAt DESC). When activeOnly is true,
        ///                     only rows currently within their display window
        ///                     are returned.
        ///                     Calls: sp_select_announcements.
        ///                     CRS-SP-63 — View announcement list
        ///                     CRS-SP-64 — Sidebar recent announcements.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        List<Announcement> SelectAnnouncements(bool activeOnly);
    }
}
