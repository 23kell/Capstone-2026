using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/14/2026
    /// Summary: Fake implementation of IWalkInPeriodAccessor for unit testing
    ///         Provides in-memory data storage and manipulation without database dependency
    ///         Supports all CRRRUD operations for Walk-in Period management
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInPeriodAccessorFake : IWalkInPeriodAccessor
    {
        private List<WalkInPeriod> _walkInPeriods = new List<WalkInPeriod>();

        public WalkInPeriodAccessorFake()
        {
            // Initialize with default test data matching UI mockup scenarios

            // Period 1: Near capacity, active Tuesday afternoon walk-in (matches detail view mockup)
            _walkInPeriods.Add(new WalkInPeriod
            {
                PeriodID = "WI-2025-0342",
                ProviderID = "47474747-4747-4747-4747-474747474747",
                WalkInServiceType = "General Medical Consultation",
                ServiceName = "Tuesday Afternoon Walk-in",
                ServiceDescription = "General medical consultation walk-in service. Primary care, minor injuries, and health screenings available.",
                ServiceDate = new DateTime(2025, 10, 8),
                StartTime = new TimeSpan(13, 0, 0),
                EndTime = new TimeSpan(17, 0, 0),
                RecurringSchedule = "Every Tuesday",
                MaxCapacity = 20,
                CurrentClients = 17,
                SimultaneousClients = 5,
                UrgencyLevel = "Standard",
                AppointmentLocation = "Community Health Center - Building A",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "52401",
                Phone = "(319) 555-0198",
                Email = "walkin@healthcenter.org",
                Website = "www.communityhealthcenter.org",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills,Health Screenings",
                EligibilityRequirements = "Valid ID,Proof of residency or need,No appointment necessary",
                BeforeInstructions = "Arrive early if possible,Bring required documents,Check current wait times online",
                DuringInstructions = "Check in at front desk,Wait time varies by demand,Urgent cases prioritized",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed,Complete confidentiality maintained",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                RecommendedArrivalWindow = "Arrive 15-30 minutes before desired service time",
                SpecialRequirements = "Please arrive early if possible as wait times may vary. Urgent cases will be prioritized. If you're experiencing a medical emergency, please call 911 or visit the nearest emergency room. Bring any current medications or medical records if available.",
                TotalClientsServed = 348,
                Active = true,
                CreatedAt = new DateTime(2025, 3, 15, 10, 0, 0),
                UpdatedAt = new DateTime(2025, 9, 15, 14, 30, 0)
            });

            // Period 2: At capacity morning session (matches list view mockup)
            _walkInPeriods.Add(new WalkInPeriod
            {
                PeriodID = "WI-2025-0343",
                ProviderID = "47474747-4747-4747-4747-474747474747",
                WalkInServiceType = "Primary Care Service",
                ServiceName = "Morning Medical Clinic Walk-ins",
                ServiceDescription = "Morning walk-in clinic for primary care services.",
                ServiceDate = new DateTime(2025, 10, 4),
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(12, 0, 0),
                RecurringSchedule = "Every Monday, Wednesday, Friday",
                MaxCapacity = 15,
                CurrentClients = 15,
                SimultaneousClients = 3,
                UrgencyLevel = "Standard",
                AppointmentLocation = "Health Center, 789 Elm Ave",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "52401",
                Phone = "(319) 555-0198",
                Email = "walkin@healthcenter.org",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills",
                EligibilityRequirements = "Valid ID,Proof of residency or need",
                BeforeInstructions = "Arrive early if possible,Bring required documents",
                DuringInstructions = "Check in at front desk,Wait time varies by demand",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed",
                OnlineBooking = false,
                PhoneCheckIn = false,
                OnlineQueueSystem = true,
                RecommendedArrivalWindow = "Arrive by 7:30 AM for morning session",
                TotalClientsServed = 210,
                Active = true,
                CreatedAt = new DateTime(2025, 3, 15, 10, 0, 0),
                UpdatedAt = new DateTime(2025, 10, 4, 8, 0, 0)
            });

            // Period 3: Upcoming period with no current clients (matches list view mockup)
            _walkInPeriods.Add(new WalkInPeriod
            {
                PeriodID = "WI-2025-0344",
                ProviderID = "47474747-4747-4747-4747-474747474747",
                WalkInServiceType = "Primary Care Services",
                ServiceName = "Tomorrow Morning Walk-in",
                ServiceDescription = "Walk-in clinic for primary care services - upcoming session.",
                ServiceDate = new DateTime(2025, 10, 5),
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(12, 0, 0),
                MaxCapacity = 12,
                CurrentClients = 0,
                SimultaneousClients = 3,
                UrgencyLevel = "Standard",
                AppointmentLocation = "Health Center, 789 Elm Ave",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "52401",
                Phone = "(319) 555-0198",
                ServiceAreas = "General Check-ups,Minor Injuries",
                EligibilityRequirements = "Valid ID",
                OnlineBooking = false,
                PhoneCheckIn = false,
                OnlineQueueSystem = false,
                TotalClientsServed = 0,
                Active = true,
                CreatedAt = new DateTime(2025, 10, 1, 10, 0, 0),
                UpdatedAt = new DateTime(2025, 10, 1, 10, 0, 0)
            });

            // Period 4: Deactivated period for testing
            _walkInPeriods.Add(new WalkInPeriod
            {
                PeriodID = "WI-2025-0345",
                ProviderID = "47474747-4747-4747-4747-474747474747",
                WalkInServiceType = "Dental Services",
                ServiceName = "Wednesday Dental Walk-in",
                ServiceDescription = "Weekly dental walk-in service - DEACTIVATED.",
                ServiceDate = new DateTime(2025, 9, 25),
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(15, 0, 0),
                MaxCapacity = 10,
                CurrentClients = 0,
                SimultaneousClients = 2,
                UrgencyLevel = "Standard",
                AppointmentLocation = "Dental Clinic, 321 Oak St",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "52402",
                Phone = "(319) 555-0299",
                DeactivationReason = "Staffing shortage",
                DeactivationNotes = "Insufficient staff to maintain walk-in availability.",
                DeactivationTiming = "Immediate",
                TotalClientsServed = 85,
                Active = false,
                CreatedAt = new DateTime(2025, 1, 10, 8, 0, 0),
                UpdatedAt = new DateTime(2025, 9, 25, 12, 0, 0)
            });

            // Period 5: Urgent-level period for a different provider
            _walkInPeriods.Add(new WalkInPeriod
            {
                PeriodID = "WI-2025-0346",
                ProviderID = "98989898-9898-9898-9898-989898989898",
                WalkInServiceType = "Urgent Care",
                ServiceName = "Friday Urgent Walk-in",
                ServiceDescription = "Urgent care walk-in for non-emergency medical needs.",
                ServiceDate = new DateTime(2025, 10, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(18, 0, 0),
                MaxCapacity = 30,
                CurrentClients = 8,
                SimultaneousClients = 6,
                UrgencyLevel = "Urgent",
                AppointmentLocation = "Eastside Community Clinic",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "52401",
                Phone = "(319) 555-0606",
                Email = "info@eastsideclinic.org",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = true,
                TotalClientsServed = 120,
                Active = true,
                CreatedAt = new DateTime(2025, 9, 1, 8, 0, 0),
                UpdatedAt = new DateTime(2025, 10, 1, 8, 0, 0)
            });
        }

        // ==================== PUBLIC HELPER METHODS FOR TESTING ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Adds a fake walk-in period for testing
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public void AddFakeWalkInPeriod(WalkInPeriod period)
        {
            var existing = _walkInPeriods.FirstOrDefault(p => p.PeriodID.Equals(period.PeriodID));
            if (!Object.Equals(existing, null))
            {
                _walkInPeriods.Remove(existing);
            }
            _walkInPeriods.Add(period);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Clears all fake data (useful for test cleanup)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public void ClearFakeData()
        {
            _walkInPeriods.Clear();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Gets count of periods for verification
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int GetFakeCount()
        {
            return _walkInPeriods.Count;
        }

        // ==================== IWalkInPeriodAccessor IMPLEMENTATION ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Inserts a new walk-in period (CRS-SP-13)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public string InsertWalkInPeriod(WalkInPeriod walkInPeriod)
        {
            if (Object.Equals(walkInPeriod, null))
            {
                throw new ArgumentNullException(nameof(walkInPeriod));
            }

            // Generate test PeriodID
            string newPeriodID = GenerateTestPeriodId();
            walkInPeriod.PeriodID = newPeriodID;
            walkInPeriod.CreatedAt = DateTime.Now;
            walkInPeriod.UpdatedAt = DateTime.Now;
            walkInPeriod.Active = true;
            walkInPeriod.CurrentClients = 0;
            walkInPeriod.TotalClientsServed = 0;

            _walkInPeriods.Add(walkInPeriod);

            return newPeriodID;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves all walk-in periods for a provider (CRS-SP-14)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<WalkInPeriod> SelectAllWalkInPeriodsByProvider(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException("Provider ID cannot be null or empty", nameof(providerID));
            }

            return _walkInPeriods
                .Where(p => p.ProviderID.Equals(providerID))
                .OrderBy(p => p.ServiceDate)
                .ThenBy(p => p.StartTime)
                .ToList();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves filtered walk-in periods (CRS-SP-15)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<WalkInPeriod> SelectFilteredWalkInPeriods(
            string providerID,
            string walkInServiceType = null,
            string urgencyLevel = null,
            DateTime? serviceDate = null,
            bool? active = null)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException("Provider ID cannot be null or empty", nameof(providerID));
            }

            var filtered = _walkInPeriods.Where(p => p.ProviderID.Equals(providerID));

            if (!string.IsNullOrWhiteSpace(walkInServiceType))
            {
                filtered = filtered.Where(p =>
                    p.WalkInServiceType.Equals(walkInServiceType, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(urgencyLevel))
            {
                filtered = filtered.Where(p =>
                    p.UrgencyLevel.Equals(urgencyLevel, StringComparison.OrdinalIgnoreCase));
            }

            if (serviceDate.HasValue)
            {
                filtered = filtered.Where(p => p.ServiceDate.Date.Equals(serviceDate.Value.Date));
            }

            if (active.HasValue)
            {
                filtered = filtered.Where(p => p.Active.Equals(active.Value));
            }

            return filtered
                .OrderBy(p => p.ServiceDate)
                .ThenBy(p => p.StartTime)
                .ToList();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves a single walk-in period by PeriodID (CRS-SP-16)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInPeriod SelectWalkInPeriodById(string periodID)
        {
            if (string.IsNullOrWhiteSpace(periodID))
            {
                throw new ArgumentException("Period ID cannot be null or empty", nameof(periodID));
            }

            return _walkInPeriods.FirstOrDefault(p => p.PeriodID.Equals(periodID));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Updates an existing walk-in period with concurrency check (CRS-SP-17)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int UpdateWalkInPeriod(WalkInPeriod oldPeriod, WalkInPeriod newPeriod)
        {
            if (Object.Equals(oldPeriod, null))
            {
                throw new ArgumentNullException(nameof(oldPeriod));
            }

            if (Object.Equals(newPeriod, null))
            {
                throw new ArgumentNullException(nameof(newPeriod));
            }

            // Find existing period matching old values (optimistic concurrency check)
            var existingPeriod = _walkInPeriods.FirstOrDefault(p =>
                p.PeriodID.Equals(oldPeriod.PeriodID) &&
                p.WalkInServiceType.Equals(oldPeriod.WalkInServiceType) &&
                p.ServiceName.Equals(oldPeriod.ServiceName) &&
                p.ServiceDate.Equals(oldPeriod.ServiceDate) &&
                p.StartTime.Equals(oldPeriod.StartTime) &&
                p.EndTime.Equals(oldPeriod.EndTime) &&
                p.MaxCapacity.Equals(oldPeriod.MaxCapacity));

            if (Object.Equals(existingPeriod, null))
            {
                // Concurrency conflict - record has been modified
                return 0;
            }

            // Update all modifiable fields
            existingPeriod.WalkInServiceType = newPeriod.WalkInServiceType;
            existingPeriod.ServiceName = newPeriod.ServiceName;
            existingPeriod.ServiceDescription = newPeriod.ServiceDescription;
            existingPeriod.ServiceDate = newPeriod.ServiceDate;
            existingPeriod.StartTime = newPeriod.StartTime;
            existingPeriod.EndTime = newPeriod.EndTime;
            existingPeriod.RecurringSchedule = newPeriod.RecurringSchedule;
            existingPeriod.MaxCapacity = newPeriod.MaxCapacity;
            existingPeriod.SimultaneousClients = newPeriod.SimultaneousClients;
            existingPeriod.UrgencyLevel = newPeriod.UrgencyLevel;
            existingPeriod.AppointmentLocation = newPeriod.AppointmentLocation;
            existingPeriod.City = newPeriod.City;
            existingPeriod.State = newPeriod.State;
            existingPeriod.ZipCode = newPeriod.ZipCode;
            existingPeriod.Phone = newPeriod.Phone;
            existingPeriod.Email = newPeriod.Email;
            existingPeriod.Website = newPeriod.Website;
            existingPeriod.ServiceAreas = newPeriod.ServiceAreas;
            existingPeriod.EligibilityRequirements = newPeriod.EligibilityRequirements;
            existingPeriod.BeforeInstructions = newPeriod.BeforeInstructions;
            existingPeriod.DuringInstructions = newPeriod.DuringInstructions;
            existingPeriod.AfterInstructions = newPeriod.AfterInstructions;
            existingPeriod.OnlineBooking = newPeriod.OnlineBooking;
            existingPeriod.PhoneCheckIn = newPeriod.PhoneCheckIn;
            existingPeriod.OnlineQueueSystem = newPeriod.OnlineQueueSystem;
            existingPeriod.RecommendedArrivalWindow = newPeriod.RecommendedArrivalWindow;
            existingPeriod.SpecialRequirements = newPeriod.SpecialRequirements;
            existingPeriod.ModificationReason = newPeriod.ModificationReason;
            existingPeriod.UpdatedAt = DateTime.Now;

            return 1;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Deactivates a walk-in period (CRS-SP-18)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int DeactivateWalkInPeriod(string periodID, string reason, string notes, string timing)
        {
            if (string.IsNullOrWhiteSpace(periodID))
            {
                throw new ArgumentException("Period ID cannot be null or empty", nameof(periodID));
            }

            var period = _walkInPeriods.FirstOrDefault(p => p.PeriodID.Equals(periodID) && p.Active);
            if (Object.Equals(period, null))
            {
                return 0;
            }

            period.Active = false;
            period.DeactivationReason = reason;
            period.DeactivationNotes = notes;
            period.DeactivationTiming = timing;
            period.UpdatedAt = DateTime.Now;
            return 1;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Reactivates a previously deactivated walk-in period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int ActivateWalkInPeriod(string periodID)
        {
            if (string.IsNullOrWhiteSpace(periodID))
            {
                throw new ArgumentException("Period ID cannot be null or empty", nameof(periodID));
            }

            var period = _walkInPeriods.FirstOrDefault(p => p.PeriodID.Equals(periodID) && !p.Active);
            if (Object.Equals(period, null))
            {
                return 0;
            }

            period.Active = true;
            period.DeactivationReason = null;
            period.DeactivationNotes = null;
            period.DeactivationTiming = null;
            period.UpdatedAt = DateTime.Now;
            return 1;
        }

        // ==================== TEST ID GENERATION ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Generates a test PeriodID using consistent format
        ///         Format: WI-TEST-{YYYYMMDD}-{4-random}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private string GenerateTestPeriodId()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();

            string datePart = DateTime.Now.ToString("yyyyMMdd");
            string randomPart = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return $"WI-TEST-{datePart}-{randomPart}";
        }
    }
}