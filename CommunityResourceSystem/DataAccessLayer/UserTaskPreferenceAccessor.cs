using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Data access implementation for user task preference operations.
    ///          Supports the Set Preferred Types of Tasks feature (CRS-VT-86).
    ///          Uses a replace strategy: the manager calls DeleteAll then InsertPreference
    ///          per selected type so this class only needs single-row operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserTaskPreferenceAccessor : IUserTaskPreferenceAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Inserts a single user-task-type preference row.
        ///          Returns true when exactly one row was inserted.
        /// </summary>
        public bool InsertUserTaskPreference(string userID, string taskType)
        {
            bool inserted = false;
            var conn = DBConnection.GetConnection();
            var cmd  = new SqlCommand("sp_insert_user_task_preference", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@UserID",   userID);
            cmd.Parameters.AddWithValue("@TaskType", taskType);

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();
                inserted = result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem inserting the task preference.", ex);
            }
            finally { conn.Close(); }

            return inserted;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Deletes a single user-task-type preference row.
        ///          Returns true when exactly one row was removed.
        /// </summary>
        public bool DeleteUserTaskPreference(string userID, string taskType)
        {
            bool deleted = false;
            var conn = DBConnection.GetConnection();
            var cmd  = new SqlCommand("sp_delete_user_task_preference", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@UserID",   userID);
            cmd.Parameters.AddWithValue("@TaskType", taskType);

            try
            {
                conn.Open();
                deleted = cmd.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem deleting the task preference.", ex);
            }
            finally { conn.Close(); }

            return deleted;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Deletes every preference row belonging to the given user.
        ///          Returns the number of rows removed (0 is valid when no prefs existed).
        /// </summary>
        public int DeleteAllUserTaskPreferences(string userID)
        {
            int rowsAffected = 0;
            var conn = DBConnection.GetConnection();
            var cmd  = new SqlCommand("sp_delete_all_user_task_preferences", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();
                rowsAffected = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem clearing task preferences.", ex);
            }
            finally { conn.Close(); }

            return rowsAffected;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all preference rows for the given user, ordered by TaskType.
        ///          Columns: 0=UserID (string), 1=TaskType (string), 2=CreatedAt (datetime).
        /// </summary>
        public List<UserTaskPreference> SelectUserTaskPreferences(string userID)
        {
            var prefs = new List<UserTaskPreference>();
            var conn  = DBConnection.GetConnection();
            var cmd   = new SqlCommand("sp_select_user_task_preferences", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    prefs.Add(new UserTaskPreference
                    {
                        UserID    = reader.GetString(0),
                        TaskType  = reader.GetString(1),
                        CreatedAt = reader.GetDateTime(2)
                    });
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving task preferences.", ex);
            }
            finally { conn.Close(); }

            return prefs;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns active tasks whose TaskType matches one of the user's preferences.
        ///          Uses the same 15-column contract as all other task queries (ordinals 0-14).
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByUserPreferences(string userID)
        {
            var results = new List<VolunteerOpportunity>();
            var conn    = DBConnection.GetConnection();
            var cmd     = new SqlCommand("sp_select_tasks_by_user_preferences", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    results.Add(new VolunteerOpportunity
                    {
                        TaskID               = reader.GetInt32(0),
                        GroupID              = reader.GetInt32(1),
                        TaskDescription      = reader.GetString(2),
                        Address              = reader.GetString(3),
                        Phone                = reader.IsDBNull(4)  ? "" : reader.GetString(4),
                        Email                = reader.IsDBNull(5)  ? "" : reader.GetString(5),
                        PostedDate           = reader.GetDateTime(6),
                        TaskDate             = reader.IsDBNull(7)  ? null : reader.GetDateTime(7),
                        ExpectationBefore    = reader.IsDBNull(8)  ? "" : reader.GetString(8),
                        ExpectationDuring    = reader.IsDBNull(9)  ? "" : reader.GetString(9),
                        ExpectationAfter     = reader.IsDBNull(10) ? "" : reader.GetString(10),
                        TaskStatus           = reader.GetString(11),
                        TaskType             = reader.IsDBNull(12) ? "General"  : reader.GetString(12),
                        Difficulty           = reader.IsDBNull(13) ? "Moderate" : reader.GetString(13),
                        PhysicalRequirements = reader.IsDBNull(14) ? null       : reader.GetString(14)
                    });
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving tasks by user preferences.", ex);
            }
            finally { conn.Close(); }

            return results;
        }
    }
}
