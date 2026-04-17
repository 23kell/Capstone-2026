using DataDomain;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccessInterfaces;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 02/01/2026
    /// Summary: Handles database operations for Section including insert, update, and retrieval using stored procedures.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/25/2026
    /// What Was Changed: Added try-catch blocks and improved error handling.
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added SelectSectionByID and DeactivateSectionByID
    /// </summary>
    public class SectionAccessor : ISectionAccessor
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/01/2026
        /// Summary: Inserts a new section record into the database using the sp_insert_section stored procedure.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added try-catch for error handling and improved parameter safety.
        /// </Summary>
        /// </summary>
        public int InsertSection(SectionRequest request)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand("sp_insert_section", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@SectionID", SqlDbType.NVarChar, 50).Value = request.SectionId;
                    command.Parameters.Add("@CourseID", SqlDbType.Int).Value = request.CourseId;
                    command.Parameters.Add("@InstructorID", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                    command.Parameters.Add("@LocationID", SqlDbType.NVarChar, 50).Value = DBNull.Value;

                    command.Parameters.Add("@UserCapacity", SqlDbType.Int).Value = request.UserCapacity;
                    command.Parameters.Add("@IsOnlineOnly", SqlDbType.Bit).Value = request.IsOnlineOnly;

                    command.Parameters.Add("@SectionStartDate", SqlDbType.Date).Value = request.SectionStartDate.Date;
                    command.Parameters.Add("@SectionEndDate", SqlDbType.Date).Value = request.SectionEndDate.Date;

                    command.Parameters.Add("@Monday", SqlDbType.Bit).Value = request.Monday;
                    command.Parameters.Add("@Tuesday", SqlDbType.Bit).Value = request.Tuesday;
                    command.Parameters.Add("@Wednesday", SqlDbType.Bit).Value = request.Wednesday;
                    command.Parameters.Add("@Thursday", SqlDbType.Bit).Value = request.Thursday;
                    command.Parameters.Add("@Friday", SqlDbType.Bit).Value = request.Friday;

                    command.Parameters.Add("@LastDayToDrop", SqlDbType.Date).Value =
                        request.LastDayToDrop.HasValue ? request.LastDayToDrop.Value.Date : (object)DBNull.Value;

                    command.Parameters.Add("@SectionSummary", SqlDbType.NVarChar, 200).Value =
                        (object?)request.SectionSummary ?? DBNull.Value;

                    command.Parameters.Add("@SectionDetails", SqlDbType.NVarChar).Value =
                        (object?)request.SectionDetails ?? DBNull.Value;

                    command.Parameters.Add("@Active", SqlDbType.Bit).Value = request.Active;

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error inserting section.", ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/01/2026
        /// Summary: Retrieves the first valid CourseID from the Course table to ensure foreign key integrity.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added try-catch and validation for missing CourseID.
        /// </Summary>
        /// </summary>
        public int SelectFirstValidCourseId()
        {
            int courseId = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    @"SELECT TOP 1 [CourseID]
                      FROM [dbo].[Course]
                      ORDER BY [CourseID];", connection))
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        courseId = Convert.ToInt32(result);
                    }
                }

                if (courseId <= 0)
                {
                    throw new ApplicationException("No valid CourseID was found in dbo.Course.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving CourseID.", ex);
            }

            return courseId;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/01/2026
        /// Summary: Retrieves all section records from the database using the sp_select_sections stored procedure and maps them to SectionRequest objects.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added try-catch and improved null handling for database fields.
        /// </Summary>
        /// </summary>
        public List<SectionRequest> SelectSections()
        {
            List<SectionRequest> sections = new List<SectionRequest>();

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand("sp_select_sections", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SectionRequest section = new SectionRequest();

                            section.SectionId = reader.GetString(0);
                            section.CourseId = reader.GetInt32(1);

                            if (!reader.IsDBNull(2))
                                section.SectionSummary = reader.GetString(2);

                            if (!reader.IsDBNull(3))
                                section.SectionDetails = reader.GetString(3);

                            if (!reader.IsDBNull(4))
                            {
                                //int.TryParse(reader.GetValue(4).ToString(), out int cap);
                                section.UserCapacity = reader.GetInt32(4);
                            }

                            if (!reader.IsDBNull(5))
                                section.IsOnlineOnly = reader.GetBoolean(5);

                            section.SectionStartDate = reader.GetDateTime(6);
                            section.SectionEndDate = reader.GetDateTime(7);

                            section.Monday = reader.GetBoolean(8);
                            section.Tuesday = reader.GetBoolean(9);
                            section.Wednesday = reader.GetBoolean(10);
                            section.Thursday = reader.GetBoolean(11);
                            section.Friday = reader.GetBoolean(12);

                            section.LastDayToDrop = reader.IsDBNull(13) ? null : reader.GetDateTime(13);
                            section.Active = reader.GetBoolean(14);

                            sections.Add(section);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving sections.", ex);
            }

            return sections;
        }
        public List<SectionRequest> GetSectionsForCourseID(int courseId)
        {
            List<SectionRequest> sections = new List<SectionRequest>();

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand("sp_select_sections", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SectionRequest section = new SectionRequest();

                            section.SectionId = reader.GetString(0);
                            section.CourseId = reader.GetInt32(1);

                            if (section.CourseId != courseId)
                            {
                                continue;
                            }

                            if (!reader.IsDBNull(2))
                                section.SectionSummary = reader.GetString(2);

                            if (!reader.IsDBNull(3))
                                section.SectionDetails = reader.GetString(3);

                            if (!reader.IsDBNull(4))
                            {
                                //reader.GetValue(4), out int cap);
                                section.UserCapacity = reader.GetInt32(4);
                            }

                            if (!reader.IsDBNull(5))
                                section.IsOnlineOnly = reader.GetBoolean(5);

                            section.SectionStartDate = reader.GetDateTime(6);
                            section.SectionEndDate = reader.GetDateTime(7);

                            section.Monday = reader.GetBoolean(8);
                            section.Tuesday = reader.GetBoolean(9);
                            section.Wednesday = reader.GetBoolean(10);
                            section.Thursday = reader.GetBoolean(11);
                            section.Friday = reader.GetBoolean(12);

                            section.LastDayToDrop = reader.IsDBNull(13) ? null : reader.GetDateTime(13);
                            section.Active = reader.GetBoolean(14);

                            sections.Add(section);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving sections for course.", ex);
            }

            return sections;
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/01/2026
        /// Summary: Updates an existing section record in the database using the sp_update_section_by_id stored procedure.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added try-catch and ensured safe parameter handling.
        /// </Summary>
        /// </summary>
        public int UpdateSection(SectionRequest request)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand("sp_update_section_by_id", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@SectionID", SqlDbType.NVarChar, 50).Value = request.SectionId;
                    command.Parameters.Add("@CourseID", SqlDbType.Int).Value = request.CourseId;
                    command.Parameters.Add("@InstructorID", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                    command.Parameters.Add("@LocationID", SqlDbType.NVarChar, 50).Value = DBNull.Value;

                    command.Parameters.Add("@UserCapacity", SqlDbType.Int).Value = request.UserCapacity;
                    command.Parameters.Add("@IsOnlineOnly", SqlDbType.Bit).Value = request.IsOnlineOnly;

                    command.Parameters.Add("@SectionStartDate", SqlDbType.Date).Value = request.SectionStartDate.Date;
                    command.Parameters.Add("@SectionEndDate", SqlDbType.Date).Value = request.SectionEndDate.Date;

                    command.Parameters.Add("@Monday", SqlDbType.Bit).Value = request.Monday;
                    command.Parameters.Add("@Tuesday", SqlDbType.Bit).Value = request.Tuesday;
                    command.Parameters.Add("@Wednesday", SqlDbType.Bit).Value = request.Wednesday;
                    command.Parameters.Add("@Thursday", SqlDbType.Bit).Value = request.Thursday;
                    command.Parameters.Add("@Friday", SqlDbType.Bit).Value = request.Friday;

                    command.Parameters.Add("@LastDayToDrop", SqlDbType.Date).Value =
                        request.LastDayToDrop.HasValue ? request.LastDayToDrop.Value.Date : (object)DBNull.Value;

                    command.Parameters.Add("@SectionSummary", SqlDbType.NVarChar, 200).Value =
                        (object?)request.SectionSummary ?? DBNull.Value;

                    command.Parameters.Add("@SectionDetails", SqlDbType.NVarChar).Value =
                        (object?)request.SectionDetails ?? DBNull.Value;

                    command.Parameters.Add("@Active", SqlDbType.Bit).Value = request.Active;

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error updating section.", ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Returns a SectionRequest with data based on the given Section ID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="id">The id of the section</param>
        /// <returns>A SectionRequest object containing Section data</returns>
        public SectionRequest SelectSectionByID(string id)
        {
            SectionRequest section = null;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_section_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.Parameters.AddWithValue("@SectionID", id);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    section = new SectionRequest()
                    {
                        SectionId = reader.GetString(0),
                        CourseId = reader.GetInt32(1),
                        UserCapacity = reader.GetInt32(4),
                        IsOnlineOnly = reader.GetBoolean(5),
                        SectionStartDate = reader.GetDateTime(6),
                        SectionEndDate = reader.GetDateTime(7),
                        Monday = reader.GetBoolean(8),
                        Tuesday = reader.GetBoolean(9),
                        Wednesday = reader.GetBoolean(10),
                        Thursday = reader.GetBoolean(11),
                        Friday = reader.GetBoolean(12),
                        LastDayToDrop = reader.GetDateTime(13),
                        SectionSummary = reader.GetString(14),
                        SectionDetails = reader.GetString(15),
                        Active = reader.GetBoolean(18)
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

            return section;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Deactivates a section with the given id, returning the number of rows affected
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="id">The id of the section</param>
        /// <returns>The number of rows affected</returns>
        public int DeactivateSectionByID(string id)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_section_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.Parameters.AddWithValue("@SectionID", id);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return rows;
        }
    }
}