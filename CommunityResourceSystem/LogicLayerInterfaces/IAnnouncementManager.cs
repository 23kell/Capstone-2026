using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 01/26/2026
    /// Summary: The Course Announcement Manager Class Interface
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Added GetAnnouncements and GetRecentAnnouncements to
    ///                   back the AnnouncementListPage and the sidebar "recent
    ///                   announcements" feature. Existing methods unchanged.
    ///                   CRS-SP-63 / CRS-SP-64.
    /// </summary>
    public interface IAnnouncementManager
    {
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Interface for adding a new Course Announcement
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int AddAnnouncement(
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
        /// Summary: Interface for editing an existing Course Announcement
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int EditAnnouncement(
            string announcementID,

            string announcementTitle,
            string announcementDetails,
            string announcementType,
            string importance,
            string location,
            DateTime? beginDisplayAt,
            DateTime? endDisplayAt,
            DateTime? importantDateTime,
            string groupsName,

            string newAnnouncementTitle,
            string newAnnouncementDetails,
            string newAnnouncemntType,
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
        /// Summary: Interface for selecting an existing Course Announcement by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/09/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Announcement GetAnnouncementByID(string announcementID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns announcements ordered most recent first.
        ///                     When activeOnly is true, only announcements
        ///                     currently within their display window are returned.
        ///                     Backs the CRS-SP-63 AnnouncementListPage.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        List<Announcement> GetAnnouncements(bool activeOnly);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns up to `take` currently-active announcements
        ///                     ordered most recent first. Convenience helper for
        ///                     the sidebar "recent announcements" feature.
        ///                     CRS-SP-64.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="take">Maximum number of announcements to return. Values
        /// less than 1 are treated as 1.</param>
        List<Announcement> GetRecentAnnouncements(int take);
    }
}
