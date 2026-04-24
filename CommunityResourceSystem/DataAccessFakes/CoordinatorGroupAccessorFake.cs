using System;
using System.Collections.Generic;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: In-memory fake for ICoordinatorGroupAccessor used by
    ///          LogicLayerTests. Seeds three sample groups in the constructor.
    ///          (CRS-VT-74 Create, CRS-VT-75 Edit, CRS-VT-76 Deactivate)
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added DeactivateGroup, ReactivateGroup, SelectAllGroups.
    ///                   Added IsActive to all seeded groups (default true).
    ///                   SelectGroupsByUser now filters to IsActive = true.
    /// </summary>
    public class CoordinatorGroupAccessorFake : ICoordinatorGroupAccessor
    {
        private List<CoordinatorGroup> _groups;
        private int _nextGroupID = 100006;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Initialises the fake with three seeded coordinator groups,
        ///          all active by default.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Added IsActive = true to all seeded records.
        /// </summary>
        public CoordinatorGroupAccessorFake()
        {
            _groups = new List<CoordinatorGroup>
            {
                new CoordinatorGroup
                {
                    GroupID   = 100000,
                    UserID    = "11111111-1111-1111-1111-111111111111",
                    GroupName = "Downtown Volunteers",
                    IsActive  = true
                },
                new CoordinatorGroup
                {
                    GroupID   = 100001,
                    UserID    = "22222222-2222-2222-2222-222222222222",
                    GroupName = "Riverside Cleanup Crew",
                    IsActive  = true
                },
                new CoordinatorGroup
                {
                    GroupID   = 100002,
                    UserID    = "11111111-1111-1111-1111-111111111111",
                    GroupName = "School Supply Helpers",
                    IsActive  = true
                }
            };
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Fakes inserting a new group. Returns the next available fake GroupID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertGroup(string userID, string groupName)
        {
            if (string.IsNullOrWhiteSpace(userID))
                throw new ApplicationException("UserID cannot be empty.");
            if (string.IsNullOrWhiteSpace(groupName))
                throw new ApplicationException("Group name cannot be empty.");

            int newID = _nextGroupID++;

            _groups.Add(new CoordinatorGroup
            {
                GroupID = newID,
                UserID = userID,
                GroupName = groupName,
                IsActive = true
            });

            return newID;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Fakes updating a group name using optimistic concurrency.
        ///          Returns 1 on success, 0 if not found or old name mismatch.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateGroup(int groupID, string newGroupName, string oldGroupName)
        {
            if (string.IsNullOrWhiteSpace(newGroupName))
                throw new ApplicationException("New group name cannot be empty.");

            int rows = 0;

            for (int i = 0; i < _groups.Count; i++)
            {
                if (_groups[i].GroupID == groupID &&
                    _groups[i].GroupName == oldGroupName)
                {
                    _groups[i].GroupName = newGroupName;
                    rows++;
                    break;
                }
            }

            return rows;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Fakes deactivating a group by setting IsActive = false.
        ///          Returns 1 on success, 0 if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateGroup(int groupID)
        {
            int rows = 0;

            for (int i = 0; i < _groups.Count; i++)
            {
                if (_groups[i].GroupID == groupID)
                {
                    _groups[i].IsActive = false;
                    rows++;
                    break;
                }
            }

            return rows;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Fakes reactivating a group by setting IsActive = true.
        ///          Returns 1 on success, 0 if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateGroup(int groupID)
        {
            int rows = 0;

            for (int i = 0; i < _groups.Count; i++)
            {
                if (_groups[i].GroupID == groupID)
                {
                    _groups[i].IsActive = true;
                    rows++;
                    break;
                }
            }

            return rows;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Fakes selecting all ACTIVE groups for the given userID.
        ///          Deactivated groups are excluded, matching the real SP behaviour.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Added IsActive = true filter.
        /// </summary>
        public List<CoordinatorGroup> SelectGroupsByUser(string userID)
        {
            var result = new List<CoordinatorGroup>();

            foreach (var g in _groups)
            {
                if (g.UserID == userID && g.IsActive)
                {
                    result.Add(g);
                }
            }

            return result;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Fakes selecting a single group by GroupID regardless of
        ///          IsActive status. Returns null if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: No filter change — admin needs deactivated groups too.
        /// </summary>
        public CoordinatorGroup SelectGroupByID(int groupID)
        {
            foreach (var g in _groups)
            {
                if (g.GroupID == groupID)
                    return g;
            }

            return null;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Fakes selecting all groups across all users (active and
        ///          inactive), ordered by IsActive DESC then GroupID ASC.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CoordinatorGroup> SelectAllGroups()
        {
            var result = new List<CoordinatorGroup>(_groups);
            result.Sort((a, b) =>
            {
                int activeCompare = b.IsActive.CompareTo(a.IsActive); // DESC
                return activeCompare != 0 ? activeCompare : a.GroupID.CompareTo(b.GroupID);
            });
            return result;
        }
    }
}
