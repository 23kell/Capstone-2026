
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

            // Add test data for notification service tests
            _donations.Add(new Donation
            {
                DonationID = "TEST-DON-001",
                UserID = "USER-TEST-001",
                Email = "test1@example.com",
                GivenName = "Test",
                FamilyName = "User",
                DonationDescription = "Test Donation 1",
                DonationDate = DateTime.Now.AddDays(-5),
                Active = true,
                Status = "Pending",
                HandoffType = "Pickup"
            });

            _donations.Add(new Donation
            {
                DonationID = "TEST-DON-002",
                UserID = "USER-TEST-002",
                Email = "test2@example.com",
                GivenName = "Test2",
                FamilyName = "User2",
                DonationDescription = "Test Donation 2",
                DonationDate = DateTime.Now.AddDays(-3),
                Active = true,
                Status = "Pending",
                HandoffType = "Drop-off"
            });

            _donations.Add(new Donation
            {
                DonationID = "TEST-DON-003",
                UserID = "USER-TEST-003",
                Email = "test3@example.com",
                GivenName = "Test3",
                FamilyName = "User3",
                DonationDescription = "Test Donation 3",
                DonationDate = DateTime.Now.AddDays(-1),
                Active = true,
                Status = "Pending",
                HandoffType = "Pickup"
            });

            _donations.Add(new Donation
            {
                DonationID = "DON-001",
                UserID = "USER-001",
                Email = "user001@example.com",
                GivenName = "User",
                FamilyName = "One",
                DonationDescription = "Test Donation for Deactivation",
                DonationDate = DateTime.Now.AddDays(-2),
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
            return _donations.FirstOrDefault(d => d.DonationID == donationID);
        }

        /// <summary>
        /// Selects a donation by ID regardless of Active status (for testing deactivation).
        /// </summary>
        public Donation? SelectDonationByDonationIDForTesting(string donationID)
        {
            return _donations.FirstOrDefault(d => d.DonationID == donationID);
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
        /// Created: 03/13/2026
        /// Summary: Approves a donation and creates an approval notification (fake implementation).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added donation approval functionality
        /// </summary>
        /// <param name="donationID">The ID of the donation to approve</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult ApproveDonation(string donationID)
        {
            var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.Active);
            if (donation != null)
            {
                donation.Status = "Approved";
                return DonationOperationResult.Successful("Donation approved successfully", 1);
            }
            return DonationOperationResult.Failed("Donation not found or could not be updated");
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

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Fake implementation of reschedule donation method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to reschedule</param>
        /// <param name="userID">The ID of the user requesting the reschedule</param>
        /// <param name="newDonationDate">The new scheduled date for the donation</param>
        /// <param name="reason">Optional reason for rescheduling</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult RescheduleDonation(string donationID, string userID, DateTime newDonationDate, string? reason = null)
        {
            try
            {
                var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.UserID == userID && d.Active);
                
                if (donation == null)
                {
                    return DonationOperationResult.Failed("Donation not found or access denied");
                }

                if (donation.Status != "Pending" && donation.Status != "Approved" && donation.Status != "Paused")
                {
                    return DonationOperationResult.Failed("Cannot reschedule completed or cancelled donations");
                }

                // Allow rescheduling to same date even if in the past
                if (newDonationDate.Date < DateTime.Today.Date && newDonationDate.Date != donation.DonationDate.Date)
                {
                    return DonationOperationResult.Failed("Cannot reschedule to a past date");
                }

                var oldDate = donation.DonationDate;
                donation.DonationDate = newDonationDate;
                
                // Add reason to notes
                string rescheduleNote = $"Rescheduled from {oldDate:MM/dd/yyyy}";
                if (!string.IsNullOrWhiteSpace(reason))
                {
                    rescheduleNote += $". Reason: {reason}";
                }
                
                if (string.IsNullOrWhiteSpace(donation.Notes))
                {
                    donation.Notes = rescheduleNote;
                }
                else
                {
                    donation.Notes += "\n" + rescheduleNote;
                }

                return DonationOperationResult.Successful("Donation successfully rescheduled");
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Error rescheduling donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Fake implementation of pause donation method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to pause</param>
        /// <param name="userID">The ID of the user requesting the pause</param>
        /// <param name="reason">Optional reason for pausing</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult PauseDonation(string donationID, string userID, string? reason = null)
        {
            try
            {
                var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.UserID == userID && d.Active);
                
                if (donation == null)
                {
                    return DonationOperationResult.Failed("Donation not found or access denied");
                }

                if (donation.Status != "Pending" && donation.Status != "Approved")
                {
                    return DonationOperationResult.Failed("Cannot pause completed or cancelled donations");
                }

                donation.Status = "Paused";
                
                // Add reason to notes
                string pauseNote = "Donation paused";
                if (!string.IsNullOrWhiteSpace(reason))
                {
                    pauseNote += $". Reason: {reason}";
                }
                
                if (string.IsNullOrWhiteSpace(donation.Notes))
                {
                    donation.Notes = pauseNote;
                }
                else
                {
                    donation.Notes += "\n" + pauseNote;
                }

                return DonationOperationResult.Successful("Donation successfully paused");
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Error pausing donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Fake implementation of resume donation method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to resume</param>
        /// <param name="userID">The ID of the user requesting the resume</param>
        /// <param name="reason">Optional reason for resuming</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult ResumeDonation(string donationID, string userID, string? reason = null)
        {
            try
            {
                var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.UserID == userID && d.Active);
                
                if (donation == null)
                {
                    return DonationOperationResult.Failed("Donation not found or access denied");
                }

                if (donation.Status != "Paused")
                {
                    return DonationOperationResult.Failed("Can only resume paused donations");
                }

                donation.Status = "Pending";
                
                // Add reason to notes
                string resumeNote = "Donation resumed";
                if (!string.IsNullOrWhiteSpace(reason))
                {
                    resumeNote += $". Reason: {reason}";
                }
                
                if (string.IsNullOrWhiteSpace(donation.Notes))
                {
                    donation.Notes = resumeNote;
                }
                else
                {
                    donation.Notes += "\n" + resumeNote;
                }

                return DonationOperationResult.Successful("Donation successfully resumed");
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Error resuming donation: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Fake implementation of get reschedulable donations method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <returns>A list of reschedulable donations for the specified user</returns>
        public List<Donation> SelectReschedulableDonationsByUser(string userID)
        {
            return _donations
                .Where(d => d.UserID == userID && 
                           d.Active && 
                           (d.Status == "Pending" || d.Status == "Approved") &&
                           d.DonationDate >= DateTime.Today)
                .OrderBy(d => d.DonationDate)
                .ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Fake implementation of get paused donations method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to get paused donations for</param>
        /// <returns>A list of paused donations for the specified user</returns>
        public List<Donation> SelectPausedDonationsByUser(string userID)
        {
            return _donations
                .Where(d => d.UserID == userID && 
                           d.Active && 
                           d.Status == "Paused")
                .OrderBy(d => d.DonationDate)
                .ToList();
        }

        // Receipt-related methods for UC-DON-19

        private List<DonationReceipt> _receipts = new List<DonationReceipt>();
        private int _nextReceiptId = 1;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Fake implementation of create donation receipt method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the completed donation</param>
        /// <param name="receiptType">Type of receipt ('Digital', 'Print')</param>
        /// <param name="deliveryMethod">Preferred delivery method ('Email', 'SMS', 'Portal', 'Print')</param>
        /// <param name="receiptContent">Generated receipt content</param>
        /// <param name="thankYouMessage">Thank you message content</param>
        /// <returns>Result object with success status and receipt ID</returns>
        public ReceiptOperationResult CreateDonationReceipt(string donationID, ReceiptType receiptType, DeliveryMethod deliveryMethod, string receiptContent, string? thankYouMessage = null)
        {
            try
            {
                var receipt = new DonationReceipt
                {
                    ReceiptID = $"RCPT_{_nextReceiptId++}",
                    DonationID = donationID,
                    UserID = _donations.FirstOrDefault(d => d.DonationID == donationID)?.UserID ?? "USER-1",
                    ReceiptType = receiptType,
                    DeliveryMethod = deliveryMethod,
                    ReceiptContent = receiptContent,
                    ThankYouMessage = thankYouMessage,
                    DeliveryStatus = DeliveryStatus.Sent,
                    CreatedAt = DateTime.Now
                };
                _receipts.Add(receipt);
                return ReceiptOperationResult.Successful("Receipt created successfully", receipt.ReceiptID, 1);
            }
            catch (Exception ex)
            {
                return ReceiptOperationResult.Failed($"Error creating receipt: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Fake implementation of update receipt delivery status method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to update</param>
        /// <param name="deliveryStatus">New delivery status ('Pending', 'Sent', 'Failed', 'Retrying')</param>
        /// <param name="errorMessage">Error message if delivery failed</param>
        /// <returns>Result object with success status and message</returns>
        public ReceiptOperationResult UpdateReceiptDeliveryStatus(string receiptID, DeliveryStatus deliveryStatus, string? errorMessage = null)
        {
            try
            {
                var receipt = _receipts.FirstOrDefault(r => r.ReceiptID == receiptID);
                if (receipt != null)
                {
                    receipt.DeliveryStatus = deliveryStatus;
                    receipt.SentAt = deliveryStatus == DeliveryStatus.Sent ? DateTime.Now : receipt.SentAt;
                    receipt.DeliveryAttempts++;
                    receipt.LastDeliveryAttempt = DateTime.Now;
                    receipt.ErrorMessage = errorMessage;
                    return ReceiptOperationResult.Successful("Delivery status updated successfully", receiptID, 1);
                }
                return ReceiptOperationResult.Failed("Receipt not found");
            }
            catch (Exception ex)
            {
                return ReceiptOperationResult.Failed($"Error updating delivery status: {ex.Message}");
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Fake implementation of get receipt details method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to retrieve</param>
        /// <returns>Receipt details with donation information, or null if not found</returns>
        public DonationReceipt? GetReceiptDetails(string receiptID)
        {
            return _receipts.FirstOrDefault(r => r.ReceiptID == receiptID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Fake implementation of get user receipts method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve receipts for</param>
        /// <returns>List of receipts for the user</returns>
        public List<DonationReceipt> GetUserReceipts(string userID)
        {
            return _receipts.Where(r => r.UserID == userID).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Fake implementation of get pending receipts method.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <returns>List of pending receipts that haven't exceeded max retry attempts</returns>
        public List<DonationReceipt> GetPendingReceipts()
        {
            return _receipts
                .Where(r => r.DeliveryStatus == DeliveryStatus.Pending || 
                           (r.DeliveryStatus == DeliveryStatus.Failed && r.DeliveryAttempts < r.MaxRetries))
                .OrderBy(r => r.CreatedAt)
                .ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Helper method to add test receipt for testing purposes.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receipt">The receipt to add to test data</param>
        public void AddTestReceipt(DonationReceipt receipt)
        {
            _receipts.Add(receipt);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Helper method to add test donation for testing purposes.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donation">The donation to add to test data</param>
        public void AddTestDonation(Donation donation)
        {
            // Remove existing donation with same ID if it exists
            var existingDonation = _donations.FirstOrDefault(d => d.DonationID == donation.DonationID);
            if (existingDonation != null)
            {
                _donations.Remove(existingDonation);
            }
            
            _donations.Add(donation);
        }

        // CRS-VT-48 Enhanced Notification Methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Retrieves a donation by its ID for notification purposes.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Added for CRS-VT-48 notification service
        /// </summary>
        /// <param name="donationID">The ID of the donation to retrieve</param>
        /// <returns>The donation object or null if not found</returns>
        public Donation? GetDonationById(string donationID)
        {
            return _donations.FirstOrDefault(d => d.DonationID == donationID && d.Active);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Retrieves donor IDs for a specific business for business announcements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Added for CRS-VT-48 business announcements
        /// </summary>
        /// <param name="businessID">The ID of the business to get donors for</param>
        /// <returns>List of donor user IDs</returns>
        public List<string> GetDonorIDsByBusiness(string businessID)
        {
            // Return mock donor IDs for testing
            return new List<string> { "USER-001", "USER-002", "USER-003" };
        }

        // Admin-only donation deactivation methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Creates a new donation deactivation request from a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID for the new deactivation request</param>
        /// <param name="donationID">The ID of the donation to deactivate</param>
        /// <param name="userID">The ID of the user requesting deactivation</param>
        /// <param name="requestReason">The reason for the deactivation request</param>
        /// <returns>Result object with success status and message</returns>
        public DeactivationRequestResult RequestDonationDeactivation(string deactivationRequestID, string donationID, string userID, string requestReason)
        {
            // Check if donation exists and belongs to user
            var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.UserID == userID && d.Active);
            if (donation == null)
            {
                return DeactivationRequestResult.Failed("Donation not found, not active, or doesn't belong to user", -1);
            }

            // Check for duplicate requests
            if (_deactivationRequests.Any(r => r.DonationID == donationID && r.Status == "Pending"))
            {
                return DeactivationRequestResult.Failed("Pending request already exists for this donation", -2);
            }

            // Add new request
            var newRequest = new DeactivationRequestDetail
            {
                DeactivationRequestID = deactivationRequestID,
                DonationID = donationID,
                UserID = userID,
                RequestReason = requestReason,
                RequestDate = DateTime.Now,
                Status = "Pending",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DonationDescription = donation.DonationDescription,
                DonationDate = donation.DonationDate,
                DonationStatus = donation.Status,
                GivenName = donation.GivenName,
                FamilyName = donation.FamilyName,
                UserEmail = donation.Email
            };

            _deactivationRequests.Add(newRequest);
            return DeactivationRequestResult.Successful("Deactivation request submitted successfully", deactivationRequestID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves all pending deactivation requests for admin review.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>List of pending deactivation requests with user and donation details</returns>
        public List<DeactivationRequestDetail> GetPendingDeactivationRequests()
        {
            return _deactivationRequests.Where(r => r.Status == "Pending").ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin approves and processes a deactivation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to approve</param>
        /// <param name="adminID">The ID of the admin approving the request</param>
        /// <param name="adminNotes">Admin notes for the approval</param>
        /// <returns>Result object with success status and message</returns>
        public DeactivationRequestResult AdminApproveDeactivation(string deactivationRequestID, string adminID, string adminNotes)
        {
            var request = _deactivationRequests.FirstOrDefault(r => r.DeactivationRequestID == deactivationRequestID && r.Status == "Pending");
            if (request == null)
            {
                return DeactivationRequestResult.Failed("Request not found or not pending", -1);
            }

            // Deactivate the donation
            var donation = _donations.FirstOrDefault(d => d.DonationID == request.DonationID);
            if (donation == null)
            {
                return DeactivationRequestResult.Failed("Donation not found", -3);
            }

            donation.Active = false;
            donation.Notes = (donation.Notes ?? "") + $"\nDeactivated by admin on {DateTime.Now:yyyy-MM-dd HH:mm:ss}. Reason: {adminNotes ?? "Admin deactivation"}";

            // Update request
            request.Status = "Approved";
            request.AdminID = adminID;
            request.ProcessedDate = DateTime.Now;
            request.AdminNotes = adminNotes;
            request.UpdatedAt = DateTime.Now;

            return DeactivationRequestResult.Successful("Deactivation request approved and processed successfully");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin rejects a deactivation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to reject</param>
        /// <param name="adminID">The ID of the admin rejecting the request</param>
        /// <param name="adminNotes">Admin notes for the rejection</param>
        /// <returns>Result object with success status and message</returns>
        public DeactivationRequestResult AdminRejectDeactivation(string deactivationRequestID, string adminID, string adminNotes)
        {
            var request = _deactivationRequests.FirstOrDefault(r => r.DeactivationRequestID == deactivationRequestID && r.Status == "Pending");
            if (request == null)
            {
                return DeactivationRequestResult.Failed("Request not found or not pending", -1);
            }

            // Update request
            request.Status = "Rejected";
            request.AdminID = adminID;
            request.ProcessedDate = DateTime.Now;
            request.AdminNotes = adminNotes;
            request.UpdatedAt = DateTime.Now;

            return DeactivationRequestResult.Successful("Deactivation request rejected successfully");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves deactivation requests for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="userID">The ID of the user to get requests for</param>
        /// <returns>List of deactivation requests for the user</returns>
        public List<DeactivationRequestDetail> GetUserDeactivationRequests(string userID)
        {
            return _deactivationRequests.Where(r => r.UserID == userID).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves all deactivation requests for admin reporting.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>List of all deactivation requests with full details</returns>
        public List<DeactivationRequestDetail> GetAllDeactivationRequests()
        {
            return _deactivationRequests.ToList();
        }

        // Helper methods for testing
        private List<DeactivationRequestDetail> _deactivationRequests = new List<DeactivationRequestDetail>();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Sets pending deactivation requests for testing.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Testing helper method
        /// </summary>
        /// <param name="requests">The pending requests to set</param>
        public void SetPendingDeactivationRequests(List<DeactivationRequestDetail> requests)
        {
            _deactivationRequests.Clear();
            _deactivationRequests.AddRange(requests);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Sets user deactivation requests for testing.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Testing helper method
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <param name="requests">The requests to set for the user</param>
        public void SetUserDeactivationRequests(string userID, List<DeactivationRequestDetail> requests)
        {
            _deactivationRequests.RemoveAll(r => r.UserID == userID);
            _deactivationRequests.AddRange(requests);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Sets all deactivation requests for testing.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Testing helper method
        /// </summary>
        /// <param name="requests">All requests to set</param>
        public void SetAllDeactivationRequests(List<DeactivationRequestDetail> requests)
        {
            _deactivationRequests.Clear();
            _deactivationRequests.AddRange(requests);
        }
    }
}
