// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        ADO.NET accessor for the UserSettings table (CRS-SYS-103).
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using DataAccessInterfaces;
using DataDomain;
using System.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: ADO.NET implementation of IUserSettingsAccessor. All database
    ///          calls use stored procedures and the shared DBConnection helper.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserSettingsAccessor : IUserSettingsAccessor
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Calls sp_select_user_settings_by_userID and returns a
        ///          UserSettings object, or null if no row was found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public UserSettings SelectUserSettingsByUserID(string userID)
        {
            UserSettings settings = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_user_settings_by_userID", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    settings = new UserSettings
                    {
                        SettingsID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        MessagesOptIn = reader.GetBoolean(2),
                        Theme = reader.GetString(3),
                        FontSize = reader.GetString(4),
                        LastUpdated = reader.GetDateTime(5)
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

            return settings;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Calls sp_insert_user_settings. Returns rows affected (1 on success).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int InsertUserSettings(UserSettings settings)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_user_settings", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = settings.UserID;
            cmd.Parameters.Add("@MessagesOptIn", SqlDbType.Bit).Value = settings.MessagesOptIn;
            cmd.Parameters.Add("@Theme", SqlDbType.NVarChar, 20).Value = settings.Theme;
            cmd.Parameters.Add("@FontSize", SqlDbType.NVarChar, 20).Value = settings.FontSize;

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
        /// Created: 03/28/2026
        /// Summary: Calls sp_update_user_settings. Returns rows affected (1 on success).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int UpdateUserSettings(UserSettings settings)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_user_settings", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = settings.UserID;
            cmd.Parameters.Add("@MessagesOptIn", SqlDbType.Bit).Value = settings.MessagesOptIn;
            cmd.Parameters.Add("@Theme", SqlDbType.NVarChar, 20).Value = settings.Theme;
            cmd.Parameters.Add("@FontSize", SqlDbType.NVarChar, 20).Value = settings.FontSize;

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