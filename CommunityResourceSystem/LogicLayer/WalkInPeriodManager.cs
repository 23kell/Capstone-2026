using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessInterfaces;
using LogicLayerInterfaces;
using System.ComponentModel.DataAnnotations;
using DataAccessLayer;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/14/2026
    /// Summary: Business logic manager for Walk-in Period operations
    ///         Uses DataAnnotations for validation
    ///         Throws exceptions for error conditions - caller handles presentation
    ///
    ///         User Stories Covered:
    ///         CRS-SP-13: CreateWalkInPeriod
    ///         CRS-SP-14: GetAllWalkInPeriodsByProvider
    ///         CRS-SP-15: GetFilteredWalkInPeriods
    ///         CRS-SP-16: GetWalkInPeriodById
    ///         CRS-SP-17: UpdateWalkInPeriod
    ///         CRS-SP-18: DeactivateWalkInPeriod
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/20/2026
    /// What Was Changed: Added try/catch blocks around data access calls.
    /// </summary>
    public class WalkInPeriodManager : IWalkInPeriodManager
    {
        private readonly IWalkInPeriodAccessor _walkInPeriodAccessor;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Default constructor - creates its own data access layer instance
        ///         Used by Presentation Layer (follows n-tier architecture)
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInPeriodManager()
        {
            _walkInPeriodAccessor = new WalkInPeriodAccessor();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Constructor with dependency injection
        ///         Used for unit testing with fakes/mocks
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="walkInPeriodAccessor">Data access implementation (or fake for testing)</param>
        public WalkInPeriodManager(IWalkInPeriodAccessor walkInPeriodAccessor)
        {
            _walkInPeriodAccessor = walkInPeriodAccessor
                ?? throw new ArgumentNullException(nameof(walkInPeriodAccessor));
        }

        #region CRS-SP-13: Create

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Creates a new walk-in period with validation
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added try/catch blocks around data access calls.
        /// </summary>
        public WalkInPeriod CreateWalkInPeriod(WalkInPeriod walkInPeriod)
        {
            // Validate input
            if (Object.Equals(walkInPeriod, null))
            {
                throw new ArgumentNullException(nameof(walkInPeriod),
                    "Walk-in period object cannot be null");
            }

            // Validate using DataAnnotations
            var validationResults = ValidateWalkInPeriod(walkInPeriod);
            if (validationResults.Any())
            {
                string errors = string.Join("; ", validationResults.Select(v => v.ErrorMessage));
                throw new ValidationException($"Walk-in period validation failed: {errors}");
            }

            // Business rule: EndTime must be after StartTime
            if (walkInPeriod.EndTime <= walkInPeriod.StartTime)
            {
                throw new ValidationException(
                    "End Time must be after Start Time");
            }

            // Business rule: MaxCapacity must be positive
            if (walkInPeriod.MaxCapacity <= 0)
            {
                throw new ValidationException(
                    "Maximum Capacity must be greater than zero");
            }

            // Set audit fields
            walkInPeriod.CreatedAt = DateTime.Now;
            walkInPeriod.UpdatedAt = DateTime.Now;
            walkInPeriod.Active = true;
            walkInPeriod.CurrentClients = 0;

            try
            {
                // Call data access layer
                string newPeriodID = _walkInPeriodAccessor.InsertWalkInPeriod(walkInPeriod);

                if (string.IsNullOrWhiteSpace(newPeriodID))
                {
                    throw new InvalidOperationException(
                        "Failed to create walk-in period. Database insert failed.");
                }

                // Retrieve and return the newly created period
                return _walkInPeriodAccessor.SelectWalkInPeriodById(newPeriodID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not create walk-in period.", ex);
            }
        }

        #endregion

        #region CRS-SP-14: Read All

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves all walk-in periods for a provider
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added try/catch blocks around data access calls.
        /// </summary>
        public List<WalkInPeriod> GetAllWalkInPeriodsByProvider(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException(
                    "Provider ID cannot be null or empty", nameof(providerID));
            }

            try
            {
                return _walkInPeriodAccessor.SelectAllWalkInPeriodsByProvider(providerID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve walk-in periods for provider.", ex);
            }
        }

        #endregion

        #region CRS-SP-15: Read Filtered

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves filtered walk-in periods
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added try/catch blocks around data access calls.
        /// </summary>
        public List<WalkInPeriod> GetFilteredWalkInPeriods(
            string providerID,
            string walkInServiceType = null,
            string urgencyLevel = null,
            DateTime? serviceDate = null,
            bool? active = null)
        {
            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ArgumentException(
                    "Provider ID cannot be null or empty", nameof(providerID));
            }

            try
            {
                return _walkInPeriodAccessor.SelectFilteredWalkInPeriods(
                    providerID, walkInServiceType, urgencyLevel, serviceDate, active);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve filtered walk-in periods.", ex);
            }
        }

        #endregion

        #region CRS-SP-16: Read Detail

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Retrieves a single walk-in period by ID
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added try/catch blocks around data access calls.
        /// </summary>
        public WalkInPeriod GetWalkInPeriodById(string periodID)
        {
            if (string.IsNullOrWhiteSpace(periodID))
            {
                throw new ArgumentException(
                    "Period ID cannot be null or empty", nameof(periodID));
            }

            try
            {
                var period = _walkInPeriodAccessor.SelectWalkInPeriodById(periodID);

                if (Object.Equals(period, null))
                {
                    throw new InvalidOperationException(
                        $"Walk-in period with ID {periodID} not found");
                }

                return period;
            }
            catch (ApplicationException)
            {
                // Re-throw ApplicationExceptions (already wrapped)
                throw;
            }
            catch (InvalidOperationException)
            {
                // Re-throw our own business logic exceptions
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not retrieve walk-in period with ID {periodID}.", ex);
            }
        }

        #endregion

        #region CRS-SP-17: Update

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Updates an existing walk-in period with validation and concurrency control
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added try/catch blocks around data access calls.
        /// </summary>
        public WalkInPeriod UpdateWalkInPeriod(
            WalkInPeriod oldPeriod,
            WalkInPeriod updatedPeriod)
        {
            // Validate inputs
            if (Object.Equals(oldPeriod, null))
            {
                throw new ArgumentNullException(nameof(oldPeriod),
                    "Original period object cannot be null");
            }

            if (Object.Equals(updatedPeriod, null))
            {
                throw new ArgumentNullException(nameof(updatedPeriod),
                    "Updated period object cannot be null");
            }

            if (!oldPeriod.PeriodID.Equals(updatedPeriod.PeriodID))
            {
                throw new ArgumentException(
                    $"Period IDs do not match (Old: {oldPeriod.PeriodID}, New: {updatedPeriod.PeriodID})");
            }

            // Validate updated data using DataAnnotations
            var validationResults = ValidateWalkInPeriod(updatedPeriod);
            if (validationResults.Any())
            {
                string errors = string.Join("; ", validationResults.Select(v => v.ErrorMessage));
                throw new ValidationException($"Walk-in period validation failed: {errors}");
            }

            // Business rule: EndTime must be after StartTime
            if (updatedPeriod.EndTime <= updatedPeriod.StartTime)
            {
                throw new ValidationException(
                    "End Time must be after Start Time");
            }

            // Business rule: Modification reason required
            if (string.IsNullOrWhiteSpace(updatedPeriod.ModificationReason))
            {
                throw new ValidationException(
                    "Reason for modification is required");
            }

            // Update timestamp
            updatedPeriod.UpdatedAt = DateTime.Now;

            try
            {
                // Call data access layer with optimistic concurrency
                int rowsAffected = _walkInPeriodAccessor.UpdateWalkInPeriod(
                    oldPeriod, updatedPeriod);

                if (rowsAffected.Equals(0))
                {
                    throw new InvalidOperationException(
                        "Update failed due to concurrency conflict. The record has been modified by another user. Please reload and try again.");
                }

                // Retrieve and return updated period
                return _walkInPeriodAccessor.SelectWalkInPeriodById(updatedPeriod.PeriodID);
            }
            catch (InvalidOperationException)
            {
                // Re-throw our own business logic exceptions
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update walk-in period.", ex);
            }
        }

        #endregion

        #region CRS-SP-18: Deactivate

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Deactivates a walk-in period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added try/catch blocks around data access calls.
        /// </summary>
        public void DeactivateWalkInPeriod(string periodID, string reason, string notes, string timing)
        {
            if (string.IsNullOrWhiteSpace(periodID))
            {
                throw new ArgumentException(
                    "Period ID cannot be null or empty", nameof(periodID));
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException(
                    "Reason for deactivation is required", nameof(reason));
            }

            // Validate timing value
            var validTimings = new[] { "Immediate", "AfterCurrentPeriod", "EndOfBusinessDay" };
            if (!string.IsNullOrWhiteSpace(timing) &&
                !validTimings.Contains(timing, StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    $"Deactivation timing must be one of: {string.Join(", ", validTimings)}", nameof(timing));
            }

            try
            {
                // Verify period exists
                var period = _walkInPeriodAccessor.SelectWalkInPeriodById(periodID);
                if (Object.Equals(period, null))
                {
                    throw new InvalidOperationException(
                        $"Walk-in period with ID {periodID} not found");
                }

                if (!period.Active)
                {
                    throw new InvalidOperationException(
                        $"Walk-in period '{period.ServiceName}' (ID: {periodID}) is already deactivated");
                }

                // Call data access layer
                int rowsAffected = _walkInPeriodAccessor.DeactivateWalkInPeriod(
                    periodID, reason, notes, timing ?? "Immediate");

                if (rowsAffected.Equals(0))
                {
                    throw new InvalidOperationException(
                        $"Failed to deactivate walk-in period with ID {periodID}");
                }
            }
            catch (InvalidOperationException)
            {
                // Re-throw our own business logic exceptions
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not deactivate walk-in period with ID {periodID}.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Reactivates a walk-in period
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added try/catch blocks around data access calls.
        /// </summary>
        public void ActivateWalkInPeriod(string periodID)
        {
            if (string.IsNullOrWhiteSpace(periodID))
            {
                throw new ArgumentException(
                    "Period ID cannot be null or empty", nameof(periodID));
            }

            try
            {
                // Verify period exists
                var period = _walkInPeriodAccessor.SelectWalkInPeriodById(periodID);
                if (Object.Equals(period, null))
                {
                    throw new InvalidOperationException(
                        $"Walk-in period with ID {periodID} not found");
                }

                if (period.Active)
                {
                    throw new InvalidOperationException(
                        $"Walk-in period '{period.ServiceName}' (ID: {periodID}) is already active");
                }

                // Call data access layer
                int rowsAffected = _walkInPeriodAccessor.ActivateWalkInPeriod(periodID);

                if (rowsAffected.Equals(0))
                {
                    throw new InvalidOperationException(
                        $"Failed to reactivate walk-in period with ID {periodID}");
                }
            }
            catch (InvalidOperationException)
            {
                // Re-throw our own business logic exceptions
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"Could not reactivate walk-in period with ID {periodID}.", ex);
            }
        }

        #endregion

        #region Validation

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/14/2026
        /// Summary: Validates walk-in period using DataAnnotations
        /// Last Updated By: Edward McKeown
        /// Last Updated: 02/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ICollection<ValidationResult> ValidateWalkInPeriod(WalkInPeriod walkInPeriod)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(walkInPeriod);

            Validator.TryValidateObject(
                walkInPeriod,
                validationContext,
                validationResults,
                validateAllProperties: true);

            return validationResults;
        }

        #endregion
    }
}