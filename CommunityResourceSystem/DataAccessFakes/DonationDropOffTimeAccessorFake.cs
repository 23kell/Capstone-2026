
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

    
}
