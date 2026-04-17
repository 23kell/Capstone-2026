using System;
using System.Collections.Generic;
using System.Data;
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
        /// Last updated by: Cooper Wilson
        /// Last updated: 04/08/2026
        /// Changes: Added lines to retrive CreatedAt and UpdatedAt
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
                        CreatedAt = reader.GetDateTime(13),
                        UpdatedAt = reader.IsDBNull(14) ? reader.GetDateTime(13) : reader.GetDateTime(14),
                        Active = reader.GetBoolean(15),
                    };
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return meeting;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Retrieves all meetings by their active status
        ///          from the database using sp_select_meetings_by_active
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Meeting> SelectMeetingsByActive(bool active = true)
        {
            List<Meeting> meetings = new List<Meeting>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_meetings_by_active";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Active", active);
            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        meetings.Add(new Meeting()
                        {
                            MeetingID = reader.GetInt32(0),
                            MeetingName = reader.GetString(1),
                            MeetingType = reader.GetString(2),
                            MeetingDescription = reader.IsDBNull(3) ? null : reader.GetString(3),
                            MeetingAddress = reader.GetString(4),
                            MeetingFrequency = reader.IsDBNull(5) ? null : reader.GetString(5),
                            // SQL time maps to TimeSpan, must convert TimeSpan to TimeOnly
                            StartTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6)),
                            EndTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(7)),
                            MeetingDay = reader.GetString(8),
                            MaxCapacity = reader.IsDBNull(9) ? 0 : reader.GetInt32(9),
                            CreatedAt = reader.GetDateTime(10),
                            UpdatedAt = reader.IsDBNull(11) ? reader.GetDateTime(10) : reader.GetDateTime(11),
                            Limitations = reader.GetString(12),
                            Active = reader.GetBoolean(13),
                            SponsorID = reader.GetInt32(14),
                            Notes = reader.GetString(15),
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

            return meetings;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/13/2026
        /// Summary: Attempts to update a meeting
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateMeeting(Meeting oldMeeting, Meeting newMeeting)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_meeting";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MeetingID", oldMeeting.MeetingID);
            cmd.Parameters.AddWithValue("@NewMeetingName", newMeeting.MeetingName);
            cmd.Parameters.AddWithValue("@NewMeetingType", newMeeting.MeetingType);
            cmd.Parameters.AddWithValue("@NewMeetingDescription", newMeeting.MeetingDescription);
            cmd.Parameters.AddWithValue("@NewMeetingAddress", newMeeting.MeetingAddress);
            cmd.Parameters.AddWithValue("@NewMeetingFrequency", newMeeting.MeetingFrequency);
            cmd.Parameters.AddWithValue("@NewStartTime", newMeeting.StartTime);
            cmd.Parameters.AddWithValue("@NewEndTime", newMeeting.EndTime);
            cmd.Parameters.AddWithValue("@NewMeetingDay", newMeeting.MeetingDay);
            cmd.Parameters.AddWithValue("@NewMaxCapacity", newMeeting.MaxCapacity);
            cmd.Parameters.AddWithValue("@NewUpdatedAt", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("@NewLimitation", newMeeting.Limitations);
            cmd.Parameters.AddWithValue("@NewActive", newMeeting.Active);
            cmd.Parameters.AddWithValue("@NewSponsorID", newMeeting.SponsorID);
            cmd.Parameters.AddWithValue("@NewNotes", newMeeting.Notes);

            cmd.Parameters.AddWithValue("@OldMeetingName", oldMeeting.MeetingName);
            cmd.Parameters.AddWithValue("@OldMeetingType", oldMeeting.MeetingType);
            cmd.Parameters.AddWithValue("@OldMeetingDescription", oldMeeting.MeetingDescription);
            cmd.Parameters.AddWithValue("@OldMeetingAddress", oldMeeting.MeetingAddress);
            cmd.Parameters.AddWithValue("@OldMeetingFrequency", oldMeeting.MeetingFrequency);
            cmd.Parameters.AddWithValue("@OldStartTime", oldMeeting.StartTime);
            cmd.Parameters.AddWithValue("@OldEndTime", oldMeeting.EndTime);
            cmd.Parameters.AddWithValue("@OldMeetingDay", oldMeeting.MeetingDay);
            cmd.Parameters.AddWithValue("@OldMaxCapacity", oldMeeting.MaxCapacity);
            cmd.Parameters.AddWithValue("@OldCreatedAt", oldMeeting.CreatedAt);
            cmd.Parameters.AddWithValue("@OldUpdatedAt", oldMeeting.UpdatedAt);
            cmd.Parameters.AddWithValue("@OldLimitation", oldMeeting.Limitations);
            cmd.Parameters.AddWithValue("@OldActive", oldMeeting.Active);
            cmd.Parameters.AddWithValue("@OldSponsorID", oldMeeting.SponsorID);
            cmd.Parameters.AddWithValue("@OldNotes", oldMeeting.Notes);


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
    }
}
