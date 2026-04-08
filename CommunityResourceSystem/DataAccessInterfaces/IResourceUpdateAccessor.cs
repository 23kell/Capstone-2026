using DataDomain;
using System;
using System.Collections.Generic;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Data access interface for ResourceUpdate operations.
    ///          Read methods: CRS-SP-45, CRS-SP-46, CRS-SP-47.
    ///          Write methods: CRS-SP-44, CRS-SP-48, CRS-SP-49.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/21/2026
    /// What Was Changed: Added InsertResourceUpdate, UpdateResourceUpdate,
    ///                   DeactivateResourceUpdate for CRS-SP-44/48/49.
    /// </summary>
    public interface IResourceUpdateAccessor
    {
        // ── Read (CRS-SP-45/46/47) ────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active resource updates ordered newest first.
        ///          Calls sp_select_resource_updates_active. CRS-SP-45.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<ResourceUpdate> SelectAllActiveResourceUpdates();

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves active resource updates filtered by type and/or date.
        ///          Calls sp_select_resource_updates_filtered. CRS-SP-46.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<ResourceUpdate> SelectResourceUpdatesByFilter(
            string? updateType,
            DateTime? dateFrom,
            DateTime? dateTo,
            bool? active = true);   // null = all, true = active only, false = inactive only

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves full detail for a single resource update.
        ///          Calls sp_select_resource_update_by_id. CRS-SP-47.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        ResourceUpdate SelectResourceUpdateByID(int resourceUpdateID);

        // ── Write (CRS-SP-44/48/49) ───────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Inserts a new ResourceUpdate linked to a ServiceList.
        ///          Calls sp_insert_resource_update.
        ///          Returns the new ResourceUpdateID. CRS-SP-44.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int InsertResourceUpdate(
            int serviceListID,
            string updateTitle,
            string updateBody,
            string updateType);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Updates the editable fields of an existing ResourceUpdate.
        ///          Calls sp_update_resource_update. CRS-SP-48.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int UpdateResourceUpdate(
            int resourceUpdateID,
            string updateTitle,
            string updateBody,
            string updateType);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Soft-deletes a ResourceUpdate by setting Active = 0.
        ///          Calls sp_deactivate_resource_update. CRS-SP-49.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int DeactivateResourceUpdate(int resourceUpdateID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Reactivates a deactivated ResourceUpdate (Active = 1).
        ///          Calls sp_reactivate_resource_update.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int ReactivateResourceUpdate(int resourceUpdateID);
    }
}