using System.Collections.Generic;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Logic layer interface for coordinator Group operations.
    ///          (CRS-VT-74 Create, CRS-VT-75 Edit, CRS-VT-76 Deactivate)
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added DeactivateGroup, ReactivateGroup, GetAllGroups
    ///                   for CRS-VT-76 Admin deactivation support.
    /// </summary>
    public interface ICoordinatorGroupManager
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates inputs and creates a new coordinator Group.
        ///          Returns the auto-generated GroupID on success.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int CreateGroup(string userID, string groupName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates inputs and updates the GroupName of an existing
        ///          Group. Returns true on success, false on concurrency conflict.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool EditGroup(int groupID, string newGroupName, string oldGroupName);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Deactivates a Group by setting IsActive = false.
        ///          Returns true on success, false if the group was not found.
        ///          Admin-only operation.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool DeactivateGroup(int groupID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Reactivates a previously deactivated Group.
        ///          Returns true on success, false if not found.
        ///          Admin-only operation.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool ReactivateGroup(int groupID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Retrieves all ACTIVE Groups belonging to the given userID.
        ///          Used by coordinator-facing views.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<CoordinatorGroup> GetGroupsByUser(string userID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Retrieves a single Group by GroupID regardless of IsActive
        ///          status. Returns null if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        CoordinatorGroup GetGroupByID(int groupID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Retrieves ALL Groups across all users (active and inactive).
        ///          Admin-only view for the deactivation management panel.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<CoordinatorGroup> GetAllGroups();
    }
}
