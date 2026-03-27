using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using DataDomain;
using DataAccessInterfaces;
using LogicLayerInterfaces;
using System.ComponentModel.DataAnnotations;
using DataAccessLayer;

namespace LogicLayer
{
    /// <summary>
	/// Creator: Edward McKeown
	/// Created: 02/03/2026
    /// Summary: Business logic manager for Service Provider operations
    /// 		Uses DataAnnotations for validation
    /// 		Throws exceptions for error conditions - caller handles presentation
    /// Last updated by: Edward McKeown
	/// Last updated: 03/27/2026
	/// Changes: Added try/catch blocks around all data access calls.
	/// </summary>
    public class ServiceProviderManager : IServiceProviderManager
    {
        private readonly IServiceProviderAccessor _serviceProviderAccessor;

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Default constructor - creates its own data access layer instance
        /// 		Used by Presentation Layer (follows n-tier architecture)
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        public ServiceProviderManager()
        {
            _serviceProviderAccessor = new ServiceProviderAccessor();
        }

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Constructor with dependency injection
        /// 		Used for unit testing with fakes/mocks
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="serviceProviderAccessor">Data access implementation (or fake for testing)</param>
        public ServiceProviderManager(IServiceProviderAccessor serviceProviderAccessor)
        {
            _serviceProviderAccessor = serviceProviderAccessor
                ?? throw new ArgumentNullException(nameof(serviceProviderAccessor));
        }


        #region Create

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Creates a new service provider with validation
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access calls.
		/// </summary>
        public ServiceProvider CreateServiceProvider(ServiceProvider serviceProvider)
        {
            // Validate input
            if (serviceProvider == null)
            {
                throw new ArgumentNullException(nameof(serviceProvider),
                    "Service provider object cannot be null");
            }

            // Validate using DataAnnotations
            var validationResults = ValidateServiceProvider(serviceProvider);
            if (validationResults.Any())
            {
                string errors = string.Join("; ", validationResults.Select(v => v.ErrorMessage));
                throw new ValidationException($"Service provider validation failed: {errors}");
            }

            // MULTI-PROVIDER: Users can have multiple provider accounts
            // No validation needed to prevent duplicate providers per user
            // Below code remained in case business rules change in future

            // Check if user already has a provider account
            //var existingProvider = _serviceProviderAccessor.SelectServiceProviderByUserId(
            //    serviceProvider.UserID);
            //if (existingProvider != null)
            //{
            //    throw new InvalidOperationException(
            //        $"User with ID {serviceProvider.UserID} already has a service provider account (ProviderID: {existingProvider.ProviderID})");
            //}

            // Set audit fields
            serviceProvider.CreatedAt = DateTime.Now;
            serviceProvider.UpdatedAt = DateTime.Now;
            serviceProvider.Active = true;

            try
            {
                // Call data access layer
                string newProviderID = _serviceProviderAccessor.InsertServiceProvider(serviceProvider);

                if (string.IsNullOrWhiteSpace(newProviderID))
                {
                    throw new InvalidOperationException(
                        "Failed to create service provider. Database insert failed.");
                }

                // Retrieve and return the newly created provider
                return _serviceProviderAccessor.SelectServiceProviderById(newProviderID);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create service provider.", ex);
            }
        }

        #endregion

        #region Read/Retrieve

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves all service providers
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access call.
		/// </summary>
        public List<ServiceProvider> GetAllServiceProviders()
        {
            try
            {
                return _serviceProviderAccessor.SelectAllServiceProviders()
                       ?? new List<ServiceProvider>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve service providers.", ex);
            }
        }

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves filtered service providers
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access call.
		/// </summary>
        public List<ServiceProvider> GetFilteredServiceProviders(
            string serviceType = null,
            string city = null,
            string state = null,
            bool? active = null)
        {
            try
            {
                return _serviceProviderAccessor.SelectFilteredServiceProviders(
                    serviceType, city, state, active)
                       ?? new List<ServiceProvider>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve filtered service providers.", ex);
            }
        }

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves a single service provider by ID
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access call.
		/// </summary>
        public ServiceProvider GetServiceProviderById(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException(
                    "Provider ID cannot be null or empty", nameof(providerID));
            }

            try
            {
                var provider = _serviceProviderAccessor.SelectServiceProviderById(providerID);

                if (provider == null)
                {
                    throw new InvalidOperationException(
                        $"Service provider with ID {providerID} not found");
                }

                return provider;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not retrieve service provider with ID {providerID}.", ex);
            }
        }

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves FIRST service provider for a specific user
        /// 		DEPRECATED: Use GetServiceProvidersByUserId for multi-provider scenarios
        /// 		Returns null if user has no provider account (valid scenario)
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access call.
		/// </summary>
        [Obsolete("Use GetServiceProvidersByUserId for multi-provider support")]
        public ServiceProvider GetServiceProviderByUserId(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentException(
                    "User ID cannot be null or empty", nameof(userID));
            }

