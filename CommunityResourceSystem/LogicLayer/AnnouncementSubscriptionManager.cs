using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Logic layer manager for AnnouncementSubscription operations.
    ///          CRS-SR-42 (Subscribe for Announcements).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class AnnouncementSubscriptionManager : IAnnouncementSubscriptionManager
    {
        private readonly IAnnouncementSubscriptionAccessor _accessor;

        public AnnouncementSubscriptionManager()
        {
            _accessor = new AnnouncementSubscriptionAccessor();
        }

        public AnnouncementSubscriptionManager(IAnnouncementSubscriptionAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Subscribes a user to an announcement group.
        ///          Validates both arguments before calling the accessor.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool Subscribe(string userID, string GroupsName)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException(
                    "UserID cannot be null or empty.", nameof(userID));
            if (string.IsNullOrWhiteSpace(GroupsName))
                throw new ArgumentException(
                    "GroupsName cannot be null or empty.", nameof(GroupsName));
            if (GroupsName.Length > 50)
                throw new ArgumentException(
                    "GroupsName cannot exceed 50 characters.", nameof(GroupsName));

            try
            {
                return 1 == _accessor.InsertSubscription(userID, GroupsName);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Failed to save subscription preference.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Unsubscribes a user from an announcement group.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool Unsubscribe(string userID, string GroupsName)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException(
                    "UserID cannot be null or empty.", nameof(userID));
            if (string.IsNullOrWhiteSpace(GroupsName))
                throw new ArgumentException(
                    "GroupsName cannot be null or empty.", nameof(GroupsName));

            try
            {
                return 1 == _accessor.DeactivateSubscription(userID, GroupsName);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Failed to remove subscription preference.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active subscriptions for a user.
        ///          Returns empty list (not null) when user has no subscriptions.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<AnnouncementSubscription> GetSubscriptionsByUser(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException(
                    "UserID cannot be null or empty.", nameof(userID));

            try
            {
                return _accessor.SelectSubscriptionsByUser(userID)
                       ?? new List<AnnouncementSubscription>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Failed to retrieve subscriptions.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all available announcement group names.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<string> GetAvailableGroups()
        {
            try
            {
                return _accessor.SelectAnnouncementGroups()
                       ?? new List<string>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "Failed to retrieve announcement groups.", ex);
            }
        }
    }
}