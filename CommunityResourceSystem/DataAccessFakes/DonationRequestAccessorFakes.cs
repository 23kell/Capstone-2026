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
    /// Creator: Cooper Wilson
    /// Created: 03/05/2026
    /// Summary: Data fakes for donation requests as well as
    ///          methods to retrieve said data
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestAccessorFakes : IDonationRequestAccessor
    {
        List<DonationRequest> _requests = null;

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Instantiates sample data that stands in for external data
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequestAccessorFakes()
        {
            _requests = new List<DonationRequest>
            {
                // Record 1: Robert Clark
                new DonationRequest
                {
                    RequestID = 10000,
                    UserID = "77777777-7777-7777-7777-777777777777",
                    StreetAddress = "707 Grand Ave",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50311",
                    Status = "Pending",
                    RequestDate = new DateTime(2026, 03, 01),
                    Active = true,
                    DeliveryDetail = new PickupDeliveryDetail
                    {
                        PickupDeliveryDetailID = 10000,
                        UserID = "77777777-7777-7777-7777-777777777777",
                        Status = "Pending",
                        StreetAddress = "707 Grand Ave",
                        City = "Des Moines",
                        State = "IA",
                        ZipCode = "50311",
                        SpecialInstruction = "Ring doorbell"
                    },
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "Dell Laptop", Quantity = 1, Perishable = false, Status = "Pending" },
                        new DonationRequestLine { ItemID = "Plastic Cup", Quantity = 8, Perishable = false, Status = "Pending" }
                    }
                },

                // Record 2: Lisa Martinez
                new DonationRequest
                {
                    RequestID = 10001,
                    UserID = "88888888-8888-8888-8888-888888888888",
                    StreetAddress = "808 1st Ave",
                    City = "Cedar Rapids",
                    State = "IA",
                    ZipCode = "52404",
                    Status = "Approved",
                    RequestDate = new DateTime(2026, 03, 02),
                    Active = true,
                    DeliveryDetail = new PickupDeliveryDetail
                    {
                        PickupDeliveryDetailID = 10001,
                        UserID = "88888888-8888-8888-8888-888888888888",
                        Status = "Approved",
                        StreetAddress = "808 1st Ave",
                        City = "Cedar Rapids",
                        State = "IA",
                        ZipCode = "52404",
                        SpecialInstruction = "Leave at back door"
                    },
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "HP Laptop", Quantity = 1, Perishable = false, Status = "Completed" }
                    }
                },

                // Record 3: James Taylor
                new DonationRequest
                {
                    RequestID = 10002,
                    UserID = "99999999-9999-9999-9999-999999999999",
                    StreetAddress = "909 Locust St",
                    City = "Davenport",
                    State = "IA",
                    ZipCode = "52803",
                    Status = "Completed",
                    RequestDate = new DateTime(2026, 03, 03),
                    Active = true,
                    DeliveryDetail = new PickupDeliveryDetail
                    {
                        PickupDeliveryDetailID = 10002,
                        UserID = "99999999-9999-9999-9999-999999999999",
                        Status = "Completed",
                        StreetAddress = "909 Locust St",
                        City = "Davenport",
                        State = "IA",
                        ZipCode = "52803",
                        SpecialInstruction = "Call when arriving"
                    },
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "Mug", Quantity = 4, Perishable = false, Status = "Pending" }
                    }
                },

                // Record 4: Patricia Lewis
                new DonationRequest
                {
                    RequestID = 10003,
                    UserID = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
                    StreetAddress = "1010 Hamilton Blvd",
                    City = "Sioux City",
                    State = "IA",
                    ZipCode = "51104",
                    Status = "Pending",
                    RequestDate = new DateTime(2026, 03, 04),
                    Active = true,
                    DeliveryDetail = new PickupDeliveryDetail
                    {
                        PickupDeliveryDetailID = 10003,
                        UserID = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
                        Status = "Pending",
                        StreetAddress = "1010 Hamilton Blvd",
                        City = "Sioux City",
                        State = "IA",
                        ZipCode = "51104",
                        SpecialInstruction = "Gate code 1234"
                    },
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "Plastic Cup", Quantity = 15, Perishable = false, Status = "Pending" }
                    }
                },

                // Record 5: Charles Harris 1st DonationRequest
                new DonationRequest
                {
                    RequestID = 10004,
                    UserID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                    StreetAddress = "1111 Walnut St",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50312",
                    Status = "InProgress",
                    RequestDate = new DateTime(2026, 03, 05),
                    Active = true,
                    DeliveryDetail = new PickupDeliveryDetail
                    {
                        PickupDeliveryDetailID = 10004,
                        UserID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                        Status = "InProgress",
                        StreetAddress = "1111 Walnut St",
                        City = "Des Moines",
                        State = "IA",
                        ZipCode = "50312",
                        SpecialInstruction = "Apartment 3B"
                    },
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "Mug", Quantity = 3, Perishable = false, Status = "Completed" }
                    }
                },

                // Record 5: Charles Harris 2nd DonationRequest
                new DonationRequest
                {
                    RequestID = 10005,
                    UserID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                    StreetAddress = "1111 Walnut St",
                    City = "Des Moines",
                    State = "IA",
                    ZipCode = "50312",
                    Status = "InProgress",
                    RequestDate = new DateTime(2026, 03, 05),
                    Active = true,
                    DeliveryDetail = new PickupDeliveryDetail
                    {
                        PickupDeliveryDetailID = 10005,
                        UserID = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                        Status = "InProgress",
                        StreetAddress = "1111 Walnut St",
                        City = "Des Moines",
                        State = "IA",
                        ZipCode = "50312",
                        SpecialInstruction = "Apartment 3B"
                    },
                    RequestLines = new List<DonationRequestLine>
                    {
                        new DonationRequestLine { ItemID = "Mug", Quantity = 3, Perishable = false, Status = "Completed" },
                        new DonationRequestLine { ItemID = "Plastic Cup", Quantity = 15, Perishable = false, Status = "Pending" }
                    }
                }
            };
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
                if(request.RequestID == donationRequestID)
                {
                    request.Active = false;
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
                if (_requests[i].RequestID == donationRequestID)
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
    }
}
