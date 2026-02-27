using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Ethan Thompson
    /// Created: 02/26/2026
    /// Summary: The data access fake for testing methods related to donation
    ///          requests and donation request lines. Seeds in-memory lists
    ///          in the constructor to simulate the database.
    /// Last Updated By: Ethan Thompson
    /// Last Updated: 02/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestAccessorFake : IDonationRequestAccessor
    {
        private List<DonationRequest> _donationRequests = new List<DonationRequest>();
        private List<DonationRequestLine> _donationRequestLines = new List<DonationRequestLine>();
        private int _nextDonationRequestID = 10002;

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Constructor that seeds the fake lists with sample data
        ///          using real GUID strings matching the seeded User table.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequestAccessorFake()
        {
            _donationRequests.Add(new DonationRequest()
            {
                DonationRequestID = 10000,
                UserID = "11111111-1111-1111-1111-111111111111",
                StatusID = "Pending",
                PickupDeliveryDetailsID = 1,
                RequestDate = new DateTime(2026, 3, 1)
            });
            _donationRequests.Add(new DonationRequest()
            {
                DonationRequestID = 10001,
                UserID = "22222222-2222-2222-2222-222222222222",
                StatusID = "Approved",
                PickupDeliveryDetailsID = 1,
                RequestDate = new DateTime(2026, 3, 5)
            });

            _donationRequestLines.Add(new DonationRequestLine()
            {
                DonationRequestID = 10000,
                ItemID = "Canned Beans",
                Quantity = 3,
                Perishable = false,
                StatusID = "Pending"
            });
            _donationRequestLines.Add(new DonationRequestLine()
            {
                DonationRequestID = 10000,
                ItemID = "Bread Loaf",
                Quantity = 2,
                Perishable = true,
                StatusID = "Pending"
            });
            _donationRequestLines.Add(new DonationRequestLine()
            {
                DonationRequestID = 10001,
                ItemID = "Winter Jacket",
                Quantity = 1,
                Perishable = false,
                StatusID = "Approved"
            });
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Fakes inserting a new donation request and returns the
        ///          next available fake DonationRequestID.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertDonationRequest(string userID, string statusID, int pickupDeliveryDetailsID)
        {
            if (string.IsNullOrEmpty(userID))
            {
                throw new ApplicationException("User ID cannot be empty.");
            }

            int newID = _nextDonationRequestID++;

            _donationRequests.Add(new DonationRequest()
            {
                DonationRequestID = newID,
                UserID = userID,
                StatusID = statusID,
                PickupDeliveryDetailsID = pickupDeliveryDetailsID,
                RequestDate = DateTime.Now
            });

            return newID;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Fakes inserting a donation request line item into the
        ///          in-memory list. Returns 1 on success.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertDonationRequestLine(int donationRequestID, string itemID, int quantity,
            bool perishable, string statusID)
        {
            if (string.IsNullOrEmpty(itemID))
            {
                throw new ApplicationException("Item ID cannot be empty.");
            }

            if (quantity < 1)
            {
                throw new ApplicationException("Quantity must be at least 1.");
            }

            _donationRequestLines.Add(new DonationRequestLine()
            {
                DonationRequestID = donationRequestID,
                ItemID = itemID,
                Quantity = quantity,
                Perishable = perishable,
                StatusID = statusID
            });

            return 1;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Fakes retrieving all donation requests for the given user
        ///          by filtering the in-memory list.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> GetDonationRequestsByUser(string userID)
        {
            var results = new List<DonationRequest>();

            foreach (DonationRequest donationRequest in _donationRequests)
            {
                if (donationRequest.UserID.Equals(userID))
                {
                    results.Add(donationRequest);
                }
            }

            return results;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Fakes retrieving all line items for the given donation
        ///          request by filtering the in-memory list.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequestLine> GetDonationRequestLinesByRequestID(int donationRequestID)
        {
            var results = new List<DonationRequestLine>();

            foreach (DonationRequestLine line in _donationRequestLines)
            {
                if (line.DonationRequestID == donationRequestID)
                {
                    results.Add(line);
                }
            }

            return results;
        }
    }
}