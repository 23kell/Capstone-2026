using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
namespace LogicLayer
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 01/26/2026
    /// Summary: The Course Announcement Manager Class
    /// Last Updated By: Former Team Member
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class AnnouncementManager : IAnnouncementManager
    {
        private IAnnouncementAccessor _announcementAccessor;

        public AnnouncementManager()
        {
            _announcementAccessor = new AnnouncementAccessor();
        }


        public AnnouncementManager(IAnnouncementAccessor announcementAccessor)
        {
            _announcementAccessor = announcementAccessor;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Method for adding a new Course Announcement
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddAnnouncement(
            string announcementTitle,
            string announcementDetails,
            string announcementType,
            string importance,
            string location,
            DateTime? beginDisplayAt,
            DateTime? endDisplayAt,
            DateTime? importantDateTime,
            string groupsName
            )
        {
            int rows = 0;

            try
            {
                // Title
                if (string.IsNullOrWhiteSpace(announcementTitle))
                {
                    throw new ArgumentException("AnnouncementTitle is required", nameof(announcementTitle));
                }
                if (announcementTitle.Length > 100)
                {
                    throw new ArgumentOutOfRangeException("AnnouncementTitle is too long", nameof(announcementTitle));
                }

                // Announcement Details: Per your note, no validation needed as it defaults to empty string/Text.

                // Type
                if (string.IsNullOrWhiteSpace(announcementType))
                {
                    throw new ArgumentException("AnnouncementType is required", nameof(announcementType));
                }
                if (announcementType.Length > 50)
                {
                    throw new ArgumentOutOfRangeException("AnnouncementType is too long", nameof(announcementType));
                }

                // Importance
                if (string.IsNullOrWhiteSpace(importance))
                {
                    throw new ArgumentException("Importance is required", nameof(importance));
                }
                if (importance.Length > 20)
                {
                    throw new ArgumentOutOfRangeException("Importance is too long", nameof(importance));
                }

                // Location
                if (string.IsNullOrWhiteSpace(location))
                {
                    throw new ArgumentException("Location is required", nameof(location));
                }
                if (location.Length > 100)
                {
                    throw new ArgumentOutOfRangeException("Location is too long", nameof(location));
                }

                // GroupsName (Nullable check)
                if (groupsName != null && groupsName.Length > 50)
                {
                    throw new ArgumentOutOfRangeException("GroupsName is too long", nameof(groupsName));
                }

                // Date Validation
                if (beginDisplayAt.HasValue && endDisplayAt.HasValue)
                {
                    if (endDisplayAt < beginDisplayAt)
                    {
                        throw new ArgumentOutOfRangeException(nameof(endDisplayAt), "EndDisplayAt must be after BeginDisplayAt");
                    }
                }

                if (importantDateTime.HasValue && beginDisplayAt.HasValue)
                {
                    if (importantDateTime < beginDisplayAt)
                    {
                        throw new ArgumentOutOfRangeException(nameof(importantDateTime), "ImportantDateTime must be after BeginDisplayAt");
                    }
                }

                if (endDisplayAt.HasValue && importantDateTime.HasValue)
                {
                    if (endDisplayAt < importantDateTime)
                    {
                        throw new ArgumentOutOfRangeException(nameof(importantDateTime), "ImportantDateTime must be before EndDisplayAt");
                    }
                }

                // Attempts to insert record
                rows = _announcementAccessor.InsertAnnouncement(
                    announcementTitle,
                    announcementDetails,
                    announcementType,
                    importance,
                    location,
                    beginDisplayAt,
                    endDisplayAt,
                    importantDateTime,
                    groupsName
                    );
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Importance='{importance}' Length={importance?.Length}");

                throw new ApplicationException("Failed to Add Announcement", ex);
            }

            return rows;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: Method for updating an existing Announcement
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int EditAnnouncement(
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
            string newAnnouncementType,
            string newImportance,
            string newLocation,
            DateTime? newBeginDisplayAt,
            DateTime? newEndDisplayAt,
            DateTime? newImportantDateTime,
            string newGroupsName)
        {
            int rows = 0;

            try
            {

                // Title
                if (string.IsNullOrWhiteSpace(newAnnouncementTitle))
                {
                    throw new ArgumentException("AnnouncementTitle is required", nameof(newAnnouncementTitle));
                }
                if (newAnnouncementTitle.Length > 100)
                {
                    throw new ArgumentOutOfRangeException("AnnouncementTitle is too long", nameof(newAnnouncementTitle));
                }

                // Announcement Details: Per your note, no validation needed as it defaults to empty string/Text.

                // Type
                if (string.IsNullOrWhiteSpace(newAnnouncementType))
                {
                    throw new ArgumentException("AnnouncementType is required", nameof(newAnnouncementType));
                }
                if (newAnnouncementType.Length > 50)
                {
                    throw new ArgumentOutOfRangeException("AnnouncementType is too long", nameof(newAnnouncementType));
                }

                // Importance
                if (string.IsNullOrWhiteSpace(newImportance))
                {
                    throw new ArgumentException("Importance is required", nameof(newImportance));
                }
                if (newImportance.Length > 20)
                {
                    throw new ArgumentOutOfRangeException("Importance is too long", nameof(newImportance));
                }

                // Location
                if (string.IsNullOrWhiteSpace(newLocation))
                {
                    throw new ArgumentException("Location is required", nameof(newLocation));
                }
                if (newLocation.Length > 100)
                {
                    throw new ArgumentOutOfRangeException("Location is too long", nameof(newLocation));
                }

                // GroupsName (Nullable check)
                if (newGroupsName != null && newGroupsName.Length > 50)
                {
                    throw new ArgumentOutOfRangeException("GroupsName is too long", nameof(newGroupsName));
                }

                // Date Validation
                if (newBeginDisplayAt.HasValue && newEndDisplayAt.HasValue)
                {
                    if (newEndDisplayAt < newBeginDisplayAt)
                    {
                        throw new ArgumentOutOfRangeException(nameof(newEndDisplayAt), "EndDisplayAt must be after BeginDisplayAt");
                    }
                }

                if (newImportantDateTime.HasValue && newBeginDisplayAt.HasValue)
                {
                    if (newImportantDateTime < newBeginDisplayAt)
                    {
                        throw new ArgumentOutOfRangeException(nameof(newImportantDateTime), "ImportantDateTime must be after BeginDisplayAt");
                    }
                }

                if (newEndDisplayAt.HasValue && newImportantDateTime.HasValue)
                {
                    if (newEndDisplayAt < newImportantDateTime)
                    {
                        throw new ArgumentOutOfRangeException(nameof(newImportantDateTime), "ImportantDateTime must be before EndDisplayAt");
                    }
                }


                rows = _announcementAccessor.UpdateAnnouncement(
                    announcementID,

                    announcementTitle,
                    announcementDetails,
                    announcementType,
                    importance,
                    location,
                    beginDisplayAt,
                    endDisplayAt,
                    importantDateTime,
                    groupsName,

                    newAnnouncementTitle,
                    newAnnouncementDetails,
                    newAnnouncementType,
                    newImportance,
                    newLocation,
                    newBeginDisplayAt,
                    newEndDisplayAt,
                    newImportantDateTime,
                    newGroupsName
                    );
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to Update Announcement", ex);
            }

            return rows;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/09/2026
        /// Summary: Method for selecting an existing Course Announcement by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/09/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Announcement GetAnnouncementByID(string announcementID)
        {
            Announcement announcement = null;

            try
            {
                announcement = _announcementAccessor.SelectAnnouncementByID(announcementID);
                // DEBUG
                // Handles an empty set
                if (announcement == null)
                {
                    throw new ApplicationException("Announcement not found");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Announcement not found", ex);
            }

            return announcement;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns announcements ordered most recent first.
        ///                     When activeOnly is true, only announcements
        ///                     currently within their display window are returned.
        ///                     Wraps the accessor call in Former Team Member's standard
        ///                     try/catch -> ApplicationException pattern for
        ///                     consistency with the existing methods in this
        ///                     class.
        ///                     CRS-SP-63 — View announcement list.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<Announcement> GetAnnouncements(bool activeOnly)
        {
            List<Announcement> results;

            try
            {
                results = _announcementAccessor.SelectAnnouncements(activeOnly);

                // Defensive: accessor should never return null, but guard anyway.
                if (results == null)
                {
                    results = new List<Announcement>();
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve announcements", ex);
            }

            return results;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns up to `take` currently-active announcements
        ///                     ordered most recent first. Uses GetAnnouncements
        ///                     internally with activeOnly = true, then applies
        ///                     a Take projection.
        ///
        ///                     Values of `take` less than 1 are silently
        ///                     normalized to 1 — callers asking for zero or
        ///                     negative counts almost certainly mean "at least
        ///                     one" and the sidebar caller supplies a literal
        ///                     constant anyway.
        ///                     CRS-SP-64 — Sidebar recent announcements.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<Announcement> GetRecentAnnouncements(int take)
        {
            if (take < 1) take = 1;

            List<Announcement> all;

            try
            {
                all = GetAnnouncements(activeOnly: true);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve recent announcements", ex);
            }

            return all.Take(take).ToList();
        }

    }
}
