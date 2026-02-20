using DataDomain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;
using DataAccessInterfaces;

namespace DataAccessLayer
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/11/2026
    /// Summary: Provides SQL Server data access for Section records. Implements ISectionAccessor using ADO.NET to insert, update, and retrieve active sections from the communityDb database.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/11/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public class SectionAccessor : ISectionAccessor
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/05/2026
        /// Summary: Inserts a Section record by executing the sp_insert_section stored procedure using values from the provided SectionRequest and returns the number of rows affected.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/11/2026
        /// What Was Changed: deleted ImagePath parameter handling as it is not part of the Section table
        /// </Summary>
        /// </summary>
        public int InsertSection(SectionRequest request)
        {
            int rowsAffected;

            using (SqlConnection connection = DBConnection.GetConnection())
            using (SqlCommand command = new SqlCommand("sp_insert_section", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@SectionID", SqlDbType.NVarChar, 50).Value = request.SectionId;
                command.Parameters.Add("@CourseID", SqlDbType.NVarChar, 50).Value = request.CourseId;

                command.Parameters.Add("@InstructorID", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                command.Parameters.Add("@LocationID", SqlDbType.NVarChar, 50).Value = DBNull.Value;

                command.Parameters.Add("@UserCapacity", SqlDbType.NVarChar, 50).Value = request.UserCapacity.ToString();

                command.Parameters.Add("@IsOnlineOnly", SqlDbType.Bit).Value = request.IsOnlineOnly;

                command.Parameters.Add("@SectionStartDate", SqlDbType.Date).Value = request.SectionStartDate;
                command.Parameters.Add("@SectionEndDate", SqlDbType.Date).Value = request.SectionEndDate;


                command.Parameters.Add("@SundayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@SundayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@MondayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@MondayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@TuesdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@TuesdayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@WednesdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@WednesdayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@ThursdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@ThursdayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@FridayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@FridayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@SaturdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@SaturdayEndTime", SqlDbType.Time).Value = DBNull.Value;

                command.Parameters.Add("@LastDayToDrop", SqlDbType.Date).Value = request.LastDayToDrop;

                command.Parameters.Add("@SectionSummary", SqlDbType.NVarChar, 200).Value = (object)request.SectionSummary ?? DBNull.Value;

                command.Parameters.Add("@SectionDetails", SqlDbType.NVarChar).Value = (object)request.SectionDetails ?? DBNull.Value;

                command.Parameters.Add("@Active", SqlDbType.Bit).Value = request.Active;

                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }

            return rowsAffected;
        }




        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/05/2026
        /// Summary: Retrieves all active sections from the Section table and maps SectionID, CourseID, SectionSummary, and SectionDetails into a list of SectionRequest objects.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/05/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public List<SectionRequest> SelectSections()
        {
            List<SectionRequest> sections = new List<SectionRequest>();

            using (SqlConnection connection = DBConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT SectionID, CourseID, SectionSummary, SectionDetails FROM Section WHERE Active = 1",
                connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SectionRequest section = new SectionRequest();

                        section.SectionId = reader.GetString(0);
                        section.CourseId = reader.GetString(1);


                        if (!reader.IsDBNull(2))
                        {
                            section.SectionSummary = reader.GetString(2);
                        }

                        if (!reader.IsDBNull(3))
                        {
                            section.SectionDetails = reader.GetString(3);
                        }

                        sections.Add(section);
                    }
                }
            }

            return sections;
        }

      
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/07/2026
        /// Summary: Updates an existing Section record by executing the sp_update_section_by_id stored procedure using values from the provided SectionRequest and returns the number of rows affected.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/11/2026
        /// What Was Changed: deleted ImagePath parameter handling as it is not part of the Section table
        /// </Summary>
        /// </summary>
        public int UpdateSection(SectionRequest request)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = DBConnection.GetConnection())
            using (SqlCommand command = new SqlCommand("sp_update_section_by_id", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@SectionID", SqlDbType.NVarChar, 50).Value = request.SectionId;
                command.Parameters.Add("@CourseID", SqlDbType.NVarChar, 50).Value = request.CourseId;

                command.Parameters.Add("@InstructorID", SqlDbType.NVarChar, 50).Value = DBNull.Value;
                command.Parameters.Add("@LocationID", SqlDbType.NVarChar, 50).Value = DBNull.Value;

                command.Parameters.Add("@UserCapacity", SqlDbType.NVarChar, 50).Value = request.UserCapacity.ToString();
                command.Parameters.Add("@IsOnlineOnly", SqlDbType.Bit).Value = request.IsOnlineOnly;

                command.Parameters.Add("@SectionStartDate", SqlDbType.Date).Value = request.SectionStartDate.Date;
                command.Parameters.Add("@SectionEndDate", SqlDbType.Date).Value = request.SectionEndDate.Date;

                command.Parameters.Add("@SundayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@SundayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@MondayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@MondayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@TuesdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@TuesdayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@WednesdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@WednesdayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@ThursdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@ThursdayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@FridayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@FridayEndTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@SaturdayStartTime", SqlDbType.Time).Value = DBNull.Value;
                command.Parameters.Add("@SaturdayEndTime", SqlDbType.Time).Value = DBNull.Value;

                command.Parameters.Add("@LastDayToDrop", SqlDbType.Date).Value = request.LastDayToDrop.Date;

                command.Parameters.Add("@SectionSummary", SqlDbType.NVarChar, 200)
                       .Value = request.SectionSummary ?? (object)DBNull.Value;

                command.Parameters.Add("@SectionDetails", SqlDbType.NVarChar)
                       .Value = request.SectionDetails ?? (object)DBNull.Value;

                command.Parameters.Add("@Active", SqlDbType.Bit).Value = request.Active;

                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }

            return rowsAffected;
        }
    }
}
