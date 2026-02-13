using DataDomain;
using DataAccessInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: Fake implementation of IDonationAccessor for testing purposes.
    ///          Implements soft deletes by setting Active = false instead of removing records.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/12/2026
    /// What Was Changed: Implemented InsertDonationByUserID method
    /// </summary>
    public class DonationAccessorFake : IDonationAccessor
    {
        private List<Donation> _donations = new List<Donation>();
        private List<DonationLine> _donationLines = new List<DonationLine>();
        private int _nextDonationId = 2; // Track next available donation ID number

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor to initialize fake data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Added _nextDonationId initialization
        /// </summary>
        public DonationAccessorFake()
        {
            // Initial fake data
            _donations.Add(new Donation
            {
                DonationID = "DON-1",
                UserID = "T404",
                Email = "user@example.com",
                GivenName = "John",
                FamilyName = "Doe",
                DonationDescription = "Initial Donation",
                DonationDate = DateTime.Now.AddDays(-10),
                Active = true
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
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a new donation using user ID and other parameters.
        ///          Generates a new DonationID in format "DON-X".
        /// </summary>
        public string InsertDonationByUserID(string userId, string Email, string description, DateTime donationDate, string providerID)
        {
            try
            {
                // Generate a new DonationID
                string newDonationId = $"DON-{_nextDonationId}";
                _nextDonationId++;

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
                    Active = true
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
        /// Summary: Inserts a new donation.
        /// </summary>
        public string InsertDonation(Donation donation)
        {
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
        /// Summary: Inserts a new donation line.
        /// </summary>
        public int InsertDonationByUserIDLine(DonationLine donationLine)
        {
            donationLine.DonationLineID = _donationLines.Count + 100000;
            donationLine.Active = true;
            _donationLines.Add(donationLine);
            return donationLine.DonationLineID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects aggregated donation value by user ID (only active donations/lines).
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
        /// </summary>
        public Donation? SelectDonationByDonationID(string donationID)
        {
            return _donations.FirstOrDefault(d => d.DonationID == donationID && d.Active);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects donation lines for a specific donation (only active).
        /// </summary>
        public List<DonationLine> SelectDonationLinesByDonationID(string donationID)
        {
            return _donationLines.Where(l => l.DonationID == donationID && l.Active).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects donations by user ID (only active).
        /// </summary>
        public List<Donation> SelectDonationsByUserID(string userID)
        {
            return _donations.Where(d => d.UserID == userID && d.Active).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Selects donations by user ID and email (only active).
        /// </summary>
        public List<Donation> SelectDonationsByUserID(string userID, string Email)
        {
            return _donations.Where(d => d.UserID == userID && d.Email == Email && d.Active).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Updates an existing donation.
        /// </summary>
        public int UpdateDonation(string donationID, string Email, string userID, string oldDescription, string newDescription)
        {
            var donation = _donations.FirstOrDefault(d => d.DonationID == donationID && d.UserID == userID && d.DonationDescription == oldDescription && d.Active);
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
        /// Summary: Updates an existing donation line.
        /// </summary>
        public int UpdateDonationLine(DonationLine oldLine, DonationLine newLine)
        {
            var line = _donationLines.FirstOrDefault(l => l.DonationID == oldLine.DonationID && l.LineDescription == oldLine.LineDescription && l.Active);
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
    }
}