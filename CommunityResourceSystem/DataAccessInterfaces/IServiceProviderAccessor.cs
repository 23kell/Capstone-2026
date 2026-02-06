using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/03/2026
    /// Summary: Interface for Service Provider data access operations
    ///         Defines contract for all CRRRUD operations on ServiceProvider table
    ///         UPDATED FOR MULTI-PROVIDER SUPPORT: Users can have multiple provider accounts
    ///         Returns direct types - exceptions propagate to calling layer
    /// Last updated by: Edward McKeown
    /// Last updated: 02/03/2026
    /// Changes: Initial Creation.
    /// </summary>
    public interface IServiceProviderAccessor
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Creates a new service provider record
        ///         Calls: sp_insert_service_provider
        ///         MULTI-PROVIDER: No longer enforces unique UserID constraint
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="serviceProvider">ServiceProvider object with data to insert</param>
        /// <returns>Newly created ProviderID</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentNullException">serviceProvider is null</exception>
        string InsertServiceProvider(ServiceProvider serviceProvider);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Retrieves all service providers across all users
        ///         Calls: sp_select_service_provider_all
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <returns>List of all service providers (empty list if none found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        List<ServiceProvider> SelectAllServiceProviders();

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Retrieves service providers matching filter criteria
        ///         Calls: sp_select_service_provider_filtered
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="serviceType">Filter by service type (optional)</param>
        /// <param name="city">Filter by city (optional)</param>
        /// <param name="state">Filter by state (optional)</param>
        /// <param name="active">Filter by active status (optional)</param>
        /// <returns>List of filtered service providers (empty list if none found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        List<ServiceProvider> SelectFilteredServiceProviders(
            string serviceType = null,
            string city = null,
            string state = null,
            bool? active = null);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Retrieves a single service provider by ProviderID
        ///         Calls: sp_select_service_provider_by_id
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="providerID">Provider ID to retrieve</param>
        /// <returns>ServiceProvider object, or null if not found</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">providerID is invalid</exception>
        ServiceProvider SelectServiceProviderById(string providerID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Retrieves the FIRST service provider associated with a user account
        ///         Calls: sp_select_service_provider_by_userid (singular - legacy)
        ///         DEPRECATED for multi-provider scenarios - use SelectServiceProvidersByUserId instead
        ///         Kept for backwards compatibility - returns first provider if multiple exist
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="userID">User ID to lookup</param>
        /// <returns>ServiceProvider object, or null if user has no provider accounts</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">userID is invalid</exception>
        [Obsolete("Use SelectServiceProvidersByUserId for multi-provider support")]
        ServiceProvider SelectServiceProviderByUserId(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Retrieves ALL service providers associated with a user account
        ///         Calls: sp_select_service_providers_by_userid (plural - NEW)
        ///         MULTI-PROVIDER: Returns list of all providers managed by this user
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="userID">User ID to lookup</param>
        /// <returns>List of ServiceProvider objects (empty list if user has no provider accounts)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">userID is invalid</exception>
        List<ServiceProvider> SelectServiceProvidersByUserId(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Updates an existing service provider record with optimistic concurrency
        ///         Calls: sp_update_service_provider
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="oldProvider">Original provider data for concurrency check</param>
        /// <param name="newProvider">Updated provider data</param>
        /// <returns>Number of rows affected (1 if successful, 0 if concurrency conflict)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentNullException">oldProvider or newProvider is null</exception>
        int UpdateServiceProvider(ServiceProvider oldProvider, ServiceProvider newProvider);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Deactivates a service provider (soft delete)
        ///         Calls: sp_deactivate_service_provider
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="providerID">Provider ID to deactivate</param>
        /// <returns>Number of rows affected (1 if successful, 0 if not found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">providerID is invalid</exception>
        int DeactivateServiceProviderByID(string providerID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: Reactivates a previously deactivated service provider
        ///         Calls: sp_activate_service_provider
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="providerID">Provider ID to reactivate</param>
        /// <returns>Number of rows affected (1 if successful, 0 if not found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">providerID is invalid</exception>
        int ActivateServiceProviderByID(string providerID);
    }
}