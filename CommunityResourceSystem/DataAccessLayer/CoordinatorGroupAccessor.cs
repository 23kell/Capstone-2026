using System;
using System.Collections.Generic;
using System.Data;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/05/2026
    /// Summary: Data access class for coordinator Group operations.
    ///          Implements ICoordinatorGroupAccessor using ADO.NET stored
    ///          procedures against the [Group] table.
    ///          (CRS-VT-74 Create, CRS-VT-75 Edit, CRS-VT-76 Deactivate)
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added DeactivateGroup, ReactivateGroup, SelectAllGroups.
    ///                   Updated SelectGroupsByUser and SelectGroupByID to map
    ///                   the new [IsActive] column (index 3) from the revised SPs.
    /// </summary>
    public class CoordinatorGroupAccessor : ICoordinatorGroupAccessor
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Calls sp_insert_group to insert a new coordinator Group
        ///          record and returns the auto-generated GroupID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertGroup(string userID, string groupName)
        {
            int newGroupID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_group", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@GroupName", SqlDbType.NVarChar, 50);

            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@GroupName"].Value = groupName;

            try
            {
                conn.Open();
                newGroupID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return newGroupID;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Calls sp_update_group to update the GroupName of an existing
        ///          Group. Returns rows affected (1 = success, 0 = conflict).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateGroup(int groupID, string newGroupName, string oldGroupName)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_group", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@GroupID", SqlDbType.Int);
            cmd.Parameters.Add("@NewGroupName", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@OldGroupName", SqlDbType.NVarChar, 50);

            cmd.Parameters["@GroupID"].Value = groupID;
            cmd.Parameters["@NewGroupName"].Value = newGroupName;
            cmd.Parameters["@OldGroupName"].Value = oldGroupName;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Calls sp_deactivate_group to soft-delete a Group by setting
        ///          IsActive = 0. Returns rows affected (1 = success).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateGroup(int groupID)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_deactivate_group", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@GroupID", SqlDbType.Int);
            cmd.Parameters["@GroupID"].Value = groupID;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Calls sp_reactivate_group to restore a deactivated Group.
        ///          Returns rows affected (1 = success).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateGroup(int groupID)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_reactivate_group", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@GroupID", SqlDbType.Int);
            cmd.Parameters["@GroupID"].Value = groupID;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Calls sp_select_groups_by_user to retrieve all ACTIVE Groups
        ///          belonging to the given userID. Deactivated groups are excluded
        ///          (filtered by the SP). Maps the [IsActive] column at index 3.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Added IsActive mapping (index 3) now that the SP
        ///                   returns the column after group_deactivate_patch.sql.
        /// </summary>
        public List<CoordinatorGroup> SelectGroupsByUser(string userID)
        {
            var groups = new List<CoordinatorGroup>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_groups_by_user", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        groups.Add(new CoordinatorGroup
                        {
                            GroupID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            GroupName = reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return groups;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Calls sp_select_group_by_id to retrieve a single Group by
        ///          its GroupID regardless of IsActive status. Returns null if
        ///          not found. Maps the [IsActive] column at index 3.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Added IsActive mapping (index 3).
        /// </summary>
        public CoordinatorGroup SelectGroupByID(int groupID)
        {
            CoordinatorGroup group = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_group_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@GroupID", SqlDbType.Int);
            cmd.Parameters["@GroupID"].Value = groupID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows && reader.Read())
                {
                    group = new CoordinatorGroup
                    {
                        GroupID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        GroupName = reader.GetString(2),
                        IsActive = reader.GetBoolean(3)
                    };
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return group;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Calls sp_select_all_groups to retrieve all Groups across
        ///          all users (active and inactive) for the Admin view.
        ///          Active groups are listed first (IsActive DESC, GroupID ASC).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CoordinatorGroup> SelectAllGroups()
        {
            var groups = new List<CoordinatorGroup>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_groups", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        groups.Add(new CoordinatorGroup
                        {
                            GroupID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            GroupName = reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return groups;
        }
    }
}
