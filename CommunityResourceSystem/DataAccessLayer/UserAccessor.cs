using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/28/2026
    /// Summary: This class provides database access functionality for user authentication,
    ///          user retrieval, and role lookup using SQL stored procedures.
    /// Last updated by: Celeste Brammer
    /// Last updated: 02/06/2026
    /// Changes: Added account creation and email retrieval functionality
    /// Last updated by: Cameron Bredberg
    /// Last updated: 04/11/2026
    /// Changes: Changed email nvarchar to 255 to match sql script
    /// </summary>
    public class UserAccessor : IUserAccessor
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method validates a user's login credentials by executing the
        ///          sp_validate_user_login stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: AuthenticateUserEmailPasswordHash Initial Creation.
        /// </summary>
        public int AuthenticateUserEmailPasswordHash(string email, string passwordHash)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_validate_user_login";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 255);
            cmd.Parameters.
                Add("@PasswordHash", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters["@Email"].Value = email;
            cmd.Parameters["@PasswordHash"].Value = passwordHash;

            try
            {
                conn.Open();
                count = Convert.ToInt32(cmd.ExecuteScalar());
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
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method retrieves a user's detailed information from the database
        ///          using the sp_select_user_by_email stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectUserbyEmail Initial Creation.
        /// </summary>
        public User SelectUserbyEmail(string email)
        {
            User user = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_user_by_email";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 255);
            cmd.Parameters["@Email"].Value = email;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    user = new User()
                    {
                        //[UserID],[Email],[GivenName],[FamilyName],[PhoneNumber],[ZipCode],
                        //[StreetAddress],[IsActive],[DateTimeout],[CreatedAt],[MessagesStatus]

                        UserID = reader.GetString(0),
                        Email = reader.GetString(1),
                        GivenName = reader.GetString(2),
                        FamilyName = reader.GetString(3),
                        PhoneNumber = reader.IsDBNull(4) ? null : reader.GetString(4),
                        ZipCode = reader.GetString(5),
                        StreetAddress = reader.IsDBNull(6) ? null : reader.GetString(6),
                        IsActive = reader.GetBoolean(7),
                        DateTimeout = reader.GetDateTime(8),
                        CreatedAt = reader.GetDateTime(9),
                        MessagesStatus = reader.GetBoolean(10),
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
            return user;
        }


        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method retrieves all roles associated with a user by executing
        ///          the sp_select_roles_by_email stored procedure.
        /// Last updated by: Cameron Bredberg
        /// Last updated: 04/11/2026
        /// Changes: Changed email to 255 nvarchar to match sql script
        /// </summary>
        public List<string> SelectRolesByEmail(string email)
        {
            List<string> roles = new List<string>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_roles_by_email";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 255);
            cmd.Parameters["@Email"].Value = email;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        roles.Add(reader.GetString(0));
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
            return roles;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/26/2026
        /// Summary: Calls the stored procedure to insert an account and returns the new account's GUID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/26/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public string InsertUserAccount(User userAccount, string passwordHash)
        {
            string id = "";
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_useraccount";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Email", userAccount.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            cmd.Parameters.AddWithValue("@GivenName", userAccount.GivenName);
            cmd.Parameters.AddWithValue("@FamilyName", userAccount.FamilyName);
            if (userAccount.PhoneNumber == null)
            {
                cmd.Parameters.AddWithValue("@PhoneNumber", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PhoneNumber", userAccount.PhoneNumber);
            }
            if (userAccount.StreetAddress == null)
            {
                cmd.Parameters.AddWithValue("@StreetAddress", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@StreetAddress", userAccount.StreetAddress);
            }
            cmd.Parameters.AddWithValue("@ZipCode", userAccount.ZipCode);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        id = reader.GetString(0);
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
            return id;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Returns a list of emails already in use from the database
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<string> SelectUserAccountEmails()
        {
            List<string> emails = new List<string>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_useraccount_emails";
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
                        emails.Add(reader.GetString(0));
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
            return emails;
		}

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/23/2026
        /// Summary:			Gets all of the users stored in the database
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		1/23/2026	
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public List<User> SelectUsers()
        {
            List<User> _users = new List<User>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_users";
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
                        _users.Add(new User()
                        {
                            UserID = reader.GetString(0),
                            Email = reader.GetString(1),
                            GivenName = reader.GetString(2),
                            FamilyName = reader.GetString(3),
                            PhoneNumber = reader.IsDBNull(4) ? null : reader.GetString(4),
                            ZipCode = reader.GetString(5),
                            IsActive = reader.GetBoolean(6),
                            DateTimeout = reader.GetDateTime(7),
                            CreatedAt = reader.GetDateTime(8),
                            MessagesStatus = reader.GetBoolean(9)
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
            return _users;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/26/2026
        /// Summary: Updates the user account with the information the newUser parameter is supplied
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/26/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="newUser">The information the account will be updated to</param>
        /// <param name="id">The id of the user to change</param>
        /// <returns>The number of rows affected</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public int UpdateUserAccount(User newUser, string id)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_update_useraccount";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserAccountId", id);
            cmd.Parameters.AddWithValue("@NewEmail", newUser.Email);
            cmd.Parameters.AddWithValue("@NewGivenName", newUser.GivenName);
            cmd.Parameters.AddWithValue("@NewFamilyName", newUser.FamilyName);
            if (newUser.PhoneNumber == null)
            {
                cmd.Parameters.AddWithValue("@NewPhoneNumber", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NewPhoneNumber", newUser.PhoneNumber);
            }
            if (newUser.StreetAddress == null)
            {
                cmd.Parameters.AddWithValue("@NewStreetAddress", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@NewStreetAddress", newUser.StreetAddress);
            }
            cmd.Parameters.AddWithValue("@NewZipCode", newUser.ZipCode);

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


        ///<Summary>
        ///Creator:			Gabriel Dillon
        ///Created:			01/28/2026
        ///Summary:			Get's a single user based on the userID
        ///Last Updated By:	Gabriel Dillon
        ///Last Updated:		1/28/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        public User GetUser(string userID)
        {
            User _user = new User();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    _user = new User()
                    {
                        UserID = reader.GetString(0),
                        Email = reader.GetString(1),
                        GivenName = reader.GetString(2),
                        FamilyName = reader.GetString(3),
                        PhoneNumber = reader.IsDBNull(4) ? null : reader.GetString(4),
                        ZipCode = reader.GetString(5),
                        IsActive = reader.GetBoolean(6),
                        DateTimeout = reader.GetDateTime(7),
                        CreatedAt = reader.GetDateTime(8),
                        MessagesStatus = reader.GetBoolean(9)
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
            return _user;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/03/2026
        /// Summary: Calls the sp to update a user's password
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdatePasswordHash(string userId, string oldPasswordHash, string newPasswordHash)
        {
            int rows = 0;

            // ADO.NET needs a connection
            var conn = DBConnection.GetConnection();

            // Next, we need command
            var cmdText = "sp_update_user_password";

            // Create a comman object from the connection and command text
            var cmd = new SqlCommand(cmdText, conn);

            // Set the command type
            cmd.CommandType = CommandType.StoredProcedure;

            // Add the parameters
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@OldPasswordHash", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@NewPasswordHash", SqlDbType.NVarChar, 100);

            // Parameter values
            cmd.Parameters["@UserID"].Value = userId;
            cmd.Parameters["@OldPasswordHash"].Value = oldPasswordHash;
            cmd.Parameters["@NewPasswordHash"].Value = newPasswordHash;


            // We need to open a connection, execute a command
            // and capture the results in a try block
            try
            {
                // Open a connection
                conn.Open();

                // Execute the command and capture the results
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


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/28/2026
        /// Summary:			Gets a list of the current systems roles
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		1/28/2026	
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public List<string>? SelectRoles()
        {
            List<string> _roles = new List<string>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_roles";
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
                        _roles.Add(reader.GetString(0));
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

            return _roles;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for deactivating a user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateUserByEmail(string userEmail)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_deactivate_user_by_email";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", userEmail);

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
    }
}
