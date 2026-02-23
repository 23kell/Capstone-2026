using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/03/2026
    /// Summary: Fake implementation of IServiceProviderAccessor for unit testing
    ///         Provides in-memory data storage and manipulation without database dependency
    ///         UPDATED: Now supports multi-provider scenarios and secure ID generation
    /// Last updated by: Edward McKeown
    /// Last updated: 02/03/2026
    /// Changes: Initial Creation.
    /// </summary>
    public class ServiceProviderAccessorFake : IServiceProviderAccessor
    {
        private List<ServiceProvider> _serviceProviders = new List<ServiceProvider>();

        public ServiceProviderAccessorFake()
        {
            // Initialize with default test data using SECURE ID FORMAT
            // Format: SP-{YYYYMMDD}-{6-random} and USER-{YYYYMMDD}-{6-random}

            _serviceProviders.Add(new ServiceProvider
            {
                ProviderID = "47474747-4747-4747-4747-474747474747",
                UserID = "11111111-1111-1111-1111-111111111111",
                OrganizationName = "Cedar Rapids Food Pantry",
                ContactName = "Maria Johnson",
                Email = "maria@crfoodpantry.org",
                PhoneNumber = "(319) 555-0101",
                Address = "1234 Main St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Walk-in",
                Description = "Emergency food assistance",
                Website = "https://www.crfoodpantry.org",
                OperatingHours = "Mon-Fri 9am-5pm",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills,Health Screenings",
                EligibilityRequirements = "Valid ID,Proof of residency or need,No appointment necessary",
                BeforeInstructions = "Arrive early if possible,Bring required documents",
                DuringInstructions = "Check in at front desk,Wait time varies by demand",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                RecommendedArrivalWindow = "Arrive 15-30 minutes before desired service time",
                Active = true,
                CreatedAt = new DateTime(2025, 1, 15, 10, 30, 0),
                UpdatedAt = new DateTime(2025, 1, 15, 10, 30, 0)
            });

            _serviceProviders.Add(new ServiceProvider
            {
                ProviderID = "56565656-5656-5656-5656-565656565656",
                UserID = "22222222-2222-2222-2222-222222222222",
                OrganizationName = "Downtown Legal Center",
                ContactName = "John Smith",
                Email = "john@legalcenter.org",
                PhoneNumber = "(319) 555-0202",
                Address = "789 Court Ave",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52402",
                ServiceType = "Appointment",
                Description = "Free legal consultations",
                Website = "https://www.legalcenter.org",
                OperatingHours = "Mon-Thu 9am-5pm",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills,Health Screenings",
                EligibilityRequirements = "Valid ID,Proof of residency or need,No appointment necessary",
                BeforeInstructions = "Arrive early if possible,Bring required documents",
                DuringInstructions = "Check in at front desk,Wait time varies by demand",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                RecommendedArrivalWindow = "Arrive 15-30 minutes before desired service time",
                Active = true,
                CreatedAt = new DateTime(2025, 1, 15, 14, 20, 0),
                UpdatedAt = new DateTime(2025, 1, 15, 14, 20, 0)
            });

            _serviceProviders.Add(new ServiceProvider
            {
                ProviderID = "35353535-3535-3535-3535-353535353535",
                UserID = "33333333-3333-3333-3333-333333333333",
                OrganizationName = "Emergency Shelter Services",
                ContactName = "Sarah Williams",
                Email = "sarah@shelter.org",
                PhoneNumber = "(319) 555-0303",
                Address = "456 Oak St",
                City = "Iowa City",
                State = "Iowa",
                ZipCode = "52240",
                ServiceType = "Emergency",
                Description = "24/7 emergency shelter",
                Website = "https://www.emergencyshelter.org",
                OperatingHours = "24/7",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills,Health Screenings",
                EligibilityRequirements = "Valid ID,Proof of residency or need,No appointment necessary",
                BeforeInstructions = "Arrive early if possible,Bring required documents",
                DuringInstructions = "Check in at front desk,Wait time varies by demand",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                RecommendedArrivalWindow = "Arrive 15-30 minutes before desired service time",
                Active = true,
                CreatedAt = new DateTime(2025, 1, 16, 9, 15, 0),
                UpdatedAt = new DateTime(2025, 1, 16, 9, 15, 0)
            });

            _serviceProviders.Add(new ServiceProvider
            {
                ProviderID = "86868686-8686-8686-8686-868686868686",
                UserID = "44444444-4444-4444-4444-444444444444",
                OrganizationName = "Inactive Provider",
                ContactName = "Bob Jones",
                Email = "bob@inactive.org",
                PhoneNumber = "(319) 555-0404",
                Address = "999 Test St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52403",
                ServiceType = "Walk-in",
                Description = "Inactive service",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills,Health Screenings",
                EligibilityRequirements = "Valid ID,Proof of residency or need,No appointment necessary",
                BeforeInstructions = "Arrive early if possible,Bring required documents",
                DuringInstructions = "Check in at front desk,Wait time varies by demand",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                RecommendedArrivalWindow = "Arrive 15-30 minutes before desired service time",
                Active = false,
                CreatedAt = new DateTime(2024, 1, 10, 8, 0, 0),
                UpdatedAt = new DateTime(2026, 1, 1, 12, 0, 0)
            });

            // ===================================================================
            // MULTI-PROVIDER TEST DATA: USER-20250105-E3Y6Z9 manages TWO organizations
            // ===================================================================
            _serviceProviders.Add(new ServiceProvider
            {
                ProviderID = "98989898-9898-9898-9898-989898989898",
                UserID = "55555555-5555-5555-5555-555555555555",
                OrganizationName = "Eastside Community Clinic",
                ContactName = "Michael Miller",
                Email = "info@eastsideclinic.org",
                PhoneNumber = "(319) 555-0606",
                Address = "987 Cedar St",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52401",
                ServiceType = "Appointment",
                Description = "Free and low-cost medical care",
                Website = "https://www.eastsideclinic.org",
                OperatingHours = "Mon-Fri 8am-6pm, Sat 9am-1pm",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills,Health Screenings",
                EligibilityRequirements = "Valid ID,Proof of residency or need,No appointment necessary",
                BeforeInstructions = "Arrive early if possible,Bring required documents",
                DuringInstructions = "Check in at front desk,Wait time varies by demand",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                RecommendedArrivalWindow = "Arrive 15-30 minutes before desired service time",
                Active = true,
                CreatedAt = new DateTime(2025, 1, 20, 8, 0, 0),
                UpdatedAt = new DateTime(2025, 1, 20, 8, 0, 0)
            });

            _serviceProviders.Add(new ServiceProvider
            {
                ProviderID = "62626262-6262-6262-6262-626262626262",
                UserID = "55555555-5555-5555-5555-555555555555",  // Same UserID (multi-provider)
                OrganizationName = "Westside Dental Care",
                ContactName = "Michael Miller",
                Email = "contact@westsidedental.org",
                PhoneNumber = "(319) 555-0607",
                Address = "456 Westside Blvd",
                City = "Cedar Rapids",
                State = "Iowa",
                ZipCode = "52404",
                ServiceType = "Appointment",
                Description = "Comprehensive dental services for underserved populations",
                Website = "https://www.westsidedental.org",
                OperatingHours = "Tue-Thu 9am-5pm by appointment",
                ServiceAreas = "General Check-ups,Minor Injuries,Prescription Refills,Health Screenings",
                EligibilityRequirements = "Valid ID,Proof of residency or need,No appointment necessary",
                BeforeInstructions = "Arrive early if possible,Bring required documents",
                DuringInstructions = "Check in at front desk,Wait time varies by demand",
                AfterInstructions = "Receive follow-up instructions,Schedule appointment if needed",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                RecommendedArrivalWindow = "Arrive 15-30 minutes before desired service time",
                Active = true,
                CreatedAt = new DateTime(2025, 1, 20, 10, 30, 0),
                UpdatedAt = new DateTime(2025, 1, 20, 10, 30, 0)
            });
        }

        // ==================== PUBLIC HELPER METHODS FOR TESTING ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Adds a fake service provider for testing
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public void AddFakeServiceProvider(ServiceProvider provider)
        {
            var existing = _serviceProviders.FirstOrDefault(p => p.ProviderID == provider.ProviderID);
            if (existing != null)
            {
                _serviceProviders.Remove(existing);
            }
            _serviceProviders.Add(provider);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Clears all fake data (useful for test cleanup)
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public void ClearFakeData()
        {
            _serviceProviders.Clear();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Gets count of providers for verification
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int GetProviderCount()
        {
            return _serviceProviders.Count;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Gets count of providers for a specific user (for testing multi-provider scenarios)
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int GetProviderCountForUser(string userID)
        {
            return _serviceProviders.Count(p => p.UserID == userID);
        }

        // ==================== INTERFACE IMPLEMENTATION ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: 
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>

        public string InsertServiceProvider(ServiceProvider serviceProvider)
        {
            if (serviceProvider == null)
            {
                throw new ArgumentNullException(nameof(serviceProvider));
            }

            // Check for duplicate email
            if (_serviceProviders.Any(p => p.Email.Equals(serviceProvider.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("A service provider with this email already exists.");
            }

            // Generate new ProviderID using secure format
            // Format: SP-{YYYYMMDD}-{6-random}
            string newProviderID = GenerateTestProviderId();

            // Create new provider with generated ID
            var newProvider = new ServiceProvider
            {
                ProviderID = newProviderID,
                UserID = serviceProvider.UserID,
                OrganizationName = serviceProvider.OrganizationName,
                ContactName = serviceProvider.ContactName,
                Email = serviceProvider.Email,
                PhoneNumber = serviceProvider.PhoneNumber,
                Address = serviceProvider.Address,
                City = serviceProvider.City,
                State = serviceProvider.State,
                ZipCode = serviceProvider.ZipCode,
                ServiceType = serviceProvider.ServiceType,
                Description = serviceProvider.Description,
                Website = serviceProvider.Website,
                OperatingHours = serviceProvider.OperatingHours,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _serviceProviders.Add(newProvider);
            return newProviderID;
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: 
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ServiceProvider> SelectAllServiceProviders()
        {
            return _serviceProviders.ToList();
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: 
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ServiceProvider> SelectFilteredServiceProviders(
            string serviceType = null,
            string city = null,
            string state = null,
            bool? active = null)
        {
            var filtered = _serviceProviders.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(serviceType))
            {
                filtered = filtered.Where(p => p.ServiceType.Equals(serviceType, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                filtered = filtered.Where(p => p.City.Equals(city, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(state))
            {
                filtered = filtered.Where(p => p.State.Equals(state, StringComparison.OrdinalIgnoreCase));
            }

            if (active.HasValue)
            {
                filtered = filtered.Where(p => p.Active == active.Value);
            }

            return filtered.ToList();
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: 
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ServiceProvider SelectServiceProviderById(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException("Provider ID cannot be null or empty", nameof(providerID));
            }

            return _serviceProviders.FirstOrDefault(p => p.ProviderID == providerID);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: DEPRECATED: Returns FIRST provider for user (for backwards compatibility)
        ///         Use SelectServiceProvidersByUserId for multi-provider scenarios
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ServiceProvider SelectServiceProviderByUserId(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentException("User ID cannot be null or empty", nameof(userID));
            }

            return _serviceProviders.FirstOrDefault(p => p.UserID == userID);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: NEW MULTI-PROVIDER METHOD: Returns ALL providers for a user
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ServiceProvider> SelectServiceProvidersByUserId(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentException("User ID cannot be null or empty", nameof(userID));
            }

            return _serviceProviders.Where(p => p.UserID == userID).ToList();
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: 
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int UpdateServiceProvider(ServiceProvider oldProvider, ServiceProvider newProvider)
        {
            if (oldProvider == null)
            {
                throw new ArgumentNullException(nameof(oldProvider));
            }

            if (newProvider == null)
            {
                throw new ArgumentNullException(nameof(newProvider));
            }

            // Find existing provider that matches old values (optimistic concurrency check)
            var existingProvider = _serviceProviders.FirstOrDefault(p =>
                p.ProviderID == oldProvider.ProviderID &&
                p.OrganizationName == oldProvider.OrganizationName &&
                p.ContactName == oldProvider.ContactName &&
                p.Email == oldProvider.Email &&
                p.PhoneNumber == oldProvider.PhoneNumber &&
                p.ServiceType == oldProvider.ServiceType);

            if (existingProvider == null)
            {
                // Concurrency conflict - record has been modified
                return 0;
            }

            // Update all fields
            existingProvider.OrganizationName = newProvider.OrganizationName;
            existingProvider.ContactName = newProvider.ContactName;
            existingProvider.Email = newProvider.Email;
            existingProvider.PhoneNumber = newProvider.PhoneNumber;
            existingProvider.Address = newProvider.Address;
            existingProvider.City = newProvider.City;
            existingProvider.State = newProvider.State;
            existingProvider.ZipCode = newProvider.ZipCode;
            existingProvider.ServiceType = newProvider.ServiceType;
            existingProvider.Description = newProvider.Description;
            existingProvider.Website = newProvider.Website;
            existingProvider.OperatingHours = newProvider.OperatingHours;
            existingProvider.ServiceAreas = newProvider.ServiceAreas;
            existingProvider.EligibilityRequirements = newProvider.EligibilityRequirements;
            existingProvider.BeforeInstructions = newProvider.BeforeInstructions;
            existingProvider.DuringInstructions = newProvider.DuringInstructions;
            existingProvider.AfterInstructions = newProvider.AfterInstructions;
            existingProvider.OnlineBooking = newProvider.OnlineBooking;
            existingProvider.PhoneCheckIn = newProvider.PhoneCheckIn;
            existingProvider.OnlineQueueSystem = newProvider.OnlineQueueSystem;
            existingProvider.RecommendedArrivalWindow = newProvider.RecommendedArrivalWindow;
            existingProvider.UpdatedAt = DateTime.Now;

            return 1;
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: 
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int DeactivateServiceProviderByID(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException("Provider ID cannot be null or empty", nameof(providerID));
            }

            var provider = _serviceProviders.FirstOrDefault(p => p.ProviderID == providerID);
            if (provider == null)
            {
                return 0;
            }

            provider.Active = false;
            provider.UpdatedAt = DateTime.Now;
            return 1;
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: 
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int ActivateServiceProviderByID(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException("Provider ID cannot be null or empty", nameof(providerID));
            }

            var provider = _serviceProviders.FirstOrDefault(p => p.ProviderID == providerID);
            if (provider == null)
            {
                return 0;
            }

            provider.Active = true;
            provider.UpdatedAt = DateTime.Now;
            return 1;
        }

        // ==================== SECURE ID GENERATION FOR TESTING ====================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Generates a test ProviderID using secure format
        ///         Format: SP-TEST-{YYYYMMDD}-{4-random}
        ///         Shortened random for test readability but maintains format consistency
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        private string GenerateTestProviderId()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();

            string datePart = DateTime.Now.ToString("yyyyMMdd");
            string randomPart = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return $"SP-TEST-{datePart}-{randomPart}";
        }
    }
}