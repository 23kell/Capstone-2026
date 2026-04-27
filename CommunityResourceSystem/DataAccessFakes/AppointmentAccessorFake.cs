using System;
using System.Collections.Generic;
using System.Linq;

using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/10/2026
    /// Summary: Fake accessor for appointment service and booking data used in unit testing.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/10/2026
    /// What Was Changed:
    ///     Added an available conflict-testing slot so unit tests can verify
    ///     same-date-and-time appointment conflicts correctly.
    /// </summary>
    public class AppointmentAccessorFake : IAppointmentAccessor
    {
        private List<AppointmentService> _appointmentServices;
        private List<AppointmentSlot> _appointmentSlots;

        private void SeedData()
        {
            _appointmentServices = new List<AppointmentService>()
            {
                new AppointmentService
                {
                    AppointmentSlotID = 100000,
                    ProviderID = "47474747-4747-4747-4747-474747474747",
                    ServiceName = "Initial Consultation",
                    ServiceDescription = "Meet with a provider for an initial consultation.",
                    SlotDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                    SlotTime = new TimeOnly(10, 0, 0),
                    DurationMinutes = 60,
                    ServiceType = "Appointment",
                    Capacity = 1,
                    BookedCount = 0,
                    Status = "Available",

                    StreetAddress = "123 Provider Ave",
                    City = "Cedar Rapids",
                    State = "Iowa",
                    ZipCode = "52401",
                    Phone = "3195550101",
                    Email = "appointments@provider.org",
                    Website = "https://www.provider.org",

                    ServiceSpecialties = "General Assistance",
                    Requirements = "Bring needed documents.",
                    BeforeInstructions = "Arrive 10 minutes early.",
                    DuringInstructions = "Meet with the provider and discuss needs.",
                    AfterInstructions = "Review next steps and follow-up recommendations.",

                    OnlineBooking = true,
                    PhoneCheckIn = false,
                    OnlineQueueSystem = false,
                    AdvanceNotice = "Please schedule at least 24 hours in advance.",
                    SpecialRequirements = "Bring photo ID if available.",

                    DeactivationReason = null,
                    DeactivationNotes = null,
                    DeactivationTiming = null,
                    ModificationReason = null,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    DeactivatedAt = null
                },
                new AppointmentService
                {
                    AppointmentSlotID = 100001,
                    ProviderID = "47474747-4747-4747-4747-474747474747",
                    ServiceName = "Follow-Up Visit",
                    ServiceDescription = "Schedule a follow-up appointment.",
                    SlotDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
                    SlotTime = new TimeOnly(13, 0, 0),
                    DurationMinutes = 60,
                    ServiceType = "Appointment",
                    Capacity = 1,
                    BookedCount = 1,
                    Status = "Booked",

                    StreetAddress = "123 Provider Ave",
                    City = "Cedar Rapids",
                    State = "Iowa",
                    ZipCode = "52401",
                    Phone = "3195550101",
                    Email = "appointments@provider.org",
                    Website = "https://www.provider.org",

                    ServiceSpecialties = "Support",
                    Requirements = "Previous appointment required.",
                    BeforeInstructions = "Bring notes from your previous visit.",
                    DuringInstructions = "Review progress with the provider.",
                    AfterInstructions = "Receive updated action items.",

                    OnlineBooking = true,
                    PhoneCheckIn = false,
                    OnlineQueueSystem = false,
                    AdvanceNotice = "Please schedule at least 24 hours in advance.",
                    SpecialRequirements = null,

                    DeactivationReason = null,
                    DeactivationNotes = null,
                    DeactivationTiming = null,
                    ModificationReason = null,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    DeactivatedAt = null
                },
                new AppointmentService
                {
                    AppointmentSlotID = 100002,
                    ProviderID = "58585858-5858-5858-5858-585858585858",
                    ServiceName = "Conflict Test Slot",
                    ServiceDescription = "Available slot used to verify appointment time conflicts.",
                    SlotDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
                    SlotTime = new TimeOnly(13, 0, 0),
                    DurationMinutes = 60,
                    ServiceType = "Appointment",
                    Capacity = 1,
                    BookedCount = 0,
                    Status = "Available",

                    StreetAddress = "123 Provider Ave",
                    City = "Cedar Rapids",
                    State = "Iowa",
                    ZipCode = "52401",
                    Phone = "3195550101",
                    Email = "appointments@provider.org",
                    Website = "https://www.provider.org",

                    ServiceSpecialties = "Conflict Testing",
                    Requirements = "None.",
                    BeforeInstructions = "Arrive on time.",
                    DuringInstructions = "Standard visit.",
                    AfterInstructions = "Review next steps.",

                    OnlineBooking = true,
                    PhoneCheckIn = false,
                    OnlineQueueSystem = false,
                    AdvanceNotice = "Please schedule at least 24 hours in advance.",
                    SpecialRequirements = null,

                    DeactivationReason = null,
                    DeactivationNotes = null,
                    DeactivationTiming = null,
                    ModificationReason = null,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    DeactivatedAt = null
                },

                // Downtown Legal Center — Appointment provider (56565656)
                new AppointmentService
                {
                    AppointmentSlotID = 100003,
                    ProviderID = "56565656-5656-5656-5656-565656565656",
                    ServiceName = "Housing Rights Consultation",
                    ServiceDescription = "One-on-one legal consultation for tenants facing eviction or housing disputes.",
                    SlotDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                    SlotTime = new TimeOnly(9, 0, 0),
                    DurationMinutes = 60,
                    ServiceType = "Law",
                    Capacity = 1,
                    BookedCount = 0,
                    Status = "Available",
                    StreetAddress = "789 Court Ave",
                    City = "Cedar Rapids",
                    State = "Iowa",
                    ZipCode = "52402",
                    Phone = "3195550202",
                    Email = "john@legalcenter.org",
                    Website = "https://www.legalcenter.org",
                    ServiceSpecialties = "Housing Law,Eviction Defense,Tenant Rights",
                    Requirements = "Bring lease agreement,Valid photo ID",
                    BeforeInstructions = "Gather all housing documents before the session.",
                    DuringInstructions = "Discuss your situation with the attorney.",
                    AfterInstructions = "Receive a written summary of your legal options.",
                    OnlineBooking = true,
                    PhoneCheckIn = false,
                    OnlineQueueSystem = false,
                    AdvanceNotice = "At least 24 hours in advance.",
                    SpecialRequirements = null,
                    DeactivationReason = null,
                    DeactivationNotes = null,
                    DeactivationTiming = null,
                    ModificationReason = null,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    DeactivatedAt = null
                },

                new AppointmentService
                {
                    AppointmentSlotID = 100004,
                    ProviderID = "56565656-5656-5656-5656-565656565656",
                    ServiceName = "Small Claims Preparation",
                    ServiceDescription = "Legal guidance for filing or defending a small claims case.",
                    SlotDate = DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
                    SlotTime = new TimeOnly(14, 0, 0),
                    DurationMinutes = 60,
                    ServiceType = "Law",
                    Capacity = 1,
                    BookedCount = 0,
                    Status = "Available",
                    StreetAddress = "789 Court Ave",
                    City = "Cedar Rapids",
                    State = "Iowa",
                    ZipCode = "52402",
                    Phone = "3195550202",
                    Email = "john@legalcenter.org",
                    Website = "https://www.legalcenter.org",
                    ServiceSpecialties = "Civil Law,Small Claims,Court Preparation",
                    Requirements = "Bring court paperwork,Valid photo ID",
                    BeforeInstructions = "Prepare a timeline of events and gather evidence.",
                    DuringInstructions = "Review case details and discuss filing procedures.",
                    AfterInstructions = "Receive a next-steps checklist.",
                    OnlineBooking = true,
                    PhoneCheckIn = false,
                    OnlineQueueSystem = false,
                    AdvanceNotice = "At least 48 hours in advance.",
                    SpecialRequirements = null,
                    DeactivationReason = null,
                    DeactivationNotes = null,
                    DeactivationTiming = null,
                    ModificationReason = null,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    DeactivatedAt = null
                },

                // Eastside Community Clinic — Appointment provider (98989898)
                new AppointmentService
                {
                    AppointmentSlotID = 100005,
                    ProviderID = "98989898-9898-9898-9898-989898989898",
                    ServiceName = "Primary Care Checkup",
                    ServiceDescription = "General wellness checkup for uninsured and underinsured patients.",
                    SlotDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
                    SlotTime = new TimeOnly(9, 30, 0),
                    DurationMinutes = 30,
                    ServiceType = "Medical",
                    Capacity = 1,
                    BookedCount = 0,
                    Status = "Available",
                    StreetAddress = "987 Cedar St",
                    City = "Cedar Rapids",
                    State = "Iowa",
                    ZipCode = "52401",
                    Phone = "3195550606",
                    Email = "info@eastsideclinic.org",
                    Website = "https://www.eastsideclinic.org",
                    ServiceSpecialties = "Primary Care,Preventive Health,Chronic Disease",
                    Requirements = "Valid ID,Proof of income",
                    BeforeInstructions = "Complete intake forms online before arriving.",
                    DuringInstructions = "Meet with provider and discuss your health concerns.",
                    AfterInstructions = "Pick up prescriptions and schedule follow-up if needed.",
                    OnlineBooking = true,
                    PhoneCheckIn = true,
                    OnlineQueueSystem = false,
                    AdvanceNotice = "At least 24 hours in advance.",
                    SpecialRequirements = null,
                    DeactivationReason = null,
                    DeactivationNotes = null,
                    DeactivationTiming = null,
                    ModificationReason = null,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    DeactivatedAt = null
                },

                new AppointmentService
                {
                    AppointmentSlotID = 100006,
                    ProviderID = "98989898-9898-9898-9898-989898989898",
                    ServiceName = "Substance Abuse Counseling",
                    ServiceDescription = "Confidential counseling for individuals seeking support with substance use recovery.",
                    SlotDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14)),
                    SlotTime = new TimeOnly(16, 0, 0),
                    DurationMinutes = 60,
                    ServiceType = "Mental Health",
                    Capacity = 1,
                    BookedCount = 0,
                    Status = "Available",
                    StreetAddress = "987 Cedar St",
                    City = "Cedar Rapids",
                    State = "Iowa",
                    ZipCode = "52401",
                    Phone = "3195550606",
                    Email = "info@eastsideclinic.org",
                    Website = "https://www.eastsideclinic.org",
                    ServiceSpecialties = "Addiction Support,Recovery,Coping Strategies",
                    Requirements = "Intake assessment required,Consent forms signed",
                    BeforeInstructions = "Complete intake questionnaire and arrive 10 minutes early.",
                    DuringInstructions = "Discuss recovery goals and identify triggers.",
                    AfterInstructions = "Receive community resource referrals and schedule follow-up.",
                    OnlineBooking = true,
                    PhoneCheckIn = true,
                    OnlineQueueSystem = false,
                    AdvanceNotice = "At least 24 hours in advance.",
                    SpecialRequirements = null,
                    DeactivationReason = null,
                    DeactivationNotes = null,
                    DeactivationTiming = null,
                    ModificationReason = null,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    DeactivatedAt = null
                }
            };

            _appointmentSlots = new List<AppointmentSlot>()
            {
                new AppointmentSlot
                {
                    BookingID = 100000,
                    AppointmentSlotID = 100001,
                    UserID = "11111111-1111-1111-1111-111111111111",
                    Status = "Confirmed",
                    BookedAt = DateTime.Now.AddDays(-1),
                    CancelledAt = null,
                    Notes = "Existing appointment",
                    ContactName = "John Doe",
                    PhoneNumber = "3195551111",
                    Email = "john@example.com",
                    CreatedAt = DateTime.Now.AddDays(-1)
                }
            };
        }

        public AppointmentAccessorFake()
        {
            _appointmentServices = new List<AppointmentService>();
            _appointmentSlots = new List<AppointmentSlot>();
            SeedData();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Returns all available appointment services for the specified provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/14/2026
        /// What Was Changed: Lists made static so bookings persist across instances.
        /// </summary>
        public List<AppointmentService> SelectAvailableAppointmentServicesByProvider(string providerID)
        {
            return _appointmentServices
                .Where(s => s.ProviderID == providerID &&
                            s.Status == "Available" &&
                            s.BookedCount < s.Capacity &&
                            s.Active)
                .ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Returns the appointment service that matches the specified appointment slot ID.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: No functional changes.
        /// </summary>
        public AppointmentService? SelectAppointmentServiceByID(int appointmentSlotID)
        {
            return _appointmentServices.FirstOrDefault(s => s.AppointmentSlotID == appointmentSlotID);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Checks whether the specified user already has a confirmed appointment
        ///          at the same date and time as the selected appointment slot.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: No functional changes.
        /// </summary>
        public bool CheckUserAppointmentConflict(string userID, int appointmentSlotID)
        {
            AppointmentService? target = _appointmentServices.FirstOrDefault(s => s.AppointmentSlotID == appointmentSlotID);

            if (target == null)
            {
                return false;
            }

            foreach (AppointmentSlot booking in _appointmentSlots.Where(b => b.UserID == userID && b.Status == "Confirmed"))
            {
                AppointmentService? bookedService = _appointmentServices.FirstOrDefault(s => s.AppointmentSlotID == booking.AppointmentSlotID);

                if (bookedService != null &&
                    bookedService.SlotDate == target.SlotDate &&
                    bookedService.SlotTime == target.SlotTime)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Checks whether the specified appointment service has remaining capacity.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: No functional changes.
        /// </summary>
        public bool CheckAppointmentServiceCapacity(int appointmentSlotID)
        {
            AppointmentService? service = _appointmentServices.FirstOrDefault(s => s.AppointmentSlotID == appointmentSlotID);

            if (service == null)
            {
                return false;
            }

            return service.Active &&
                   service.Status == "Available" &&
                   service.BookedCount < service.Capacity;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Creates a fake booking for the specified appointment slot if capacity
        ///          exists and the user has no conflicting appointment.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: No functional changes.
        /// </summary>
        public int InsertAppointmentSlot(
            int appointmentSlotID,
            string userID,
            string? notes,
            string contactName,
            string phoneNumber,
            string email)
        {
            AppointmentService? service = _appointmentServices.FirstOrDefault(s => s.AppointmentSlotID == appointmentSlotID);

            if (service == null || !service.Active || service.BookedCount >= service.Capacity || service.Status != "Available")
            {
                return 0;
            }

            if (CheckUserAppointmentConflict(userID, appointmentSlotID))
            {
                return 0;
            }

            int newID = _appointmentSlots.Count > 0 ? _appointmentSlots.Max(b => b.BookingID) + 1 : 100000;

            _appointmentSlots.Add(new AppointmentSlot
            {
                BookingID = newID,
                AppointmentSlotID = appointmentSlotID,
                UserID = userID,
                Status = "Confirmed",
                BookedAt = DateTime.Now,
                CancelledAt = null,
                Notes = notes,
                ContactName = contactName,
                PhoneNumber = phoneNumber,
                Email = email,
                CreatedAt = DateTime.Now
            });

            service.BookedCount += 1;
            service.UpdatedAt = DateTime.Now;

            if (service.BookedCount >= service.Capacity)
            {
                service.Status = "Booked";
            }

            return newID;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Returns all fake appointment bookings for the specified user.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: No functional changes.
        /// </summary>
        public List<AppointmentSlot> SelectAppointmentsByUserID(string userID)
        {
            return _appointmentSlots.Where(b => b.UserID == userID).ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Returns all fake appointment bookings associated with the specified provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: No functional changes.
        /// </summary>
        public List<AppointmentSlot> SelectAppointmentsByProviderID(string providerID)
        {
            List<int> slotIDs = _appointmentServices
                .Where(s => s.ProviderID == providerID)
                .Select(s => s.AppointmentSlotID)
                .ToList();

            return _appointmentSlots
                .Where(b => slotIDs.Contains(b.AppointmentSlotID))
                .ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Cancels a confirmed booking owned by the specified user. Updates
        ///          Status, CancelledAt, and CancelReason on the booking, then decrements
        ///          BookedCount on the service and resets its Status if it was Booked.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation — SR-UC-22.
        /// </summary>
        public bool CancelAppointmentSlot(int bookingID, string userID, string? cancelReason)
        {
            AppointmentSlot? booking = _appointmentSlots
                .FirstOrDefault(b => b.BookingID == bookingID
                                  && b.UserID    == userID
                                  && b.Status    == "Confirmed");

            if (booking == null)
            {
                return false;
            }

            booking.Status       = "Cancelled";
            booking.CancelledAt  = DateTime.Now;
            booking.CancelReason = cancelReason;

            AppointmentService? service = _appointmentServices
                .FirstOrDefault(s => s.AppointmentSlotID == booking.AppointmentSlotID);

            if (service != null && service.BookedCount > 0)
            {
                service.BookedCount -= 1;
                service.UpdatedAt    = DateTime.Now;

                if (service.Status == "Booked" && service.BookedCount < service.Capacity)
                {
                    service.Status = "Available";
                }
            }

            return true;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns upcoming confirmed bookings for a user joined with service data.
        ///          Only bookings with Status = Confirmed and SlotDate >= today are returned.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation — SR-UC-23.
        /// </summary>
        public List<AppointmentSlotVM> SelectUpcomingAppointmentsByUserID(string userID)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            return _appointmentSlots
                .Where(b => b.UserID == userID && b.Status == "Confirmed")
                .Select(b =>
                {
                    AppointmentService? svc = _appointmentServices
                        .FirstOrDefault(s => s.AppointmentSlotID == b.AppointmentSlotID);

                    if (svc == null || svc.SlotDate < today)
                    {
                        return null;
                    }

                    return new AppointmentSlotVM
                    {
                        BookingID         = b.BookingID,
                        AppointmentSlotID = b.AppointmentSlotID,
                        UserID            = b.UserID,
                        Status            = b.Status,
                        BookedAt          = b.BookedAt,
                        CancelledAt       = b.CancelledAt,
                        Notes             = b.Notes,
                        ContactName       = b.ContactName,
                        PhoneNumber       = b.PhoneNumber,
                        Email             = b.Email,
                        CreatedAt         = b.CreatedAt,
                        CancelReason      = b.CancelReason,
                        ProviderID        = svc.ProviderID,
                        ServiceName       = svc.ServiceName,
                        SlotDate          = svc.SlotDate,
                        SlotTime          = svc.SlotTime,
                        DurationMinutes   = svc.DurationMinutes,
                        ServiceType       = svc.ServiceType,
                        StreetAddress     = svc.StreetAddress,
                        City              = svc.City,
                        State             = svc.State,
                        ZipCode           = svc.ZipCode,
                        ProviderPhone     = svc.Phone,
                        ProviderEmail     = svc.Email
                    };
                })
                .Where(vm => vm != null)
                .Cast<AppointmentSlotVM>()
                .OrderBy(vm => vm.SlotDate)
                .ThenBy(vm => vm.SlotTime)
                .ToList();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/25/2026
        /// Summary: Returns a paginated list of bookable appointment service slots.
        ///          Filters the in-memory list by Status and ServiceType when those
        ///          parameters are not null, empty, or "All", then paginates and
        ///          wraps the results in a PaginatedResult.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/25/2026
        /// What Was Changed: Initial Creation — satisfies IAppointmentAccessor contract
        ///                   added for the Schedule Appointment booking flow.
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServicesForBookingPaginated(
            string status, string serviceType, int pageNumber, int pageSize)
        {
            IEnumerable<AppointmentService> query = _appointmentServices.Where(s => s.Active);

            if (!string.IsNullOrWhiteSpace(status) &&
                !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s =>
                    s.Status != null &&
                    s.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(serviceType) &&
                !serviceType.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s =>
                    s.ServiceType != null &&
                    s.ServiceType.Equals(serviceType, StringComparison.OrdinalIgnoreCase));
            }

            List<AppointmentService> filtered = query.ToList();
            int totalCount = filtered.Count;
            int totalPages = pageSize > 0
                ? (int)Math.Ceiling(totalCount / (double)pageSize)
                : 0;

            List<AppointmentServiceVM> items = filtered
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new AppointmentServiceVM
                {
                    AppointmentSlotID   = s.AppointmentSlotID,
                    ProviderID          = s.ProviderID,
                    ServiceName         = s.ServiceName,
                    ProviderName        = s.ProviderID,
                    ServiceDescription  = s.ServiceDescription,
                    SlotDate            = s.SlotDate,
                    SlotTime            = s.SlotTime,
                    DurationMinutes     = s.DurationMinutes,
                    ServiceType         = s.ServiceType,
                    Capacity            = s.Capacity,
                    BookedCount         = s.BookedCount,
                    Status              = s.Status,
                    Active              = s.Active,
                    StreetAddress       = s.StreetAddress,
                    City                = s.City,
                    State               = s.State,
                    ZipCode             = s.ZipCode,
                    Phone               = s.Phone,
                    Email               = s.Email,
                    Website             = s.Website,
                    ServiceSpecialties  = s.ServiceSpecialties,
                    Requirements        = s.Requirements,
                    BeforeInstructions  = s.BeforeInstructions,
                    DuringInstructions  = s.DuringInstructions,
                    AfterInstructions   = s.AfterInstructions,
                    OnlineBooking       = s.OnlineBooking,
                    PhoneCheckIn        = s.PhoneCheckIn,
                    OnlineQueueSystem   = s.OnlineQueueSystem,
                    AdvanceNotice       = s.AdvanceNotice,
                    SpecialRequirements = s.SpecialRequirements,
                    DeactivationReason  = s.DeactivationReason,
                    DeactivationNotes   = s.DeactivationNotes,
                    DeactivationTiming  = s.DeactivationTiming,
                    ModificationReason  = s.ModificationReason,
                    CreatedAt           = s.CreatedAt,
                    UpdatedAt           = s.UpdatedAt,
                    DeactivatedAt       = s.DeactivatedAt
                })
                .ToList();

            return new PaginatedResult<AppointmentServiceVM>
            {
                Item       = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize   = pageSize,
                TotalPages = totalPages
            };
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/25/2026
        /// Summary: Returns a paginated list of bookable appointment service slots for
        ///          a specific provider. Filters the in-memory list by ProviderID, and
        ///          optionally by Status and ServiceType, then paginates and wraps the
        ///          results in a PaginatedResult.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/25/2026
        /// What Was Changed: Initial Creation — satisfies IAppointmentAccessor contract
        ///                   added for the Schedule Appointment booking flow.
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServicesForBookingByProviderPaginated(
            string providerID, string status, string serviceType, int pageNumber, int pageSize)
        {
            IEnumerable<AppointmentService> query = _appointmentServices
                .Where(s => s.Active && s.ProviderID == providerID);

            if (!string.IsNullOrWhiteSpace(status) &&
                !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s =>
                    s.Status != null &&
                    s.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(serviceType) &&
                !serviceType.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s =>
                    s.ServiceType != null &&
                    s.ServiceType.Equals(serviceType, StringComparison.OrdinalIgnoreCase));
            }

            List<AppointmentService> filtered = query.ToList();
            int totalCount = filtered.Count;
            int totalPages = pageSize > 0
                ? (int)Math.Ceiling(totalCount / (double)pageSize)
                : 0;

            List<AppointmentServiceVM> items = filtered
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new AppointmentServiceVM
                {
                    AppointmentSlotID   = s.AppointmentSlotID,
                    ProviderID          = s.ProviderID,
                    ServiceName         = s.ServiceName,
                    ProviderName        = s.ProviderID,
                    ServiceDescription  = s.ServiceDescription,
                    SlotDate            = s.SlotDate,
                    SlotTime            = s.SlotTime,
                    DurationMinutes     = s.DurationMinutes,
                    ServiceType         = s.ServiceType,
                    Capacity            = s.Capacity,
                    BookedCount         = s.BookedCount,
                    Status              = s.Status,
                    Active              = s.Active,
                    StreetAddress       = s.StreetAddress,
                    City                = s.City,
                    State               = s.State,
                    ZipCode             = s.ZipCode,
                    Phone               = s.Phone,
                    Email               = s.Email,
                    Website             = s.Website,
                    ServiceSpecialties  = s.ServiceSpecialties,
                    Requirements        = s.Requirements,
                    BeforeInstructions  = s.BeforeInstructions,
                    DuringInstructions  = s.DuringInstructions,
                    AfterInstructions   = s.AfterInstructions,
                    OnlineBooking       = s.OnlineBooking,
                    PhoneCheckIn        = s.PhoneCheckIn,
                    OnlineQueueSystem   = s.OnlineQueueSystem,
                    AdvanceNotice       = s.AdvanceNotice,
                    SpecialRequirements = s.SpecialRequirements,
                    DeactivationReason  = s.DeactivationReason,
                    DeactivationNotes   = s.DeactivationNotes,
                    DeactivationTiming  = s.DeactivationTiming,
                    ModificationReason  = s.ModificationReason,
                    CreatedAt           = s.CreatedAt,
                    UpdatedAt           = s.UpdatedAt,
                    DeactivatedAt       = s.DeactivatedAt
                })
                .ToList();

            return new PaginatedResult<AppointmentServiceVM>
            {
                Item       = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize   = pageSize,
                TotalPages = totalPages
            };
        }
    }
}
