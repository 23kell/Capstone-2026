
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: Fake implementation of IDonationDropOffTimeAccessor for testing UC-CCW-05.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/23/2026
    /// What Was Changed: 
    
    /// </summary>
    public class DonationDropOffTimeAccessorFake : IDonationDropOffTimeAccessor
    {
        public Dictionary<string, List<DonationDropOffTime>> DropOffTimesByUser { get; set; } = new();
        public Dictionary<string, DonationDropOffTime> DropOffTimeByID { get; set; } = new();
        public List<string> DeletedDropOffTimes { get; set; } = new();
        public List<DonationDropOffTime> InsertedDropOffTimes { get; set; } = new();
        public List<string> UpdatedDropOffTimes { get; set; } = new();

        public DonationDropOffTimeAccessorFake()
        {
            // Initialize with default test data using SECURE ID FORMAT
            // Format: DOT-{YYYYMMDD}-{6-random}

            var dropOffTime1 = new DonationDropOffTime
            {
                DropOffTimeID = "DOT-20250115-A1B2",
                UserID = "user1@example.com",
                DonationID = "DON-20250115-A1B2",
                DropOffDate = new DateTime(2025, 1, 20, 10, 30, 0),
                Status = "Scheduled",
                CreatedAt = new DateTime(2025, 1, 15, 10, 30, 0),
                UpdatedAt = new DateTime(2025, 1, 15, 10, 30, 0)
            };

            var dropOffTime2 = new DonationDropOffTime
            {
                DropOffTimeID = "DOT-20250120-C3D4",
                UserID = "user2@example.com",
                DonationID = "DON-20250120-C3D4",
                DropOffDate = new DateTime(2025, 1, 25, 14, 20, 0),
                Status = "Pending",
                CreatedAt = new DateTime(2025, 1, 20, 14, 20, 0),
                UpdatedAt = new DateTime(2025, 1, 20, 14, 20, 0)
            };

            var dropOffTime3 = new DonationDropOffTime
            {
                DropOffTimeID = "DOT-20250110-E5F6",
                UserID = "user3@example.com",
                DonationID = "DON-20250110-E5F6",
                DropOffDate = new DateTime(2025, 1, 15, 9, 15, 0),
                Status = "Completed",
                CreatedAt = new DateTime(2025, 1, 10, 9, 15, 0),
                UpdatedAt = new DateTime(2025, 1, 15, 9, 15, 0)
            };

            // Add to collections
            DropOffTimesByUser["user1@example.com"] = new List<DonationDropOffTime> { dropOffTime1 };
            DropOffTimesByUser["user2@example.com"] = new List<DonationDropOffTime> { dropOffTime2 };
            DropOffTimesByUser["user3@example.com"] = new List<DonationDropOffTime> { dropOffTime3 };

            DropOffTimeByID["DOT-20250115-A1B2_user1@example.com"] = dropOffTime1;
            DropOffTimeByID["DOT-20250120-C3D4_user2@example.com"] = dropOffTime2;
            DropOffTimeByID["DOT-20250110-E5F6_user3@example.com"] = dropOffTime3;
        }

        // ==================== PUBLIC HELPER METHODS FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Adds a fake drop-off time for testing
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void AddFakeDropOffTime(DonationDropOffTime dropOffTime)
        {
            if (dropOffTime == null)
            {
                throw new ArgumentNullException(nameof(dropOffTime));
            }

            string key = $"{dropOffTime.DropOffTimeID}_{dropOffTime.UserID}";
            
            // Remove existing if present
            if (DropOffTimeByID.ContainsKey(key))
            {
                DropOffTimeByID.Remove(key);
            }
            
            // Add to collections
            DropOffTimeByID[key] = dropOffTime;
            
            if (!DropOffTimesByUser.ContainsKey(dropOffTime.UserID))
            {
                DropOffTimesByUser[dropOffTime.UserID] = new List<DonationDropOffTime>();
            }
            
            var existing = DropOffTimesByUser[dropOffTime.UserID]
                .FirstOrDefault(t => t.DropOffTimeID == dropOffTime.DropOffTimeID);
            if (existing != null)
            {
                DropOffTimesByUser[dropOffTime.UserID].Remove(existing);
            }
            
            DropOffTimesByUser[dropOffTime.UserID].Add(dropOffTime);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Clears all fake data (useful for test cleanup)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void ClearFakeData()
        {
            DropOffTimesByUser.Clear();
            DropOffTimeByID.Clear();
            DeletedDropOffTimes.Clear();
            InsertedDropOffTimes.Clear();
            UpdatedDropOffTimes.Clear();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of drop-off times for verification
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int GetDropOffTimeCount()
        {
            return DropOffTimeByID.Count;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of drop-off times for a specific user
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int GetDropOffTimeCountForUser(string userID)
        {
            return DropOffTimesByUser.ContainsKey(userID) ? DropOffTimesByUser[userID].Count : 0;
        }

        // ==================== INTERFACE IMPLEMENTATION ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Selects drop-off times by user ID with secure ID handling.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>

        public List<DonationDropOffTime> SelectDropOffTimesByUserID(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            if (DropOffTimesByUser.ContainsKey(userID))
            {
                return DropOffTimesByUser[userID];
            }
            return new List<DonationDropOffTime>();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Selects drop-off time by ID with secure ID handling.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public DonationDropOffTime? SelectDropOffTimeByID(string dropOffTimeID, string userID)
        {
            if (string.IsNullOrWhiteSpace(dropOffTimeID))
            {
                throw new ArgumentNullException(nameof(dropOffTimeID));
            }

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            string key = $"{dropOffTimeID}_{userID}";
            if (DropOffTimeByID.ContainsKey(key))
            {
                return DropOffTimeByID[key];
            }
            return null;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Deletes drop-off time by ID with secure ID handling.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public int DeleteDropOffTime(string dropOffTimeID, string userID)
        {
            if (string.IsNullOrWhiteSpace(dropOffTimeID))
            {
                throw new ArgumentNullException(nameof(dropOffTimeID));
            }

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            string key = $"{dropOffTimeID}_{userID}";
            if (DropOffTimeByID.ContainsKey(key))
            {
                DeletedDropOffTimes.Add(key);
                return 1;
            }
            return 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Inserts drop-off time with secure ID generation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public int InsertDropOffTime(DonationDropOffTime dropOffTime)
        {
            if (dropOffTime == null)
            {
                throw new ArgumentNullException(nameof(dropOffTime));
            }

            // Generate secure ID if not provided
            if (string.IsNullOrEmpty(dropOffTime.DropOffTimeID))
            {
                dropOffTime.DropOffTimeID = GenerateTestDropOffTimeId();
            }

            // Set timestamps
            dropOffTime.CreatedAt = DateTime.Now;
            dropOffTime.UpdatedAt = DateTime.Now;

            InsertedDropOffTimes.Add(dropOffTime);
            
            // Add to collections
            string key = $"{dropOffTime.DropOffTimeID}_{dropOffTime.UserID}";
            DropOffTimeByID[key] = dropOffTime;
            
            if (!DropOffTimesByUser.ContainsKey(dropOffTime.UserID))
            {
                DropOffTimesByUser[dropOffTime.UserID] = new List<DonationDropOffTime>();
            }
            DropOffTimesByUser[dropOffTime.UserID].Add(dropOffTime);
            
            return 1;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Selects drop-off time by donation ID with secure ID handling.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public DonationDropOffTime? SelectDropOffTimeByDonationID(string donationID, string userID)
        {
            if (string.IsNullOrWhiteSpace(donationID))
            {
                throw new ArgumentNullException(nameof(donationID));
            }

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            return DropOffTimeByID.Values.FirstOrDefault(d => d.DonationID == donationID && d.UserID == userID);
        }

        public int UpdateDropOffTimeStatus(string dropOffTimeID, string userID, string status)
        {
            if (string.IsNullOrWhiteSpace(dropOffTimeID))
            {
                throw new ArgumentNullException(nameof(dropOffTimeID));
            }

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentNullException(nameof(status));
            }

            string key = $"{dropOffTimeID}_{userID}";
            if (DropOffTimeByID.ContainsKey(key))
            {
                DropOffTimeByID[key].Status = status;
                DropOffTimeByID[key].UpdatedAt = DateTime.Now;
                UpdatedDropOffTimes.Add(key);
                return 1;
            }
            return 0;
        }

        // ==================== SECURE ID GENERATION FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Generates a test DropOffTimeID using secure format
        ///         Format: DOT-TEST-{YYYYMMDD}-{4-random}
        ///         Shortened random for test readability but maintains format consistency
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private string GenerateTestDropOffTimeId()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();

            string datePart = DateTime.Now.ToString("yyyyMMdd");
            string randomPart = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return $"DOT-TEST-{datePart}-{randomPart}";
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Fake implementation of INotificationAccessor for testing UC-EPK-00 and UC-EPK-01.
    ///         Provides in-memory data storage and manipulation without database dependency
    ///         UPDATED: Now follows same pattern as ServiceProviderAccessorFake with helper methods
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/23/2026
    /// What Was Changed: 
    
    /// </summary>
    public class NotificationAccessorFake : INotificationAccessor
    {
        public string? CompletionNotificationResult { get; set; }
        public string? CancellationNotificationResult { get; set; }
        public string LastCompletionDonationID { get; set; } = string.Empty;
        public string LastCancellationDonationID { get; set; } = string.Empty;
        public Dictionary<string, bool> UpdatedNotifications { get; set; } = new();
        public Dictionary<string, List<Notification>> NotificationsByUser { get; set; } = new();

        public NotificationAccessorFake()
        {
            // Initialize with default test data using SECURE ID FORMAT
            // Format: NOTIF-{YYYYMMDD}-{6-random}
        }

        // ==================== PUBLIC HELPER METHODS FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Adds a fake notification for testing
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void AddFakeNotification(string userID, Notification notification)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            if (!NotificationsByUser.ContainsKey(userID))
            {
                NotificationsByUser[userID] = new List<Notification>();
            }
            NotificationsByUser[userID].Add(notification);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Clears all fake data (useful for test cleanup)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void ClearFakeData()
        {
            NotificationsByUser.Clear();
            UpdatedNotifications.Clear();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of notifications for verification
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int GetNotificationCount()
        {
            return NotificationsByUser.Values.Sum(list => list.Count);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of notifications for a specific user
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int GetNotificationCountForUser(string userID)
        {
            return NotificationsByUser.ContainsKey(userID) ? NotificationsByUser[userID].Count : 0;
        }

        // ==================== INTERFACE IMPLEMENTATION ====================

        public string? InsertCompletionNotification(string donationID)
        {
            LastCompletionDonationID = donationID;
            
            // Create a mock completion notification
            var notification = new Notification
            {
                NotificationID = CompletionNotificationResult ?? "notif-comp-123",
                UserID = "user-123",
                Title = "Donation Completed",
                Message = $"Your donation request {donationID} has been completed successfully!",
                Type = "Completion",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            
            AddNotificationToUser("user-123", notification);
            return CompletionNotificationResult;
        }

        public string? InsertCancellationNotification(string donationID)
        {
            LastCancellationDonationID = donationID;
            
            // Create a mock cancellation notification
            var notification = new Notification
            {
                NotificationID = CancellationNotificationResult ?? "notif-cancel-123",
                UserID = "user-123",
                Title = "Donation Cancelled",
                Message = $"Your donation request {donationID} has been cancelled.",
                Type = "Cancellation",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            
            AddNotificationToUser("user-123", notification);
            return CancellationNotificationResult;
        }

        public List<Notification> SelectNotificationsByUser(string userID)
        {
            if (NotificationsByUser.ContainsKey(userID))
            {
                return NotificationsByUser[userID].OrderByDescending(n => n.CreatedAt).ToList();
            }
            return new List<Notification>();
        }

        public string? InsertDonationRequestNotification(string donationID)
        {
             // Create a mock request notification
            var notification = new Notification
            {
                NotificationID = "notif-req-" + Guid.NewGuid().ToString(),
                UserID = "manager-123", // Mock manager
                Title = "Donation Request",
                Message = $"New donation request {donationID} pending approval.",
                Type = "DonationRequest",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            
            AddNotificationToUser("manager-123", notification); // Assuming manager-123 is manager
            return notification.NotificationID;
        }

        public string? InsertDonationApprovalNotification(string donationID)
        {
            // Create a mock approval notification
            var notification = new Notification
            {
                NotificationID = "notif-appr-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Donation Approved",
                Message = $"Your donation {donationID} has been approved.",
                Type = "DonationApproval",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            
            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }

        public string? InsertDonationDeclineNotification(string donationID)
        {
            // Create a mock decline notification
            var notification = new Notification
            {
                NotificationID = "notif-decl-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Donation Declined",
                Message = $"Your donation {donationID} has been declined.",
                Type = "DonationDecline",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            
            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }

        public int UpdateNotificationReadStatus(string notificationID, bool isRead)
        {
            UpdatedNotifications[notificationID] = isRead;
            
            // Update notification in user's list
            foreach (var userNotifications in NotificationsByUser.Values)
            {
                var notification = userNotifications.FirstOrDefault(n => n.NotificationID == notificationID);
                if (notification != null)
                {
                    notification.IsRead = isRead;
                    return 1;
                }
            }
            
            return 0;
        }

        private void AddNotificationToUser(string userID, Notification notification)
        {
            if (!NotificationsByUser.ContainsKey(userID))
            {
                NotificationsByUser[userID] = new List<Notification>();
            }
            NotificationsByUser[userID].Add(notification);
        }

        public string? InsertDeliveryReminderNotification(string donationID)
        {
            var notification = new Notification
            {
                NotificationID = "notif-del-rem-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Delivery Reminder",
                Message = $"Please remember to deliver your donation {donationID}.",
                Type = "DeliveryReminder",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }

        public string? InsertPickUpConfirmationNotification(string donationID)
        {
            var notification = new Notification
            {
                NotificationID = "notif-pu-conf-" + Guid.NewGuid().ToString(),
                UserID = "user-123",
                Title = "Pick-up Confirmation",
                Message = $"Did someone pick up your donation {donationID}?",
                Type = "PickUpConfirmation",
                DonationID = donationID,
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            AddNotificationToUser("user-123", notification);
            return notification.NotificationID;
        }
    }
}
