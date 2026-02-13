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
    /// Last updated by: Gabriel Dillon
    /// Last updated: 02/06/2026
    /// Changes: Added Get User and Get Users functions.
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
                        PhoneNumber = reader.GetString(4),
                        ZipCode = reader.GetString(5),
                        StreetAddress = reader.GetString(6),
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
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectRolesByEmail Initial Creation.
        /// </summary>
        public List<string> SelectRolesByEmail(string email)
        {
            List<string> roles = new List<string>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_roles_by_email";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 250);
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

        /*
        <Summary>
        Creator:			Gabriel Dillon
        Created:			01/23/2026
        Summary:			Get's all of the users stored in the database
        Last Updated By:	Gabriel Dillon
        Last Updated:		1/23/2026	
        What Was Changed:	Initial Creation
        <Summary>
        */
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
                            PhoneNumber = reader.GetString(4),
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


        /*
        <Summary>
        Creator:			Gabriel Dillon
        Created:			01/28/2026
        Summary:			Get's a single user based on the userID
        Last Updated By:	Gabriel Dillon
        Last Updated:		1/28/2026	
        What Was Changed:	Initial Creation
        <Summary>
        */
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
                        PhoneNumber = reader.GetString(4),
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
        
    }
}