            try
            {
                // Note: Returning null is valid - not all users have provider accounts
                // This method is deprecated - returns only first provider if multiple exist
                return _serviceProviderAccessor.SelectServiceProviderByUserId(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not retrieve service provider for user ID {userID}.", ex);
            }
        }

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves ALL service providers for a specific user
        /// 		MULTI-PROVIDER: Returns list of all providers managed by this user
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access call.
		/// </summary>
        public List<ServiceProvider> GetServiceProvidersByUserId(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentException(
                    "User ID cannot be null or empty", nameof(userID));
            }

            try
            {
                // NEW: Returns list of all providers for this user
                return _serviceProviderAccessor.SelectServiceProvidersByUserId(userID)
                       ?? new List<ServiceProvider>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not retrieve service providers for user ID {userID}.", ex);
            }
        }

        #endregion



        #region Update

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Updates an existing service provider with validation and concurrency control
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access calls.
		/// </summary>
        public ServiceProvider UpdateServiceProvider(
            ServiceProvider oldProvider,
            ServiceProvider updatedProvider)
        {
            // Validate inputs
            if (oldProvider == null)
            {
                throw new ArgumentNullException(nameof(oldProvider),
                    "Original provider object cannot be null");
            }

            if (updatedProvider == null)
            {
                throw new ArgumentNullException(nameof(updatedProvider),
                    "Updated provider object cannot be null");
            }

            if (oldProvider.ProviderID != updatedProvider.ProviderID)
            {
                throw new ArgumentException(
                    $"Provider IDs do not match (Old: {oldProvider.ProviderID}, New: {updatedProvider.ProviderID})");
            }

            // Validate updated data using DataAnnotations
            var validationResults = ValidateServiceProvider(updatedProvider);
            if (validationResults.Any())
            {
                string errors = string.Join("; ", validationResults.Select(v => v.ErrorMessage));
                throw new ValidationException($"Service provider validation failed: {errors}");
            }

            // Update timestamp
            updatedProvider.UpdatedAt = DateTime.Now;

            try
            {
                // Call data access layer with optimistic concurrency
                int rowsAffected = _serviceProviderAccessor.UpdateServiceProvider(
                    oldProvider, updatedProvider);

                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException(
                        "Update failed due to concurrency conflict. The record has been modified by another user. Please reload and try again.");
                }

                // Retrieve and return updated provider
                return _serviceProviderAccessor.SelectServiceProviderById(updatedProvider.ProviderID);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update service provider.", ex);
            }
        }

        #endregion

        #region Deactivate/Activate

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Deactivates a service provider
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access calls.
		/// </summary>
        public void DeactivateServiceProvider(string providerID, string reason, string notes)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException(
                    "Provider ID cannot be null or empty", nameof(providerID));
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException(
                    "Reason for deactivation is required", nameof(reason));
            }

            try
            {
                // Verify provider exists
                var provider = _serviceProviderAccessor.SelectServiceProviderById(providerID);
                if (provider == null)
                {
                    throw new InvalidOperationException(
                        $"Service provider with ID {providerID} not found");
                }

                if (!provider.Active)
                {
                    throw new InvalidOperationException(
                        $"Service provider '{provider.OrganizationName}' (ID: {providerID}) is already deactivated");
                }

                // TODO: Future enhancement - Check for active appointments
                // if (HasActiveAppointments(providerID))
                // {
                //     throw new InvalidOperationException(
                //         "Cannot deactivate provider with active appointments");
                // }

                // TODO: Future enhancement - Log deactivation to audit table
                // LogDeactivation(providerID, reason, notes);

                // Call data access layer
                int rowsAffected = _serviceProviderAccessor.DeactivateServiceProviderByID(providerID);

                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException(
                        $"Failed to deactivate service provider with ID {providerID}");
                }

                // TODO: Future enhancement - Send notification to provider
                // SendDeactivationNotification(provider, reason);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not deactivate service provider with ID {providerID}.", ex);
            }
        }

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Reactivates a service provider
        /// Last updated by: Edward McKeown
		/// Last updated: 03/27/2026
		/// Changes: Added try/catch block around data access calls.
		/// </summary>
        public void ActivateServiceProvider(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException(
                    "Provider ID cannot be null or empty", nameof(providerID));
            }

            try
            {
                // Verify provider exists
                var provider = _serviceProviderAccessor.SelectServiceProviderById(providerID);
                if (provider == null)
                {
                    throw new InvalidOperationException(
                        $"Service provider with ID {providerID} not found");
                }

                if (provider.Active)
                {
                    throw new InvalidOperationException(
                        $"Service provider '{provider.OrganizationName}' (ID: {providerID}) is already active");
                }

                // Call data access layer
                int rowsAffected = _serviceProviderAccessor.ActivateServiceProviderByID(providerID);

                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException(
                        $"Failed to reactivate service provider with ID {providerID}");
                }

                // TODO: Future enhancement - Send notification to provider
                // SendReactivationNotification(provider);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not reactivate service provider with ID {providerID}.", ex);
            }
        }

        #endregion

        #region Validation

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Validates service provider using DataAnnotations
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        public ICollection<ValidationResult> ValidateServiceProvider(ServiceProvider serviceProvider)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(serviceProvider);

            Validator.TryValidateObject(
                serviceProvider,
                validationContext,
                validationResults,
                validateAllProperties: true);

            return validationResults;
        }

        #endregion
    }
}