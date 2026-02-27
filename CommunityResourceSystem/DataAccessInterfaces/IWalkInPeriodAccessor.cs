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
    /// Created: 02/14/2026
    /// Summary: Interface for Walk-in Period data access operations
    ///         Defines contract for all CRRRUD operations on WalkInPeriod table
    ///         Returns direct types - exceptions propagate to calling layer
    ///
    ///         User Stories Covered:
    ///         CRS-SP-13: InsertWalkInPeriod (Create)
    ///         CRS-SP-14: SelectAllWalkInPeriodsByProvider (Retrieve List)
    ///         CRS-SP-15: SelectFilteredWalkInPeriods (Retrieve Filtered List)
    ///         CRS-SP-16: SelectWalkInPeriodById (Retrieve Detail)
    ///         CRS-SP-17: UpdateWalkInPeriod (Update)
    ///         CRS-SP-18: DeactivateWalkInPeriod (Deactivate)
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IWalkInPeriodAccessor
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Creates a new walk-in period record (CRS-SP-13)
        ///         Calls: sp_insert_walk_in_period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="walkInPeriod">WalkInPeriod object with data to insert</param>
        /// <returns>Newly created PeriodID</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentNullException">walkInPeriod is null</exception>
        string InsertWalkInPeriod(WalkInPeriod walkInPeriod);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves all walk-in periods for a provider (CRS-SP-14)
        ///         Calls: sp_select_walk_in_period_all_by_provider
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="providerID">Provider ID to retrieve periods for</param>
        /// <returns>List of all walk-in periods (empty list if none found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">providerID is invalid</exception>
        List<WalkInPeriod> SelectAllWalkInPeriodsByProvider(string providerID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves walk-in periods matching filter criteria (CRS-SP-15)
        ///         Calls: sp_select_walk_in_period_filtered
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="providerID">Provider ID (required)</param>
        /// <param name="walkInServiceType">Filter by service type (optional)</param>
        /// <param name="urgencyLevel">Filter by urgency level (optional)</param>
        /// <param name="serviceDate">Filter by date (optional)</param>
        /// <param name="active">Filter by active status (optional)</param>
        /// <returns>List of filtered walk-in periods (empty list if none found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        List<WalkInPeriod> SelectFilteredWalkInPeriods(
            string providerID,
            string walkInServiceType = null,
            string urgencyLevel = null,
            DateTime? serviceDate = null,
            bool? active = null);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves a single walk-in period by PeriodID (CRS-SP-16)
        ///         Calls: sp_select_walk_in_period_by_id
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="periodID">Period ID to retrieve</param>
        /// <returns>WalkInPeriod object, or null if not found</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">periodID is invalid</exception>
        WalkInPeriod SelectWalkInPeriodById(string periodID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Updates an existing walk-in period with optimistic concurrency (CRS-SP-17)
        ///         Calls: sp_update_walk_in_period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="oldPeriod">Original period data for concurrency check</param>
        /// <param name="newPeriod">Updated period data</param>
        /// <returns>Number of rows affected (1 if successful, 0 if concurrency conflict)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentNullException">oldPeriod or newPeriod is null</exception>
        int UpdateWalkInPeriod(WalkInPeriod oldPeriod, WalkInPeriod newPeriod);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Deactivates a walk-in period (soft delete) (CRS-SP-18)
        ///         Calls: sp_deactivate_walk_in_period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="periodID">Period ID to deactivate</param>
        /// <param name="reason">Reason for deactivation</param>
        /// <param name="notes">Additional notes</param>
        /// <param name="timing">Deactivation timing (Immediate, AfterCurrentPeriod, EndOfBusinessDay)</param>
        /// <returns>Number of rows affected (1 if successful, 0 if not found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">periodID is invalid</exception>
        int DeactivateWalkInPeriod(string periodID, string reason, string notes, string timing);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Reactivates a previously deactivated walk-in period
        ///         Calls: sp_activate_walk_in_period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="periodID">Period ID to reactivate</param>
        /// <returns>Number of rows affected (1 if successful, 0 if not found)</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        /// <exception cref="System.ArgumentException">periodID is invalid</exception>
        int ActivateWalkInPeriod(string periodID);
    }
}