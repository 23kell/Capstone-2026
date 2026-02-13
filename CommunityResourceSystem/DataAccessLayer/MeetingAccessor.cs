using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 01/28/2026
    /// Summary: The data access class for meetings
    /// Last updated by: Lawson Brandenburg
    /// Last updated: 01/28/2026
    /// Changes: Initial Creation.
    /// </summary>
    public class MeetingAccessor : IMeetingAccessor
    {
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/9/2026
        /// Summary: A method for deactivating a meeting by its selected id.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int DeactivateMeetingByID(int id)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_deactivate_meeting_by_id";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.
                Add("@MeetingID", System.Data.SqlDbType.Int);

            cmd.Parameters["@MeetingID"].Value = id;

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
        /// Creator: Lawson Brandenburg
        /// Created: 01/28/2026
        /// Summary: The method to take in a meeting and insert it into the requisite table.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 01/28/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int InsertMeeting(Meeting meeting)
        {
            int newMeetingID;

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_insert_meeting";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@MeetingName", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@MeetingType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@MeetingDescription", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@MeetingAddress", System.Data.SqlDbType.NVarChar, 255);
            cmd.Parameters.Add("@MeetingFrequency", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StartTime", System.Data.SqlDbType.Time);
            cmd.Parameters.Add("@EndTime", System.Data.SqlDbType.Time);
            cmd.Parameters.Add("@MeetingDay", System.Data.SqlDbType.NVarChar, 20);
            cmd.Parameters.Add("@MeetingCapacity", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@Limitation", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@SponsorID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.NVarChar, 255);

            cmd.Parameters["@MeetingName"].Value = meeting.MeetingName;
            cmd.Parameters["@MeetingType"].Value = meeting.MeetingType;
            cmd.Parameters["@MeetingDescription"].Value = meeting.MeetingDescription;
            cmd.Parameters["@MeetingAddress"].Value = meeting.MeetingAddress;
            cmd.Parameters["@MeetingFrequency"].Value = meeting.MeetingFrequency;
            cmd.Parameters["@StartTime"].Value = meeting.StartTime;
            cmd.Parameters["@EndTime"].Value = meeting.EndTime;
            cmd.Parameters["@MeetingCapacity"].Value = meeting.MaxCapacity;
            cmd.Parameters["@Limitation"].Value = meeting.Limitations;
            cmd.Parameters["@MeetingDay"].Value = meeting.MeetingDay;
            cmd.Parameters["@SponsorID"].Value = meeting.SponsorID;
            cmd.Parameters["@Notes"].Value = meeting.Notes;

            try
            {
                conn.Open();
                newMeetingID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data access for adding a meeting has failed. " + ex);
            }
            finally { 
                conn.Close(); 
            }   

            return newMeetingID;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/6/2026
        /// Summary: The method to get all meeting types from the database for use elsewhere.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/6/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<string> SelectAllMeetingTypes()
        {
            List<string> meetingTypes = new List<string>();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_all_meetingtypes";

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
                        meetingTypes.Add(reader.GetString(0));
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

            return meetingTypes;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 2/9/2026
        /// Summary: A method for selecting a single meeting by its ID.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/9/2026
        /// Changes: Initial Creation.
        /// </summary>
        public Meeting SelectAMeetingByID(int id)
        {
            Meeting meeting = null;

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_a_meeting_by_id";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@MeetingID", System.Data.SqlDbType.Int);

            cmd.Parameters["@MeetingID"].Value = id;

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    meeting = new Meeting()
                    {
                        MeetingID = reader.GetInt32(0),
                        MeetingName = reader.GetString(1),
                        MeetingDescription = reader.GetString(2),
                        MeetingAddress = reader.GetString(3),
                        MeetingFrequency = reader.GetString(4),
                        StartTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(5)),
                        EndTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6)),
                        MeetingDay = reader.GetString(7),
                        MaxCapacity = reader.GetInt32(8),
                        Limitations = reader.GetString(9),
                        SponsorID = reader.GetInt32(10),
                        Notes = reader.GetString(11),
                        MeetingType = reader.GetString(12),
                    };
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return meeting;
        }
    }
}
