using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/14/2026
    /// Summary: Interface for Walk-in Period business logic operations
    ///         Provides business rule validation and coordination for walk-in period management
    ///         Returns direct types - exceptions propagate to calling layer
    ///
    ///         User Stories Covered:
    ///         CRS-SP-13: CreateWalkInPeriod
    ///         CRS-SP-14: GetAllWalkInPeriodsByProvider
    ///         CRS-SP-15: GetFilteredWalkInPeriods
    ///         CRS-SP-16: GetWalkInPeriodById
    ///         CRS-SP-17: UpdateWalkInPeriod
    ///         CRS-SP-18: DeactivateWalkInPeriod
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public interface IWalkInPeriodManager
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Creates a new walk-in period with validation (CRS-SP-13)
        ///         Business Rules:
        ///         - Validates all DataAnnotations on WalkInPeriod object
        ///         - EndTime must be after StartTime
        ///         - ServiceDate must not be in the past
        ///         - Sets audit timestamps
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="walkInPeriod">WalkInPeriod object to create</param>
        /// <returns>Newly created WalkInPeriod with PeriodID populated</returns>
        /// <exception cref="ValidationException">Validation failed</exception>
        /// <exception cref="ArgumentNullException">walkInPeriod is null</exception>
        /// <exception cref="InvalidOperationException">Database insert failed</exception>
        WalkInPeriod CreateWalkInPeriod(WalkInPeriod walkInPeriod);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves all walk-in periods for a provider (CRS-SP-14)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="providerID">Provider ID to retrieve periods for</param>
        /// <returns>List of all walk-in periods (empty list if none found)</returns>
        /// <exception cref="ArgumentException">Invalid providerID</exception>
        List<WalkInPeriod> GetAllWalkInPeriodsByProvider(string providerID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves filtered walk-in periods (CRS-SP-15)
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
        /// <exception cref="ArgumentException">Invalid providerID</exception>
        List<WalkInPeriod> GetFilteredWalkInPeriods(
            string providerID,
            string walkInServiceType = null,
            string urgencyLevel = null,
            DateTime? serviceDate = null,
            bool? active = null);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves a single walk-in period by PeriodID (CRS-SP-16)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="periodID">Period ID to retrieve</param>
        /// <returns>WalkInPeriod object</returns>
        /// <exception cref="ArgumentException">Invalid periodID</exception>
        /// <exception cref="InvalidOperationException">Period not found</exception>
        WalkInPeriod GetWalkInPeriodById(string periodID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Updates an existing walk-in period with validation and concurrency (CRS-SP-17)
        ///         Business Rules:
        ///         - Validates all DataAnnotations on updated period
        ///         - Checks for concurrency conflicts
        ///         - Requires ModificationReason
        ///         - Updates timestamp
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="oldPeriod">Original period data for concurrency check</param>
        /// <param name="updatedPeriod">Updated period data</param>
        /// <returns>Updated WalkInPeriod object</returns>
        /// <exception cref="ValidationException">Validation failed</exception>
        /// <exception cref="InvalidOperationException">Concurrency conflict or period not found</exception>
        WalkInPeriod UpdateWalkInPeriod(WalkInPeriod oldPeriod, WalkInPeriod updatedPeriod);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Deactivates a walk-in period (CRS-SP-18)
        ///         Business Rules:
        ///         - Verifies period exists and is currently active
        ///         - Requires deactivation reason
        ///         - Records deactivation timing preference
        ///         - Preserves historical data
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="periodID">Period ID to deactivate</param>
        /// <param name="reason">Reason for deactivation</param>
        /// <param name="notes">Additional notes</param>
        /// <param name="timing">Deactivation timing (Immediate, AfterCurrentPeriod, EndOfBusinessDay)</param>
        /// <exception cref="ArgumentException">Invalid periodID or missing reason</exception>
        /// <exception cref="InvalidOperationException">Period not found or already inactive</exception>
        void DeactivateWalkInPeriod(string periodID, string reason, string notes, string timing);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Reactivates a previously deactivated walk-in period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="periodID">Period ID to reactivate</param>
        /// <exception cref="ArgumentException">Invalid periodID</exception>
        /// <exception cref="InvalidOperationException">Period not found or already active</exception>
        void ActivateWalkInPeriod(string periodID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Validates walk-in period using DataAnnotations
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="walkInPeriod">WalkInPeriod to validate</param>
        /// <returns>List of validation results (empty if valid)</returns>
        ICollection<ValidationResult> ValidateWalkInPeriod(WalkInPeriod walkInPeriod);
    }
}