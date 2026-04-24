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
    /// Created: 03/09/2026
    /// Summary: Data access implementation for volunteer task operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added TaskType (col 12), Difficulty (col 13), and
    ///                   PhysicalRequirements (col 14) mapping to all reader methods.
    ///                   Added SelectUpcomingActiveTasks, SelectTasksByType,
    ///                   SelectTasksByLocation, and SelectAllTaskTypes for
    ///                   CRS-VT-81, CRS-VT-23, and CRS-VT-24.
    ///                   Introduced MapOpportunity() helper to keep all 15-column
    ///                   mappings in one place.
    /// </summary>
    public class TaskAccessor : ITaskAccessor
    {
        // Maps a reader row (15 columns, ordinals 0-14) to a VolunteerOpportunity.
        private static VolunteerOpportunity MapOpportunity(SqlDataReader r) =>
            new VolunteerOpportunity
            {
                TaskID               = r.GetInt32(0),
                GroupID              = r.GetInt32(1),
                TaskDescription      = r.GetString(2),
                Address              = r.GetString(3),
                Phone                = r.IsDBNull(4)  ? "" : r.GetString(4),
                Email                = r.IsDBNull(5)  ? "" : r.GetString(5),
                PostedDate           = r.GetDateTime(6),
                TaskDate             = r.IsDBNull(7)  ? null : r.GetDateTime(7),
                ExpectationBefore    = r.IsDBNull(8)  ? "" : r.GetString(8),
                ExpectationDuring    = r.IsDBNull(9)  ? "" : r.GetString(9),
                ExpectationAfter     = r.IsDBNull(10) ? "" : r.GetString(10),
                TaskStatus           = r.GetString(11),
                TaskType             = r.IsDBNull(12) ? "General"  : r.GetString(12),
                Difficulty           = r.IsDBNull(13) ? "Moderate" : r.GetString(13),
                PhysicalRequirements = r.IsDBNull(14) ? null       : r.GetString(14)
            };

        // Runs a stored procedure with no extra parameters and returns all rows.
        private static List<VolunteerOpportunity> RunListSP(string spName)
        {
            var results = new List<VolunteerOpportunity>();
            var conn    = DBConnection.GetConnection();
            var cmd     = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read()) results.Add(MapOpportunity(reader));
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error in {spName}.", ex);
            }
            finally { conn.Close(); }

            return results;
        }

        // Runs a stored procedure with one parameter and returns all rows.
        private static List<VolunteerOpportunity> RunListSP<T>(string spName, string paramName, T paramValue)
        {
            var results = new List<VolunteerOpportunity>();
            var conn    = DBConnection.GetConnection();
            var cmd     = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue(paramName, paramValue);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read()) results.Add(MapOpportunity(reader));
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error in {spName}.", ex);
            }
            finally { conn.Close(); }

            return results;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks with Active status.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        public List<VolunteerOpportunity> SelectAllActiveTasks()
            => RunListSP("sp_select_all_active_tasks");

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks scheduled on the given date.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByDate(DateTime taskDate)
            => RunListSP("sp_select_tasks_by_date", "@TaskDate", taskDate);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all tasks matching the given status string.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Delegates to shared runner; maps 3 new columns.
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByStatus(string taskStatus)
            => RunListSP("sp_select_task_by_status", "@TaskStatus", taskStatus);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves a single task by its primary key using inline SQL for
        ///          resilience against stored procedure availability during team rebuilds.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Added TaskType, Difficulty, PhysicalRequirements to SELECT.
        /// </summary>
        public VolunteerOpportunity? SelectTaskByID(int taskID)
        {
            VolunteerOpportunity? task = null;

            var conn = DBConnection.GetConnection();
            var cmd  = new SqlCommand(@"
                SELECT
                    [TaskID], [GroupID], [TaskDescription], [Address],
                    [Phone], [Email], [PostedDate], [TaskDate],
                    [ExpectationBefore], [ExpectationDuring], [ExpectationAfter],
                    [TaskStatus], [TaskType], [Difficulty], [PhysicalRequirements]
                FROM dbo.[Task]
                WHERE [TaskID] = @TaskID", conn)
            { CommandType = CommandType.Text };

            cmd.Parameters.AddWithValue("@TaskID", taskID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read()) task = MapOpportunity(reader);
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving the selected task.", ex);
            }
            finally { conn.Close(); }

            return task;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Checks whether the volunteer already has a task scheduled that
        ///          conflicts with the given task's date and time.
        /// </summary>
        public bool CheckVolunteerTaskConflict(int volunteerID, int taskID)
        {
            bool hasConflict = false;

            var conn = DBConnection.GetConnection();
            var cmd  = new SqlCommand("sp_check_volunteer_task_conflict", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@TaskID", taskID);

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    hasConflict = Convert.ToBoolean(result);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem checking the volunteer schedule conflict.", ex);
            }
            finally { conn.Close(); }

            return hasConflict;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose TaskDate is today or in the future,
        ///          ordered by date ascending. Implements CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<VolunteerOpportunity> SelectUpcomingActiveTasks()
            => RunListSP("sp_select_upcoming_active_tasks");

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks matching the specified task type.
        ///          Implements CRS-VT-23 (Filter Tasks By Type).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByType(string taskType)
            => RunListSP("sp_select_tasks_by_type", "@TaskType", taskType);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns all active tasks whose address contains the given search term.
        ///          Implements the location filter of CRS-VT-81 (View Upcoming Tasks).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<VolunteerOpportunity> SelectTasksByLocation(string location)
            => RunListSP("sp_select_tasks_by_location", "@Location", location);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Returns the distinct list of active task types for populating
        ///          filter dropdowns and preference checkboxes.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<string> SelectAllTaskTypes()
        {
            var types = new List<string>();
            var conn  = DBConnection.GetConnection();
            var cmd   = new SqlCommand("sp_select_all_task_types", conn)
            { CommandType = CommandType.StoredProcedure };

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read()) types.Add(reader.GetString(0));
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving task types.", ex);
            }
            finally { conn.Close(); }

            return types;
        }
    }
}
