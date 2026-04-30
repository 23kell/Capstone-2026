using DataDomain;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Logic layer interface for AnnouncementSubscription operations.
    ///          CRS-SR-42 (Subscribe for Announcements).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IAnnouncementSubscriptionManager
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Subscribes a user to an announcement group.
        ///          Maps to CRS-SR-42 Normal Flow step 3 (system saves preferences).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool Subscribe(string userID, string GroupsName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Unsubscribes a user from an announcement group.
        ///          Maps to CRS-SR-42 Alternative Flow: recipient changes preferences.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool Unsubscribe(string userID, string GroupsName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active subscriptions for a user.
        ///          Used to display the user's current subscription preferences.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<AnnouncementSubscription> GetSubscriptionsByUser(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all available announcement group names.
        ///          Used to populate the group selection list on the subscription page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<string> GetAvailableGroups();
    }
}