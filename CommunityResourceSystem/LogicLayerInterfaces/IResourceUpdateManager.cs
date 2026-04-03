using DataDomain;
using System;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Logic layer interface for ResourceUpdate operations.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/21/2026
    /// What Was Changed: Added CreateResourceUpdate, ModifyResourceUpdate,
    ///                   RemoveResourceUpdate for CRS-SP-44/48/49.
    /// </summary>
    public interface IResourceUpdateManager
    {
        // ── Read (CRS-SP-45/46/47) ────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active resource updates ordered newest first.
        ///          CRS-SP-45.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<ResourceUpdate> GetAllActiveResourceUpdates();

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves active resource updates filtered by type and/or date.
        ///          CRS-SP-46.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<ResourceUpdate> GetResourceUpdatesByFilter(
            string? updateType,
            DateTime? dateFrom,
            DateTime? dateTo,
            bool? active = true);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves full detail for a single resource update.
        ///          CRS-SP-47.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        ResourceUpdate GetResourceUpdateByID(int resourceUpdateID);

        // ── Write (CRS-SP-44/48/49) ───────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Creates a new ResourceUpdate linked to a ServiceList.
        ///          Validates all required fields. Returns new ResourceUpdateID.
        ///          CRS-SP-44 (Create Resource Updates).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int CreateResourceUpdate(
            int serviceListID,
            string updateTitle,
            string updateBody,
            string updateType);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Modifies an existing ResourceUpdate's editable fields.
        ///          Validates all required fields before saving.
        ///          CRS-SP-48 (Modify Resource Updates).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool ModifyResourceUpdate(
            int resourceUpdateID,
            string updateTitle,
            string updateBody,
            string updateType);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Soft-deletes a ResourceUpdate (Active = 0).
        ///          CRS-SP-49 (Remove Resource Updates).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool RemoveResourceUpdate(int resourceUpdateID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Reactivates a previously deactivated ResourceUpdate.
        ///          Mirrors RemoveResourceUpdate. CRS-SP-49 extension.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool ReactivateResourceUpdate(int resourceUpdateID);
    }
}