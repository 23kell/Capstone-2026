using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Robert Biggart
    /// Created: 01/26/2026
    /// Summary: The course Annnouncement Interface
    /// Last Updated By: Robert Biggart
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IAnnouncementAccessor
    {
        /// <summary>
        /// Creator: Robert Biggart
        /// Created: 01/26/2026
        /// Summary: Inserts a new Course Announcement
        /// Last Updated By: Robert Biggart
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
            string addressees
            );

        /// <summary>
        /// Creator: Robert Biggart
        /// Created: 01/26/2026
        /// Summary: Updates an existing Course Announcement by its ID.
        /// Last Updated By: Robert Biggart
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
            string addressees,

            // New Values
            string newAnnouncementTitle,
            string newAnnouncementDetails,
            string newAnnouncementType,
            string newImportance,
            string newLocation,
            DateTime? newBeginDisplayAt,
            DateTime? newEndDisplayAt,
            DateTime? newImportantDateTime,
            string newAddressees
            );

        /// <summary>
        /// Creator: Robert Biggart
        /// Created: 02/09/2026
        /// Summary: Selects an existing Course Announcement by its ID.
        /// Last Updated By: Robert Biggart
        /// Last Updated: 02/09/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Announcement SelectAnnouncementByID(string announcementID);
    }
}
