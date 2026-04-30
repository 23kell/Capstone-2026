using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Fake accessor for AnnouncementSubscription used in unit tests.
    ///          Seeds two users with existing subscriptions and a list of
    ///          available groups matching the Announcement fake data types.
    ///          CRS-SR-42 (Subscribe for Announcements).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class AnnouncementSubscriptionAccessorFake : IAnnouncementSubscriptionAccessor
    {
        private List<AnnouncementSubscription> _subscriptions;
        private List<string> _availableGroups;
        private int _nextID = 10;

        public AnnouncementSubscriptionAccessorFake()
        {
            _subscriptions = new List<AnnouncementSubscription>
            {
                new AnnouncementSubscription
                {
                    SubscriptionID = 1,
                    UserID         = "11111111-1111-1111-1111-111111111111",
                    GroupsName      = "Iowa City Group 1",
                    SubscribedAt   = new DateTime(2026, 1, 1),
                    Active         = true
                },
                new AnnouncementSubscription
                {
                    SubscriptionID = 2,
                    UserID         = "11111111-1111-1111-1111-111111111111",
                    GroupsName      = "All Students",
                    SubscribedAt   = new DateTime(2026, 1, 1),
                    Active         = true
                },
                new AnnouncementSubscription
                {
                    SubscriptionID = 3,
                    UserID         = "22222222-2222-2222-2222-222222222222",
                    GroupsName      = "Kirkwood Campus",
                    SubscribedAt   = new DateTime(2026, 2, 1),
                    Active         = true
                }
            };

            _availableGroups = new List<string>
            {
                "All Students",
                "Bobs Class",
                "Iowa City Group 1",
                "Jims Class",
                "Kirkwood Campus"
            };
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Inserts or reactivates a subscription for a user/group pair.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int InsertSubscription(string userID, string GroupsName)
        {
            var existing = _subscriptions.FirstOrDefault(
                s => s.UserID == userID && s.GroupsName == GroupsName);

            if (existing != null)
            {
                existing.Active = true;
                return 1;
            }

            _subscriptions.Add(new AnnouncementSubscription
            {
                SubscriptionID = _nextID++,
                UserID = userID,
                GroupsName = GroupsName,
                SubscribedAt = DateTime.Now,
                Active = true
            });
            return 1;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Soft-deletes a subscription (Active = false).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int DeactivateSubscription(string userID, string GroupsName)
        {
            var sub = _subscriptions.FirstOrDefault(
                s => s.UserID == userID && s.GroupsName == GroupsName && s.Active);

            if (sub == null) return 0;

            sub.Active = false;
            return 1;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Returns all active subscriptions for a given user.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<AnnouncementSubscription> SelectSubscriptionsByUser(string userID)
        {
            return _subscriptions
                .Where(s => s.UserID == userID && s.Active)
                .OrderBy(s => s.GroupsName)
                .ToList();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Returns all available announcement groups.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<string> SelectAnnouncementGroups()
        {
            return _availableGroups.OrderBy(g => g).ToList();
        }
    }
}