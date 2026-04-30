using DataDomain;
using System.Collections.Generic;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Data access interface for AnnouncementSubscription operations.
    ///          CRS-SR-42 (Subscribe for Announcements).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IAnnouncementSubscriptionAccessor
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Inserts or reactivates a subscription for a user/group pair.
        ///          Calls sp_insert_announcement_subscription.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int InsertSubscription(string userID, string GroupsName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Soft-deletes a subscription (Active = 0).
        ///          Calls sp_deactivate_announcement_subscription.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int DeactivateSubscription(string userID, string GroupsName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active subscriptions for a user.
        ///          Calls sp_select_subscriptions_by_user.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<AnnouncementSubscription> SelectSubscriptionsByUser(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all distinct GroupsName values from Announcement.
        ///          Calls sp_select_announcement_groups.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<string> SelectAnnouncementGroups();
    }
}