
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Data access implementation for Restricted User operations.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class RestrictedUserAccessor : IRestrictedUserAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a new restricted user record into the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int InsertRestrictedUser(RestrictedUser restrictedUser)
        {
            int restrictedUserID = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_restricteduser";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", restrictedUser.UserID);
            cmd.Parameters.AddWithValue("@RestrictedByUserID", restrictedUser.RestrictedByUserID);
            cmd.Parameters.AddWithValue("@RestrictionType", restrictedUser.RestrictionType);
            cmd.Parameters.AddWithValue("@RestrictionReason", (object)restrictedUser.RestrictionReason ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ExpirationDate", (object)restrictedUser.ExpirationDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@RestrictionScope", (object)restrictedUser.RestrictionScope ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", (object)restrictedUser.Notes ?? DBNull.Value);

            try
            {
                conn.Open();
                // ExecuteScalar returns the SCOPE_IDENTITY() from the stored procedure
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    restrictedUserID = Convert.ToInt32(result);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return restrictedUserID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Selects a restricted user record by its ID from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public RestrictedUser? SelectRestrictedUserByID(int restrictedUserID)
        {
            RestrictedUser? restrictedUser = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_restricteduser_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RestrictedUserID", restrictedUserID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                {
                    restrictedUser = MapReaderToRestrictedUser(reader);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return restrictedUser;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Selects all restricted user records for a specific user from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<RestrictedUser> SelectRestrictedUsersByUserID(string userID)
        {
            List<RestrictedUser> restrictedUsers = new List<RestrictedUser>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_restricteduser_by_userid";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        restrictedUsers.Add(MapReaderToRestrictedUser(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return restrictedUsers;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Updates an existing restricted user record in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int UpdateRestrictedUser(RestrictedUser oldRestrictedUser, RestrictedUser newRestrictedUser)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_restricteduser";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestrictedUserID", oldRestrictedUser.RestrictedUserID);
            cmd.Parameters.AddWithValue("@RestrictionType", newRestrictedUser.RestrictionType);
            cmd.Parameters.AddWithValue("@RestrictionReason", (object)newRestrictedUser.RestrictionReason ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ExpirationDate", (object)newRestrictedUser.ExpirationDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@RestrictionScope", (object)newRestrictedUser.RestrictionScope ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", (object)newRestrictedUser.Notes ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@OldRestrictionType", oldRestrictedUser.RestrictionType);
            cmd.Parameters.AddWithValue("@OldRestrictionReason", (object)oldRestrictedUser.RestrictionReason ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldExpirationDate", (object)oldRestrictedUser.ExpirationDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldRestrictionScope", (object)oldRestrictedUser.RestrictionScope ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldNotes", (object)oldRestrictedUser.Notes ?? DBNull.Value);

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Soft deletes a restricted user record in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int DeleteRestrictedUser(int restrictedUserID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_soft_delete_restricteduser";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RestrictedUserID", restrictedUserID);

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Selects active restrictions for a specific user from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<RestrictedUser> SelectActiveRestrictions(string userID)
        {
            List<RestrictedUser> restrictedUsers = new List<RestrictedUser>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_active_restrictions";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        restrictedUsers.Add(MapReaderToRestrictedUser(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return restrictedUsers;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Checks if a user has any active restrictions in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int CheckUserRestricted(string userID)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_check_user_restricted";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                count = (int)cmd.ExecuteScalar();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return count;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Selects all restriction records from the database across all users.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<RestrictedUser> SelectAllRestrictions()
        {
            List<RestrictedUser> restrictedUsers = new List<RestrictedUser>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_restrictions";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        restrictedUsers.Add(MapReaderToRestrictedUser(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return restrictedUsers;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Selects all active restriction records from the database across all users.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<RestrictedUser> SelectActiveRestrictions()
        {
            List<RestrictedUser> restrictedUsers = new List<RestrictedUser>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_active_restrictions";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", DBNull.Value); // Pass NULL to get all users

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        restrictedUsers.Add(MapReaderToRestrictedUser(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return restrictedUsers;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Maps a SqlDataReader to a RestrictedUser object.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private RestrictedUser MapReaderToRestrictedUser(SqlDataReader reader)
        {
            return new RestrictedUser
            {
                RestrictedUserID = reader.GetInt32(reader.GetOrdinal("RestrictedUserID")),
                UserID = reader.GetString(reader.GetOrdinal("UserID")),
                RestrictedByUserID = reader.GetString(reader.GetOrdinal("RestrictedByUserID")),
                RestrictionType = reader.GetString(reader.GetOrdinal("RestrictionType")),
                RestrictionReason = reader.IsDBNull(reader.GetOrdinal("RestrictionReason")) ? null : reader.GetString(reader.GetOrdinal("RestrictionReason")),
                RestrictedAt = reader.GetDateTime(reader.GetOrdinal("RestrictedAt")),
                ExpirationDate = reader.IsDBNull(reader.GetOrdinal("ExpirationDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("ExpirationDate")),
                RestrictionScope = reader.IsDBNull(reader.GetOrdinal("RestrictionScope")) ? null : reader.GetString(reader.GetOrdinal("RestrictionScope")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                GivenName = reader.IsDBNull(reader.GetOrdinal("GivenName")) ? null : reader.GetString(reader.GetOrdinal("GivenName")),
                FamilyName = reader.IsDBNull(reader.GetOrdinal("FamilyName")) ? null : reader.GetString(reader.GetOrdinal("FamilyName")),
                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                Active = reader.IsDBNull(reader.GetOrdinal("Active")) ? true : reader.GetBoolean(reader.GetOrdinal("Active")),
                Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes"))
            };
        }
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Selects all active users for ban management dropdown.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<User> SelectUsersForBan()
        {
            List<User> users = new List<User>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_users_for_ban";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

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
                            UserID = reader.GetString(reader.GetOrdinal("UserID")),
                            Email = reader.GetString(reader.GetOrdinal("Email")),
                            GivenName = reader.GetString(reader.GetOrdinal("GivenName")),
                            FamilyName = reader.GetString(reader.GetOrdinal("FamilyName")),
                            PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                            ZipCode = reader.GetString(reader.GetOrdinal("ZipCode")),
                            StreetAddress = reader.IsDBNull(reader.GetOrdinal("StreetAddress")) ? null : reader.GetString(reader.GetOrdinal("StreetAddress")),
                            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            DateTimeout = reader.GetDateTime(reader.GetOrdinal("DateTimeout")),
                            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                            MessagesStatus = reader.GetBoolean(reader.GetOrdinal("MessagesStatus")),
                            // These fields would need to be added to your User class if you want them
                            // IsBanned = reader.GetBoolean(reader.GetOrdinal("IsBanned")),
                            // BanReason = reader.IsDBNull(reader.GetOrdinal("BanReason")) ? null : reader.GetString(reader.GetOrdinal("BanReason"))
                        });
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return users;
        }
    }
}