using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Data access interface for coordinator Group operations
    ///          (CRS-VT-74 Create, CRS-VT-75 Edit, CRS-VT-76 Deactivate).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added DeactivateGroup, ReactivateGroup, and
    ///                   SelectAllGroups for CRS-VT-76 Admin deactivation.
    ///                   Updated SelectGroupsByUser and SelectGroupByID
    ///                   signatures to reflect [IsActive] column now returned.
    /// </summary>
    public interface ICoordinatorGroupAccessor
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Inserts a new coordinator Group and returns the
        ///          auto-generated GroupID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int InsertGroup(string userID, string groupName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Updates the GroupName of an existing Group using optimistic
        ///          concurrency (old + new values). Returns rows affected.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int UpdateGroup(int groupID, string newGroupName, string oldGroupName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Soft-deletes a Group by setting IsActive = 0.
        ///          Returns rows affected (1 = success, 0 = not found).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int DeactivateGroup(int groupID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Reactivates a deactivated Group by setting IsActive = 1.
        ///          Returns rows affected (1 = success, 0 = not found).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int ReactivateGroup(int groupID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Retrieves all ACTIVE Groups belonging to the given userID,
        ///          ordered by creation (GroupID ascending). Used by coordinator
        ///          views — deactivated groups are excluded.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: SP now filters IsActive = 1 and returns IsActive column.
        /// </summary>
        List<CoordinatorGroup> SelectGroupsByUser(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Retrieves a single Group by GroupID regardless of IsActive
        ///          status. Returns null if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: SP now returns IsActive column.
        /// </summary>
        CoordinatorGroup SelectGroupByID(int groupID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Retrieves ALL Groups across all users (active and inactive),
        ///          ordered by IsActive DESC then GroupID ASC. Admin-only view.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<CoordinatorGroup> SelectAllGroups();
    }
}
