
using DataDomain;
using DataAccessInterfaces;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: Fake implementation of IDonationAccessor for testing purposes.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: 
    /// </summary>
    public class DonationAccessorFake : IDonationAccessor
    {
        private List<Donation> _donations = new List<Donation>();
        private List<DonationLine> _donationLines = new List<DonationLine>();
        private int _nextDonationId = 2; // Track next available donation ID number

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor to initialize fake data with comprehensive test scenarios.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: 
        /// </summary>
        public DonationAccessorFake()
        {
            // Initialize with default test data using SECURE ID FORMAT
            // Format: DON-{YYYYMMDD}-{6-random}

            // Add legacy test data for backward compatibility with existing tests
            _donations.Add(new Donation
            {
                DonationID = "DON-1",
                UserID = "T404",
                Email = "user@example.com",
                GivenName = "John",
                FamilyName = "Doe",
                DonationDescription = "Initial Donation",
                DonationDate = new DateTime(2025, 1, 10, 10, 30, 0),
                Active = true,
                Status = "Pending",
                HandoffType = "Pickup"
            });

            _donationLines.Add(new DonationLine
            {
                DonationLineID = 100000,
                DonationID = "DON-1",
                ItemQuantity = 5,
                LineDescription = "Canned Goods",
                Perishable = false,
                Active = true
            });

            _donations.Add(new Donation
            {
                DonationID = "DON-20250115-A1B2",
                UserID = "user1@example.com",
                Email = "user1@example.com",
                GivenName = "John",
                FamilyName = "Doe",
                DonationDescription = "Food donation for families",
                DonationDate = new DateTime(2026, 1, 15, 10, 30, 0),
                Active = true,
                Status = "Pending",
                HandoffType = "Pickup"
            });

            _donationLines.Add(new DonationLine
            {
                DonationLineID = 100005,
                DonationID = "DON-20250115-A1B2",
                ItemQuantity = 10,
                LineDescription = "Canned Goods",
                Perishable = false,
                Active = true
            });

            _donationLines.Add(new DonationLine
            {
                DonationLineID = 100004,
                DonationID = "DON-20250115-A1B2",
                ItemQuantity = 10,
                LineDescription = "Bread",
                Perishable = true,
                Active = true
            });

            _donationLines.Add(new DonationLine
            {
                DonationLineID = 100003,
                DonationID = "DON-20250115-A1B2",
                ItemQuantity = 15,
                LineDescription = "Canned Goods",
                Perishable = false,
                Active = true
            });

            _donations.Add(new Donation
            {
                DonationID = "DON-20260120-C3D4",
                UserID = "user2@example.com",
                Email = "user2@example.com",
                GivenName = "Jane",
                FamilyName = "Smith",
                DonationDescription = "Clothing donation",
                DonationDate = new DateTime(2026, 1, 20, 14, 20, 0),
                Active = true,
                Status = "Approved",
                HandoffType = "Dropoff"
            });

            _donationLines.Add(new DonationLine
            {
                DonationLineID = 100001,
                DonationID = "DON-20260120-C3D4",
                ItemQuantity = 5,
                LineDescription = "Winter Coats",
                Perishable = false,
                Active = true
            });

            _donations.Add(new Donation
            {
                DonationID = "DON-20260110-E5F6",
                UserID = "user3@example.com",
                Email = "user3@example.com",
                GivenName = "Bob",
                FamilyName = "Johnson",
                DonationDescription = "Completed donation",
                DonationDate = new DateTime(2026, 1, 10, 9, 15, 0),
                Active = true,
                Status = "Completed",
                HandoffType = "Pickup"
            });

            _donationLines.Add(new DonationLine
            {
                DonationLineID = 100002,
                DonationID = "DON-20260110-E5F6",
                ItemQuantity = 3,
                LineDescription = "Fresh Produce",
                Perishable = true,
                Active = true
            });

            _donations.Add(new Donation
            {
                DonationID = "DON-20260105-G7H8",
                UserID = "user4@example.com",
                Email = "user4@example.com",
                GivenName = "Alice",
                FamilyName = "Wilson",
                DonationDescription = "Cancelled donation",
                DonationDate = new DateTime(2026, 1, 5, 8, 0, 0),
                Active = false, // Soft deleted
                Status = "Cancelled",
                HandoffType = "Dropoff"
            });
        }

        // ==================== PUBLIC HELPER METHODS FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Adds a fake donation for testing
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public void AddFakeDonation(Donation donation)
        {
            var existing = _donations.FirstOrDefault(d => d.DonationID == donation.DonationID);
            if (existing != null)
            {
                _donations.Remove(existing);
            }
            _donations.Add(donation);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Adds a fake donation line for testing
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public void AddFakeDonationLine(DonationLine donationLine)
        {
            var existing = _donationLines.FirstOrDefault(l => l.DonationLineID == donationLine.DonationLineID);
            if (existing != null)
            {
                _donationLines.Remove(existing);
            }
            _donationLines.Add(donationLine);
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
            _donations.Clear();
            _donationLines.Clear();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of donations for verification
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int GetDonationCount()
        {
            return _donations.Count;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of donations for a specific user
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int GetDonationCountForUser(string userID)
        {
            return _donations.Count(d => d.UserID == userID);
        }

        // ==================== INTERFACE IMPLEMENTATION ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a new donation using user ID and other parameters with secure ID generation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public string InsertDonationByUserID(string userId, string Email, string description, DateTime donationDate, string providerID, string handoffType)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentNullException(nameof(userId));
            }

            try
            {
                // Generate a new DonationID using secure format
                // Format: DON-TEST-{YYYYMMDD}-{4-random}
                string newDonationId = GenerateTestDonationId();

                // Create a new donation
                var donation = new Donation
                {
                    DonationID = newDonationId,
                    UserID = userId,
                    Email = Email ?? string.Empty,
                    GivenName = "Test", // Default value for fake data
                    FamilyName = "User", // Default value for fake data
                    DonationDescription = description,
                    DonationDate = donationDate,
                    Active = true,
                    Status = "Pending",
                    HandoffType = handoffType
                };

                _donations.Add(donation);
                return donation.DonationID;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Deactivates a donation by setting Active = false (soft delete).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public int DeleteDonation(string donationID)
        {
            var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.Active);
            if (donation != null)
            {
                donation.Active = false;
                return 1;
            }
            return 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Deactivates donation lines for a specific donation ID (soft delete).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public int DeleteDonationLines(string donationID)
        {
            var lines = _donationLines.Where(l => l.DonationID == donationID && l.Active).ToList();
            int count = 0;
            foreach (var line in lines)
            {
                line.Active = false;
                count++;
            }
            return count > 0 ? 1 : 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Inserts a new donation with secure ID generation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public string InsertDonationByUserID(Donation donation)
        {
            if (donation == null)
            {
                throw new ArgumentNullException(nameof(donation));
            }

            // Generate secure ID if not provided
            if (string.IsNullOrWhiteSpace(donation.DonationID))
            {
                donation.DonationID = GenerateTestDonationId();
            }

            donation.Active = true;
            _donations.Add(donation);

            // Update next ID if necessary
            if (donation.DonationID.StartsWith("DON-"))
            {
                if (int.TryParse(donation.DonationID.Substring(4), out int id) && id >= _nextDonationId)
                {
                    _nextDonationId = id + 1;
                }
            }

            return donation.DonationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Inserts a new donation line with secure ID generation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertDonationByUserIDLine(DonationLine donationLine)
        {
            if (donationLine == null)
            {
                throw new ArgumentNullException(nameof(donationLine));
            }

            donationLine.DonationLineID = GenerateTestDonationLineId();
            donationLine.Active = true;
            _donationLines.Add(donationLine);
            return donationLine.DonationLineID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects aggregated donation value by user ID (only active donations/lines).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public UserDonationStats SelectAggregatedDonationValueByUserID(string userID)
        {
            var userDonations = _donations.Where(d => d.UserID == userID && d.Active).ToList();
            var lineItems = _donationLines.Where(l => userDonations.Any(d => d.DonationID == l.DonationID) && l.Active).ToList();
            return new UserDonationStats
            {
                TotalDonations = userDonations.Count,
                TotalItems = lineItems.Count,
                TotalQuantity = lineItems.Sum(i => i.ItemQuantity)
            };
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects a donation by its ID (only active).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public Donation? SelectDonationByDonationID(string donationID)
        {
            return _donations.FirstOrDefault(d => d.DonationID == donationID && d.Active);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects donation lines for a specific donation (only active).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public List<DonationLine> SelectDonationLinesByDonationID(string donationID)
        {
            return _donationLines.Where(l => l.DonationID == donationID && l.Active).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects donations by user ID (only active).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public List<Donation> SelectDonationsByUserID(string userID)
        {
            return _donations.Where(d => d.UserID == userID && d.Active).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects donations by user ID and email (only active).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public List<Donation> SelectDonationsByUserID(string userID, string Email)
        {
            return _donations.Where(d => d.UserID == userID && d.Email == Email && d.Active).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Updates an existing donation using optimistic concurrency.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public int UpdateDonation(string donationID, string Email, string userID, string oldDescription, string newDescription)
        {
            if (string.IsNullOrWhiteSpace(donationID))
            {
                throw new ArgumentNullException(nameof(donationID));
            }

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentNullException(nameof(userID));
            }

            // Find existing donation that matches old values (optimistic concurrency check)
            var donation = _donations.FirstOrDefault(d =>
                d.DonationID == donationID &&
                d.UserID == userID &&
                d.DonationDescription == oldDescription &&
                d.Active);

            if (donation != null)
            {
                donation.Email = Email;
                donation.DonationDescription = newDescription;
                return 1;
            }
            return 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Updates an existing donation line using optimistic concurrency.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public int UpdateDonationLine(DonationLine oldLine, DonationLine newLine)
        {
            if (oldLine == null)
            {
                throw new ArgumentNullException(nameof(oldLine));
            }

            if (newLine == null)
            {
                throw new ArgumentNullException(nameof(newLine));
            }

            // Find existing line that matches old values (optimistic concurrency check)
            var line = _donationLines.FirstOrDefault(l =>
                l.DonationID == oldLine.DonationID &&
                l.LineDescription == oldLine.LineDescription &&
                l.Active);

            if (line != null)
            {
                line.ItemQuantity = newLine.ItemQuantity;
                line.LineDescription = newLine.LineDescription;
                line.Perishable = newLine.Perishable;
                return 1;
            }
            return 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Deactivates a specific donation line (soft delete).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public int DeleteDonationLine(int donationLineID)
        {
            var line = _donationLines.FirstOrDefault(l => l.DonationLineID == donationLineID && l.Active);
            if (line != null)
            {
                line.Active = false;
                return 1;
            }
            return 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Updated: 02/15/2026
        /// Summary: Updates status of a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public int UpdateDonationStatus(string donationID, string status)
        {
            var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.Active);
            if (donation != null)
            {
                donation.Status = status;
                return 1;
            }
            return 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Updated: 02/15/2026
        /// Summary: Selects all active donations.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        /// </summary>
        public List<Donation> SelectAllDonations()
        {
            return _donations.Where(d => d.Active).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Selects donations by status for filtering and management.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Donation> SelectDonationsByStatus(string status)
        {
            return _donations.Where(d => d.Active && d.Status == status).ToList();
        }

        // ==================== SECURE ID GENERATION FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Generates a test DonationID using secure format
        ///         Format: DON-TEST-{YYYYMMDD}-{4-random}
        ///         Shortened random for test readability but maintains format consistency
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private string GenerateTestDonationId()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();

            string datePart = DateTime.Now.ToString("yyyyMMdd");
            string randomPart = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return $"DON-TEST-{datePart}-{randomPart}";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Generates a test DonationLineID using secure format
        ///         Format: DL-TEST-{YYYYMMDD}-{4-random}
        ///         Shortened random for test readability but maintains format consistency
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private int GenerateTestDonationLineId()
        {
            // Generate a unique ID based on current count plus timestamp
            return _donationLines.Count + 100000 + (DateTime.Now.Millisecond % 1000);
        }
    }
}
