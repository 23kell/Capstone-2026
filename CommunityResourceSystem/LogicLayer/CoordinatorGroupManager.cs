using System;
using System.Collections.Generic;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Logic layer manager for coordinator Group operations.
    ///          Validates business rules and delegates to ICoordinatorGroupAccessor.
    ///          (CRS-VT-74 Create, CRS-VT-75 Edit, CRS-VT-76 Deactivate)
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added DeactivateGroup, ReactivateGroup, GetAllGroups
    ///                   for CRS-VT-76 Admin deactivation support.
    /// </summary>
    public class CoordinatorGroupManager : ICoordinatorGroupManager
    {
        private readonly ICoordinatorGroupAccessor _accessor;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Default constructor — wires up the real DAL accessor.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public CoordinatorGroupManager()
        {
            _accessor = new CoordinatorGroupAccessor();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Dependency-injection constructor for testing with fakes.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public CoordinatorGroupManager(ICoordinatorGroupAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates that userID and groupName are non-empty and that
        ///          groupName does not exceed 50 characters, then inserts the
        ///          record. Returns the auto-generated GroupID on success.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int CreateGroup(string userID, string groupName)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ApplicationException("UserID is required to create a group.");
            if (string.IsNullOrWhiteSpace(groupName))
                throw new ApplicationException("Group name is required.");
            if (groupName.Trim().Length > 50)
                throw new ApplicationException("Group name cannot exceed 50 characters.");

            try
            {
                return _accessor.InsertGroup(userID, groupName.Trim());
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to create group.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Validates the new group name then updates the record.
        ///          Returns true on success, false on concurrency conflict.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditGroup(int groupID, string newGroupName, string oldGroupName)
        {
            if (string.IsNullOrWhiteSpace(newGroupName))
                throw new ApplicationException("New group name is required.");
            if (newGroupName.Trim().Length > 50)
                throw new ApplicationException("Group name cannot exceed 50 characters.");

            try
            {
                return _accessor.UpdateGroup(groupID, newGroupName.Trim(), oldGroupName) == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to update group.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Soft-deletes a coordinator Group. Returns true when exactly
        ///          one row was affected, false if the group was not found.
        ///          Admin-only operation — no business rule prevents deactivation
        ///          of a group that has volunteers assigned; the coordinator should
        ///          reassign volunteers separately.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateGroup(int groupID)
        {
            try
            {
                return _accessor.DeactivateGroup(groupID) == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate group.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Reactivates a previously deactivated coordinator Group.
        ///          Returns true when exactly one row was affected.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateGroup(int groupID)
        {
            try
            {
                return _accessor.ReactivateGroup(groupID) == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to reactivate group.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Returns all ACTIVE Groups for the given userID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CoordinatorGroup> GetGroupsByUser(string userID)
        {
            try
            {
                return _accessor.SelectGroupsByUser(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve groups.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Returns a single Group by GroupID, or null if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public CoordinatorGroup GetGroupByID(int groupID)
        {
            try
            {
                return _accessor.SelectGroupByID(groupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve group.", ex);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Returns ALL Groups across all users (active and inactive)
        ///          for the Admin deactivation panel.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CoordinatorGroup> GetAllGroups()
        {
            try
            {
                return _accessor.SelectAllGroups();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve all groups.", ex);
            }
        }
    }
}
