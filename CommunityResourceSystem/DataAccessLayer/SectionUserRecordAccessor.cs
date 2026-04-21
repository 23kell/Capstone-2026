using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: Class for retrieving section user record data
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class SectionUserRecordAccessor : ISectionUserRecordAccessor
    {
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for inserting a new section user record
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertSectionUserRecord(SectionUserRecord record)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_section_user_record";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SectionID", record.SectionID);
            cmd.Parameters.AddWithValue("@UserID", record.UserID);
            cmd.Parameters.AddWithValue("@LetterGrade", record.LetterGrade);
            cmd.Parameters.AddWithValue("@FinishedOn", record.FinishedOn);
            cmd.Parameters.AddWithValue("@Result", record.Result);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Selects all section user records
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<SectionUserRecord> SelectAllSectionUserRecords()
        {
            List<SectionUserRecord> records = new List<SectionUserRecord>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_section_user_records";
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
                        records.Add(new SectionUserRecord()
                        {
                            SectionID = reader.GetString(0),
                            UserID = reader.GetString(1),
                            LetterGrade = reader.GetString(2)[0],
                            FinishedOn = reader.GetFieldValue<DateOnly>(3),
                            Result = reader.GetString(4),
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

            return records;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Changes Banned to Withdrew for each section user record for a user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UnbanSectionUserRecord(string userID)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_unban_section_user_record";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);


            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
