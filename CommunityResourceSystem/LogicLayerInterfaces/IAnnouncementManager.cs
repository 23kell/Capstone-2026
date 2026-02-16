using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Robert Biggart
    /// Created: 01/26/2026
    /// Summary: The Course Announcement Manager Class Interface
    /// Last Updated By: Robert Biggart
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IAnnouncementManager
    {
        /// <summary>
        /// Creator: Robert Biggart
        /// Created: 01/26/2026
        /// Summary: Interface for adding a new Course Announcement
        /// Last Updated By: Robert Biggart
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
            string addressees
            );


        /// <summary>
        /// Creator: Robert Biggart
        /// Created: 01/26/2026
        /// Summary: Interface for editing an existing Course Announcement
        /// Last Updated By: Robert Biggart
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
            string addressees,

            string newAnnouncementTitle,
            string newAnnouncementDetails,
            string newAnnouncemntType,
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
        /// Summary: Interface for selecting an existing Course Announcement by its ID.
        /// Last Updated By: Robert Biggart
        /// Last Updated: 02/09/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Announcement GetAnnouncementByID(string announcementID);
    }
}
