using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
	/// Creator: Edward McKeown
	/// Created: 02/03/2026
    /// Summary: Interface for Service Provider business logic operations
    /// 		Provides business rule validation and coordination for provider management
    /// 		UPDATED FOR MULTI-PROVIDER SUPPORT: Added GetServiceProvidersByUserId
    /// 		Returns direct types - exceptions propagate to calling layer
    /// Last updated by: Edward McKeown
	/// Last updated: 02/03/2026
	/// Changes: Initial Creation.
	/// </summary>
    public interface IServiceProviderManager
    {
        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Creates a new service provider with validation
        /// 		Business Rules:
        /// 		- Validates all DataAnnotations on ServiceProvider object
        /// 		- MULTI-PROVIDER: No longer checks for existing provider (allows multiple per user)
        /// 		- Sets audit timestamps
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="serviceProvider">ServiceProvider object to create</param>
        /// <returns>Newly created ServiceProvider with ProviderID populated</returns>
        /// <exception cref="System.ComponentModel.DataAnnotations.ValidationException">Validation failed</exception>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        ServiceProvider CreateServiceProvider(ServiceProvider serviceProvider);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves all service providers across all users
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <returns>List of all service providers (empty list if none found)</returns>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        List<ServiceProvider> GetAllServiceProviders();

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves filtered service providers based on criteria
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="serviceType">Filter by service type (optional)</param>
        /// <param name="city">Filter by city (optional)</param>
        /// <param name="state">Filter by state (optional)</param>
        /// <param name="active">Filter by active status (optional)</param>
        /// <returns>List of filtered service providers (empty list if none found)</returns>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        List<ServiceProvider> GetFilteredServiceProviders(
            string serviceType = null,
            string city = null,
            string state = null,
            bool? active = null);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves a single service provider by ProviderID
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="providerID">Provider ID to retrieve</param>
        /// <returns>ServiceProvider object</returns>
        /// <exception cref="System.ArgumentException">Invalid providerID</exception>
        /// <exception cref="System.InvalidOperationException">Provider not found</exception>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        ServiceProvider GetServiceProviderById(string providerID);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves FIRST service provider for a specific user
        /// 		DEPRECATED for multi-provider scenarios - use GetServiceProvidersByUserId instead
        /// 		Kept for backwards compatibility
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="userID">User ID to lookup</param>
        /// <returns>ServiceProvider object, or null if user has no provider account</returns>
        /// <exception cref="System.ArgumentException">Invalid userID</exception>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        [Obsolete("Use GetServiceProvidersByUserId for multi-provider support")]
        ServiceProvider GetServiceProviderByUserId(string userID);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Retrieves ALL service providers for a specific user
        /// 		MULTI-PROVIDER: Returns list of all providers managed by this user
        /// 		Use this method for multi-provider scenarios
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="userID">User ID to lookup</param>
        /// <returns>List of ServiceProvider objects (empty list if user has no provider accounts)</returns>
        /// <exception cref="System.ArgumentException">Invalid userID</exception>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        List<ServiceProvider> GetServiceProvidersByUserId(string userID);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Updates an existing service provider with validation and concurrency control
        /// 		Business Rules:
        /// 		- Validates all DataAnnotations on updated provider
        /// 		- Checks for concurrency conflicts
        /// 		- Updates timestamp
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="oldProvider">Original provider data for concurrency check</param>
        /// <param name="updatedProvider">Updated provider data</param>
        /// <returns>Updated ServiceProvider object</returns>
        /// <exception cref="System.ComponentModel.DataAnnotations.ValidationException">Validation failed</exception>
        /// <exception cref="System.InvalidOperationException">Concurrency conflict or provider not found</exception>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        ServiceProvider UpdateServiceProvider(ServiceProvider oldProvider, ServiceProvider updatedProvider);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Deactivates a service provider
        /// 		Business Rules:
        /// 		- Verifies provider exists and is currently active
        /// 		- Logs deactivation reason (future enhancement)
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="providerID">Provider ID to deactivate</param>
        /// <param name="reason">Reason for deactivation</param>
        /// <param name="notes">Additional notes</param>
        /// <exception cref="System.ArgumentException">Invalid providerID or missing reason</exception>
        /// <exception cref="System.InvalidOperationException">Provider not found or already inactive</exception>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        void DeactivateServiceProvider(string providerID, string reason, string notes);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Reactivates a service provider
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="providerID">Provider ID to reactivate</param>
        /// <exception cref="System.ArgumentException">Invalid providerID</exception>
        /// <exception cref="System.InvalidOperationException">Provider not found or already active</exception>
        /// <exception cref="System.Data.SqlClient.SqlException">Database error</exception>
        void ActivateServiceProvider(string providerID);

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Validates service provider using DataAnnotations
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        /// <param name="serviceProvider">ServiceProvider to validate</param>
        /// <returns>List of validation results (empty if valid)</returns>
        ICollection<ValidationResult> ValidateServiceProvider(ServiceProvider serviceProvider);
    }
}