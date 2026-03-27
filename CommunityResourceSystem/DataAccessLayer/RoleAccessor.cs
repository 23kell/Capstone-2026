using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator:            Gabriel Dillon
    /// Created:            02/14/2026
    /// Summary:            Data access class for Role operations.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/20/2026
    /// What Was Changed:   Added SelectAllSystemRoles to support
    ///                     CRS-SYS-64, CRS-SYS-80, and CRS-SYS-81.
    /// </summary>
    public class RoleAccessor : IRoleAccessor
    {
        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int AddUserRoleAssignment(string userID, string roleID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_add_userRole_assignment";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@RoleID"].Value = roleID;
            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return count;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for updating a user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int EditUserRole(string userID, string oldRoleID, string newRoleID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_role_of_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Old_RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@New_RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@Old_RoleID"].Value = oldRoleID;
            cmd.Parameters["@New_RoleID"].Value = newRoleID;
            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return count;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for removing a user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int DeleteUserRoleAssignment(string userID, string roleID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_userRole_assignment";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@RoleID"].Value = roleID;
            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return count;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new role to the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int AddNewSystemRole(string roleID, string roleDescription, bool isAdmin)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_add_new_system_role";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@RoleDescription", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters.Add("@IsAdmin", System.Data.SqlDbType.Bit);
            cmd.Parameters["@RoleID"].Value = roleID;
            cmd.Parameters["@RoleDescription"].Value = roleDescription;
            cmd.Parameters["@IsAdmin"].Value = isAdmin;
            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return count;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for deactivating an existing role in the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int DeactivateSystemRole(string roleID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_system_role";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@RoleID"].Value = roleID;
            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return count;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for reactivating an existing role in the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int ReactivateSystemRole(string roleID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_reactivate_system_role";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@RoleID"].Value = roleID;
            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return count;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/21/2026
        /// Summary:            Method for getting a specific role record by roleID
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/21/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public Role GetRoleDetails(string roleID)
        {
            Role role = new Role();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_role_details";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@RoleID"].Value = roleID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    role = new Role()
                    {
                        RoleID = reader.GetString(0),
                        RoleDescription = reader.GetString(1),
                        IsAdmin = reader.GetBoolean(2),
                        Active = reader.GetBoolean(3)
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
            return role;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/21/2026
        /// Summary:            Method for getting a list of Users with a specified roleID
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/21/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public List<User>? GetUsersWithRole(string roleID)
        {
            var users = new List<User>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_users_by_role";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@RoleID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@RoleID"].Value = roleID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        users.Add(new User()
                        {
                            UserID = reader.GetString(0),
                            Email = reader.GetString(1),
                            GivenName = reader.GetString(2),
                            FamilyName = reader.GetString(3),
                            PhoneNumber = reader.GetString(4),
                            ZipCode = reader.GetString(5),
                            StreetAddress = reader.GetString(6),
                            IsActive = reader.GetBoolean(7),
                            DateTimeout = reader.GetDateTime(8),
                            CreatedAt = reader.GetDateTime(9),
                            MessagesStatus = reader.GetBoolean(10)
                        });
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return users;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/20/2026
        /// Summary:            Retrieves all system roles with full details ordered
        ///                     alphabetically. Calls sp_select_all_system_roles.
        ///                     Used by CRS-SYS-64, CRS-SYS-80, CRS-SYS-81.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/20/2026
        /// What Was Changed:   Initial Creation
        /// </summary>
        public List<SystemRole> SelectAllSystemRoles()
        {
            var roles = new List<SystemRole>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_system_roles";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        roles.Add(new SystemRole()
                        {
                            RoleID = reader.GetString(reader.GetOrdinal("RoleID")),
                            RoleDescription = reader.GetString(reader.GetOrdinal("RoleDescription")),
                            IsAdmin = reader.GetBoolean(reader.GetOrdinal("IsAdmin")),
                            RoleActive = reader.GetBoolean(reader.GetOrdinal("Active"))
                        });
            }
            catch (Exception ex) 
            { 
                throw ex; 
            }
            finally 
            { 
                conn.Close(); 
            }
            return roles;
        }
    }
}