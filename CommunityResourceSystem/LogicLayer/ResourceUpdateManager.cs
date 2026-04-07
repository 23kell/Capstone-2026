using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Logic layer manager for ResourceUpdate operations.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/21/2026
    /// What Was Changed: Added CreateResourceUpdate, ModifyResourceUpdate,
    ///                   RemoveResourceUpdate for CRS-SP-44/48/49.
    /// </summary>
    public class ResourceUpdateManager : IResourceUpdateManager
    {
        private readonly IResourceUpdateAccessor _accessor;

        public ResourceUpdateManager()
        {
            _accessor = new ResourceUpdateAccessor();
        }

        public ResourceUpdateManager(IResourceUpdateAccessor accessor)
        {
            _accessor = accessor;
        }

        // ── Read methods (CRS-SP-45/46/47) ───────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active resource updates. CRS-SP-45.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<ResourceUpdate> GetAllActiveResourceUpdates()
        {
            try
            {
                return _accessor.SelectAllActiveResourceUpdates()
                         ?? new List<ResourceUpdate>();
            }
            catch (Exception ex)
            { 
                throw new ApplicationException("Failed to retrieve resource updates.", ex); 
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves filtered resource updates. CRS-SP-46.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<ResourceUpdate> GetResourceUpdatesByFilter(
                                    string? updateType, DateTime? dateFrom, DateTime? dateTo,
                                    bool? active = true)
        {
            if (dateFrom.HasValue && dateTo.HasValue && dateFrom > dateTo)
                throw new ArgumentException("Date From cannot be after Date To.");
            if (updateType != null && updateType.Trim().Length > 50)
                throw new ArgumentException("UpdateType cannot exceed 50 characters.");

            try
            {
                return _accessor.SelectResourceUpdatesByFilter(
                    string.IsNullOrWhiteSpace(updateType) ? null : updateType.Trim(),
                    dateFrom, dateTo, active) ?? new List<ResourceUpdate>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                "Failed to retrieve filtered resource updates.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves full detail for a single update. CRS-SP-47.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ResourceUpdate GetResourceUpdateByID(int resourceUpdateID)
        {
            if (resourceUpdateID < 1)
                throw new ArgumentException(
                    "ResourceUpdateID must be a positive integer.",
                    nameof(resourceUpdateID));
            try
            {
                var update = _accessor.SelectResourceUpdateByID(resourceUpdateID);
                if (update == null)
                    throw new ApplicationException(
                        $"Resource update {resourceUpdateID} not found.");
                return update;
            }
            catch (ApplicationException) 
            { 
                throw; 
            }
            catch (Exception ex)
            { 
                throw new ApplicationException("Failed to retrieve resource update detail.", ex); 
            }
        }

        // ── Write methods (CRS-SP-44/48/49) ─────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Creates a new ResourceUpdate. Validates title (max 200),
        ///          body (required), type (max 50), and serviceListID > 0.
        ///          Returns the new ResourceUpdateID. CRS-SP-44.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int CreateResourceUpdate(
            int serviceListID, string updateTitle,
            string updateBody, string updateType)
        {
            if (serviceListID < 1)
                throw new ArgumentException(
                    "ServiceListID must be a positive integer.",
                    nameof(serviceListID));
            if (string.IsNullOrWhiteSpace(updateTitle))
                throw new ArgumentException(
                    "Update title is required.", nameof(updateTitle));
            if (updateTitle.Length > 200)
                throw new ArgumentException(
                    "Update title cannot exceed 200 characters.", nameof(updateTitle));
            if (string.IsNullOrWhiteSpace(updateBody))
                throw new ArgumentException(
                    "Update body is required.", nameof(updateBody));
            if (string.IsNullOrWhiteSpace(updateType))
                throw new ArgumentException(
                    "Update type is required.", nameof(updateType));
            if (updateType.Length > 50)
                throw new ArgumentException(
                    "Update type cannot exceed 50 characters.", nameof(updateType));

            try
            {
                return _accessor.InsertResourceUpdate(
                    serviceListID, updateTitle.Trim(),
                    updateBody.Trim(), updateType.Trim());
            }
            catch (Exception ex)
            { 
                throw new ApplicationException("Failed to create resource update.", ex); 
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Modifies an existing ResourceUpdate's editable fields.
        ///          Applies same validation as create. CRS-SP-48.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool ModifyResourceUpdate(
            int resourceUpdateID, string updateTitle,
            string updateBody, string updateType)
        {
            if (resourceUpdateID < 1)
                throw new ArgumentException(
                    "ResourceUpdateID must be a positive integer.",
                    nameof(resourceUpdateID));
            if (string.IsNullOrWhiteSpace(updateTitle))
                throw new ArgumentException(
                    "Update title is required.", nameof(updateTitle));
            if (updateTitle.Length > 200)
                throw new ArgumentException(
                    "Update title cannot exceed 200 characters.", nameof(updateTitle));
            if (string.IsNullOrWhiteSpace(updateBody))
                throw new ArgumentException(
                    "Update body is required.", nameof(updateBody));
            if (string.IsNullOrWhiteSpace(updateType))
                throw new ArgumentException(
                    "Update type is required.", nameof(updateType));
            if (updateType.Length > 50)
                throw new ArgumentException(
                    "Update type cannot exceed 50 characters.", nameof(updateType));

            try
            {
                return 1 == _accessor.UpdateResourceUpdate(
                    resourceUpdateID, updateTitle.Trim(),
                    updateBody.Trim(), updateType.Trim());
            }
            catch (Exception ex)
            { 
                throw new ApplicationException("Failed to modify resource update.", ex); 
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Soft-deletes a ResourceUpdate (Active = 0).
        ///          CRS-SP-49.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool RemoveResourceUpdate(int resourceUpdateID)
        {
            if (resourceUpdateID < 1)
                throw new ArgumentException(
                    "ResourceUpdateID must be a positive integer.",
                    nameof(resourceUpdateID));

            try 
            { 
                return 1 == _accessor.DeactivateResourceUpdate(resourceUpdateID); 
            }
            catch (Exception ex)
            { 
                throw new ApplicationException("Failed to deactivate resource update.", ex); 
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Reactivates a previously deactivated ResourceUpdate.
        ///          Throws ArgumentException for ID less than 1.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool ReactivateResourceUpdate(int resourceUpdateID)
        {
            if (resourceUpdateID < 1)
                throw new ArgumentException(
                    "ResourceUpdateID must be a positive integer.",
                    nameof(resourceUpdateID));

            try 
            { 
                return 1 == _accessor.ReactivateResourceUpdate(resourceUpdateID); 
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                "Failed to reactivate resource update.", ex);
            }
        }
    }
}