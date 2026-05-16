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
    /// Creator: Former Team Member
    /// Created: 02/26/2026
    /// Summary: The data access fake for testing methods related to donation
    ///          requests and donation request lines. Seeds in-memory lists
    ///          in the constructor to simulate the database.
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Added more fake data as well as methods related to 
    ///         updating everything involved in a donation request
    /// </summary>
    public class DonationRequestAccessorFake : IDonationRequestAccessor
    {
        private List<DonationRequest> _donationRequests = new List<DonationRequest>();
        private List<DonationRequestLine> _donationRequestLines = new List<DonationRequestLine>();
        private int _nextDonationRequestID = 10002;
        private List<DonationRequest> _requests;
        private List<PickupDeliveryDetail> _deliveries;
		

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Constructor that seeds the fake lists with sample data
        ///          using real GUID strings matching the seeded User table.
        /// Last Updated By: Former Team Member
        /// Last Updated: 03/05/2026
        /// What Was Changed: Added more fakes including data for pickup delivery details
        /// </summary>
        public DonationRequestAccessorFake()
        {
            _donationRequests.Add(new DonationRequest()
            {
                DonationRequestID = 10000,
                UserID = "11111111-1111-1111-1111-111111111111",
                StreetAddress = "123 Main St",
                City = "Anytown",
                State = "IA",
                ZipCode = "12345",
                StatusID = "Pending",
                PickupDeliveryDetailsID = 1,
                RequestDate = new DateTime(2026, 3, 1),
                IsActive = true
            });
            _donationRequests.Add(new DonationRequest()
            {
                DonationRequestID = 10001,
                UserID = "22222222-2222-2222-2222-222222222222",
                StreetAddress = "456 Oak Ave",
                City = "Othertown",
                State = "IA",
                ZipCode = "54321",
                StatusID = "Approved",
                PickupDeliveryDetailsID = 1,
                RequestDate = new DateTime(2026, 3, 5),
                IsActive = true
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
			
			_requests = new List<DonationRequest>
            {
                // Record 1: Robert Clark
                new DonationRequest
                {
                    DonationRequestID = 10000,
                    UserID = "77777777-7777-7777-7777-777777777777",
                    StreetAddress = "707 Grand Ave",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50311",
                    StatusID = "Pending",
                    RequestDate = new DateTime(2026, 03, 01),
                    IsActive = true,
                    PickupDeliveryDetailsID = 10000,
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10000, 
                            ItemID = "Dell Laptop", 
                            Quantity = 1, 
                            Perishable = false, 
                            StatusID = "Pending" 
                        },
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10001, 
                            ItemID = "Plastic Cup", 
                            Quantity = 8, 
                            Perishable = false, 
                            StatusID = "Pending" 
                        }
                    }
                },

                // Record 2: Lisa Martinez
                new DonationRequest
                {
                    DonationRequestID = 10001,
                    UserID = "88888888-8888-8888-8888-888888888888",
                    StreetAddress = "808 1st Ave",
                    City = "Cedar Rapids",
                    State = "IA",
                    ZipCode = "52404",
                    StatusID = "Approved",
                    RequestDate = new DateTime(2026, 03, 02),
                    IsActive = true,
                    PickupDeliveryDetailsID = 10001,
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10002, 
                            ItemID = "HP Laptop", 
                            Quantity = 1, 
                            Perishable = false, 
                            StatusID = "Completed" 
                        }
                    }
                },

                // Record 3: James Taylor
                new DonationRequest
                {
                    DonationRequestID = 10002,
                    UserID = "99999999-9999-9999-9999-999999999999",
                    StreetAddress = "909 Locust St",
                    City = "Davenport",
                    State = "IA",
                    ZipCode = "52803",
                    StatusID = "Completed",
                    RequestDate = new DateTime(2026, 03, 03),
                    IsActive = true,
                    PickupDeliveryDetailsID = 10002,
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10004, 
                            ItemID = "Mug", 
                            Quantity = 4, 
                            Perishable = false, 
                            StatusID = "Pending" 
                        }
                    }
                },

                // Record 4: Patricia Lewis
                new DonationRequest
                {
                    DonationRequestID = 10003,
                    UserID = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
                    StreetAddress = "1010 Hamilton Blvd",
                    City = "Sioux City",
                    State = "IA",
                    ZipCode = "51104",
                    StatusID = "Pending",
                    RequestDate = new DateTime(2026, 03, 04),
                    IsActive = true,
                    PickupDeliveryDetailsID = 10003,
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10005, 
                            ItemID = "Plastic Cup", 
                            Quantity = 15, 
                            Perishable = false, 
                            StatusID = "Pending" 
                        }
                    }
                },

                // Record 5: Charles Harris 1st DonationRequest
                new DonationRequest
                {
                    DonationRequestID = 10004,
                    UserID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                    StreetAddress = "1111 Walnut St",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50312",
                    StatusID = "InProgress",
                    RequestDate = new DateTime(2026, 03, 05),
                    IsActive = true,
                    PickupDeliveryDetailsID = 10004,
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10006, 
                            ItemID = "Mug", 
                            Quantity = 3,
                            Perishable = false, 
                            StatusID = "Completed" 
                        }
                    }
                },

                // Record 5: Charles Harris 2nd DonationRequest
                new DonationRequest
                {
                    DonationRequestID = 10005,
                    UserID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                    StreetAddress = "1111 Walnut St",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50312",
                    StatusID = "InProgress",
                    RequestDate = new DateTime(2026, 03, 05),
                    IsActive = true,
                    PickupDeliveryDetailsID = 10005,
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10007, 
                            ItemID = "Mug", Quantity = 3, 
                            Perishable = false, 
                            StatusID = "Completed" 
                        },
                        new DonationRequestLine 
                        { 
                            DonationRequestID = 10008, 
                            ItemID = "Plastic Cup", 
                            Quantity = 15, 
                            Perishable = false, 
                            StatusID = "Pending" 
                        }
                    }
                }
            };

            _deliveries = new List<PickupDeliveryDetail>
            {
                new PickupDeliveryDetail
                {
                    PickupDeliveryDetailID = 10000,
                    UserID = "77777777-7777-7777-7777-777777777777",
                    StreetAddress = "707 Grand Ave",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50311",
                    Status = "Pending",
                    SpecialInstruction = "Instructions 1"
                },

                new PickupDeliveryDetail
                {
                    PickupDeliveryDetailID = 10001,
                    UserID = "88888888-8888-8888-8888-888888888888",
                    StreetAddress = "808 1st Ave",
                    City = "Cedar Rapids",
                    State = "IA",
                    ZipCode = "52404",
                    Status = "Approved",
                    SpecialInstruction = "Instructions 2"
                },

                new PickupDeliveryDetail
                {
                    PickupDeliveryDetailID = 10002,
                    UserID = "99999999-9999-9999-9999-999999999999",
                    StreetAddress = "909 Locust St",
                    City = "Davenport",
                    State = "IA",
                    ZipCode = "52803",
                    Status = "Completed",
                    SpecialInstruction = "Instructions 3"
                }
            };
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Fakes inserting a new donation request and returns the
        ///          next available fake DonationRequestID.
        /// Last Updated By: Mohmed hmed 
        /// Last Updated: 03/04/2026
        /// What Was Changed: Updated to match IDonationRequestAccessor changes.
        /// </summary>
        public int InsertDonationRequest(string userID, string streetAddress, string city, string state,
            string zipCode, string statusID, int pickupDeliveryDetailsID, bool isActive)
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
                StreetAddress = streetAddress,
                City = city,
                State = state,
                ZipCode = zipCode,
                StatusID = statusID,
                PickupDeliveryDetailsID = pickupDeliveryDetailsID,
                RequestDate = DateTime.Now,
                IsActive = isActive
            });

            return newID;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Fakes inserting a donation request line item into the
        ///          in-memory list. Returns 1 on success.
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Fakes retrieving all donation requests for the given user
        ///          by filtering the in-memory list.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> GetDonationRequestsByUser(string userID)
        {
            var results = new List<DonationRequest>();

            if (string.IsNullOrEmpty(userID))
            {
                return results;
            }

            foreach (DonationRequest donationRequest in _donationRequests)
            {
                if (donationRequest.UserID != null && donationRequest.UserID.Equals(userID))
                {
                    results.Add(donationRequest);
                }
            }

            // Also check _requests list
            if (_requests != null)
            {
                foreach (DonationRequest request in _requests)
                {
                    if (request.UserID != null && request.UserID.Equals(userID))
                    {
                        results.Add(request);
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Fakes retrieving all line items for the given donation
        ///          request by filtering the in-memory list.
        /// Last Updated By: Former Team Member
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
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: Fakes retrieving all DonationRequests.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> SelectAllDonationRequests()
        {
            return new List<DonationRequest>(_donationRequests);
        }
		
		/// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Deactivates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateDonationRequestByID(int donationRequestID)
        {
            int deactivated = 0;

            foreach (var request in _requests)
            {
                if(request.DonationRequestID == donationRequestID)
                {
                    request.IsActive = false;
                    deactivated++;
                }
            }

            return deactivated;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Gets a donation request by it's id.
        ///          Throws an exception if no donation request with
        ///          id is found.
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequest SelectDonationRequestByID(int donationRequestID)
        {
            DonationRequest request = null;

            for (int i = 0; i < _requests.Count; i++)
            {
                if (_requests[i].DonationRequestID == donationRequestID)
                {
                    request = _requests[i];
                }

            }
            if (request == null)
            {
                throw new Exception("Donation request with id " + donationRequestID + " not found");
            }
            else
            {
                return request;
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Gets all of a users donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> SelectUserDonationRequests(string userID)
        {
            List<DonationRequest> userRequests = null;

            userRequests = _requests.Where(rq => rq.UserID == userID).ToList();

            if (userRequests == null)
            {
                throw new Exception("Failed to retrieve users donation requests");
            }
            else
            {
                return userRequests;
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a mock donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateDonationRequest(DonationRequest updatedDonationRequest, DonationRequest oldDonationRequest)
        {
            int result = 0;

            DonationRequest match = _donationRequests.Find(dr => dr.DonationRequestID == oldDonationRequest.DonationRequestID);
            if(match != null)
            {
                match.StreetAddress = updatedDonationRequest.StreetAddress;
                match.City = updatedDonationRequest.City;
                match.State = updatedDonationRequest.State;
                match.ZipCode = updatedDonationRequest.ZipCode;
                match.RequestDate = updatedDonationRequest.RequestDate;
                match.IsActive = updatedDonationRequest.IsActive;
                if (match.DonationRequestID == oldDonationRequest.DonationRequestID)
                {
                    result++;
                }
            }

            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Deletes a mock donation request line
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeleteDonationRequestLine(int donationRequestLineID)
        {
            int result = 0;

            // I used Gemini to help with the finnicky deleting
            for (int i = 0; i < _requests.Count; i++)
            {
                var donationRequest = _requests[i];

                // We iterate backwards through RequestLines to safely remove items
                for (int j = donationRequest.RequestLines.Count - 1; j >= 0; j--)
                {
                    var line = donationRequest.RequestLines[j];

                    if (line.DonationRequestID == donationRequestLineID)
                    {
                        // Removing at the specific index j
                        donationRequest.RequestLines.RemoveAt(j);
                        result++;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a mock pickup delivery detail
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdatePickupDeliveryDetail(PickupDeliveryDetail updatedDetail, PickupDeliveryDetail oldDetail)
        {
            int result = 0;


            if (updatedDetail != null && oldDetail != null)
            {
                for (int i = 0; i < _deliveries.Count; i++)
                {
                    if (_deliveries[i].PickupDeliveryDetailID == oldDetail.PickupDeliveryDetailID)
                    {
                        _deliveries[i].Status = updatedDetail.Status;
                        _deliveries[i].StreetAddress = updatedDetail.StreetAddress;
                        _deliveries[i].City = updatedDetail.City;
                        _deliveries[i].State = updatedDetail.State;
                        _deliveries[i].ZipCode = updatedDetail.ZipCode;
                        _deliveries[i].SpecialInstruction = updatedDetail.SpecialInstruction;
                        result++;
                    }
                }
            }
            
            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Selects a mock pickup delivery detail
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public PickupDeliveryDetail SelectPickupDeliveryDetail(int pickupDeliveryDetailID)
        {
            PickupDeliveryDetail detail = null;

            foreach (var delivery in _deliveries)
            {
                if (delivery.PickupDeliveryDetailID == pickupDeliveryDetailID)
                {
                    detail = delivery;
                }
            }

            return detail;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Fakes retrieving expired donation requests based on days threshold
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        public List<ExpiredDonationRequestVM> SelectExpiredDonationRequests(int daysThreshold = 30)
        {
            List<ExpiredDonationRequestVM> expiredRequests = new List<ExpiredDonationRequestVM>();

            var thresholdDate = DateTime.Now.AddDays(-daysThreshold);

            foreach (var request in _requests)
            {
                if (request.IsActive && request.StatusID == "Pending" && request.RequestDate < thresholdDate)
                {
                    string userEmail = "";
                    string givenName = "";
                    string familyName = "";

                    switch (request.UserID)
                    {
                        case "77777777-7777-7777-7777-777777777777":
                            userEmail = "Robert.C@CommunityResource.com";
                            givenName = "Robert";
                            familyName = "Clark";
                            break;
                        case "88888888-8888-8888-8888-888888888888":
                            userEmail = "Lisa.M@CommunityResource.com";
                            givenName = "Lisa";
                            familyName = "Martinez";
                            break;
                        case "99999999-9999-9999-9999-999999999999":
                            userEmail = "James.T@CommunityResource.com";
                            givenName = "James";
                            familyName = "Taylor";
                            break;
                        case "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa":
                            userEmail = "Patricia.L@CommunityResource.com";
                            givenName = "Patricia";
                            familyName = "Lewis";
                            break;
                        case "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb":
                            userEmail = "Charles.H@CommunityResource.com";
                            givenName = "Charles";
                            familyName = "Harris";
                            break;
                    }

                    string itemsSummary = "";
                    if (request.RequestLines != null && request.RequestLines.Any())
                    {
                        itemsSummary = string.Join(", ", request.RequestLines.Select(rl => $"{rl.ItemID} (Qty: {rl.Quantity})"));
                    }

                    expiredRequests.Add(new ExpiredDonationRequestVM
                    {
                        DonationRequestID = request.DonationRequestID,
                        UserID = request.UserID,
                        Email = userEmail,
                        GivenName = givenName,
                        FamilyName = familyName,
                        StreetAddress = request.StreetAddress,
                        City = request.City,
                        State = request.State,
                        ZipCode = request.ZipCode,
                        StatusID = request.StatusID,
                        PickupDeliveryDetailsID = request.PickupDeliveryDetailsID,
                        RequestDate = request.RequestDate,
                        IsActive = request.IsActive,
                        ItemsSummary = itemsSummary
                    });
                }
            }

            return expiredRequests;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Fakes updating a donation request status to Expired
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        public int UpdateDonationRequestToExpired(int donationRequestID)
        {
            int rows = 0;

            foreach (var request in _requests)
            {
                if (request.DonationRequestID == donationRequestID && 
                    request.IsActive && 
                    request.StatusID == "Pending")
                {
                    request.StatusID = "Expired";
                    rows = 1;
                    break;
                }
            }

            return rows;
        }
		
		/// <summary>
		/// Creator: Edward McKeown
		/// Created: 04/05/2026
		/// Summary: Fakes inserting a new PickupDeliveryDetail record and
		///          returns the next available fake PickupDeliveryDetailID.
		/// Last Updated By: Edward McKeown
		/// Last Updated: 04/05/2026
		/// What Was Changed: Initial Creation
		/// </summary>
		public int InsertPickupDeliveryDetail(string userID, string streetAddress,
			string city, string state, string zipCode, string specialInstruction)
		{
			if (string.IsNullOrWhiteSpace(userID))
			{
				throw new ApplicationException("UserID cannot be empty.");
			}

			// _deliveries is seeded at IDs 10000–10002; start the fake counter above that.
			int newID = _deliveries.Count > 0
				? _deliveries[_deliveries.Count - 1].PickupDeliveryDetailID + 1
				: 10003;

			_deliveries.Add(new PickupDeliveryDetail
			{
				PickupDeliveryDetailID = newID,
				UserID = userID,
				Status = "Pending",
				StreetAddress = streetAddress,
				City = city,
				State = state,
				ZipCode = zipCode,
				SpecialInstruction = specialInstruction ?? string.Empty
			});

			return newID;
		}
    }
}