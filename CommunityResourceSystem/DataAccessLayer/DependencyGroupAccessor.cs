using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    ///<summary>
    /// Creator:            Gabriel Dillon
    /// Created:            03/07/2026
    /// Summary:            The DependencyGroupAccessor
    /// Last updated by:    Gabriel Dillon
    /// Last updated:       03/07/2026
    /// Changes:            Initial Creation.
    /// </summary>
    public class DependencyGroupAccessor : IDependencyGroupAccessor
    {
        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for deactivating a dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int DeactivateDependencyGroup(string dependencyGroupID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_dependency_group";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DependencyGroupID"].Value = dependencyGroupID;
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

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for deleting an existing user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int DeleteUserClaim(string userID, string dependencyGroupID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_userclaim";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters.Add("@DependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DependencyGroupID"].Value = dependencyGroupID;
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

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting details on a specific dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public DependencyGroup GetDependencyGroupDetails(string dependencyGroupID)
        {
            DependencyGroup dependencyGroup = new DependencyGroup();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_dependencygroup_detail";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DependencyGroupID"].Value = dependencyGroupID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    dependencyGroup = new DependencyGroup()
                    {
                        DependencyGroupID = reader.GetString(0),
                        DependencyDescription = reader.GetString(1),
                        Active = reader.GetBoolean(2)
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

            return dependencyGroup;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for inserting a new user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int InsertUserClaim(string userID, string dependencyGroupID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_userclaim";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters.Add("@DependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DependencyGroupID"].Value = dependencyGroupID;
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

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for reactivating a dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int ReactivateDependencyGroup(string dependencyGroupID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_reactivate_dependency_group";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DependencyGroupID"].Value = dependencyGroupID;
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

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting a list of all of the dependency groups in the system
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<DependencyGroup> SelectAllDependencyGroups()
        {
            List<DependencyGroup> users = new List<DependencyGroup>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_dependencygroup_list";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        users.Add(new DependencyGroup()
                        {
                            DependencyGroupID = reader.GetString(0),
                            DependencyDescription = reader.GetString(1),
                            Active = reader.GetBoolean(2)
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

            return users;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting all of the user claims in the system
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> SelectAllUserClaims()
        {
            List<UserClaim> userClaims = new List<UserClaim>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_userclaim_list";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        userClaims.Add(new UserClaim()
                        {
                            UserID = reader.GetString(0),
                            DependencyGroupID = reader.GetString(0)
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

            return userClaims;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting a specific user's claims
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> SelectUserClaims(string userID)
        {
            List<UserClaim> userClaims = new List<UserClaim>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_userclaim_detail";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        userClaims.Add(new UserClaim()
                        {
                            UserID = reader.GetString(0),
                            DependencyGroupID = reader.GetString(1)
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

            return userClaims;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting a list of users associated with a dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<User> SelectUsersByDependencyGroup(string dependencyGroupID)
        {
            List<User> users = new List<User>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_users_by_dependencygroup";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DependencyGroupID"].Value = dependencyGroupID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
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

            return users;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for updating an existing user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int UpdateExistingUserClaim(string userID, string oldDependencyGroupID, string newDependencyGroupID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_userclaim";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters.Add("@OldDependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@OldDependencyGroupID"].Value = oldDependencyGroupID;
            cmd.Parameters.Add("@NewDependencyGroupID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@NewDependencyGroupID"].Value = newDependencyGroupID;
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
    }
}
