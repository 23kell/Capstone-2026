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
        public bool Subscribe(string userID, string Addressees)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException(
                    "UserID cannot be null or empty.", nameof(userID));
            if (string.IsNullOrWhiteSpace(Addressees))
                throw new ArgumentException(
                    "Addressees cannot be null or empty.", nameof(Addressees));
            if (Addressees.Length > 50)
                throw new ArgumentException(
                    "Addressees cannot exceed 50 characters.", nameof(Addressees));

            try
            {
                return 1 == _accessor.InsertSubscription(userID, Addressees);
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
        public bool Unsubscribe(string userID, string Addressees)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ArgumentException(
                    "UserID cannot be null or empty.", nameof(userID));
            if (string.IsNullOrWhiteSpace(Addressees))
                throw new ArgumentException(
                    "Addressees cannot be null or empty.", nameof(Addressees));

            try
            {
                return 1 == _accessor.DeactivateSubscription(userID, Addressees);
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