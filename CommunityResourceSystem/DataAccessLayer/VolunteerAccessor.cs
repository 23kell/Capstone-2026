using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Accessor for Volunteers
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
    /// </summary>
    public class VolunteerAccessor : IVolunteerAccessor
    {
        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Gets volunteer data from the userId, returning null
        ///                     if user is not a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        public Volunteer SelectVolunteerByUserID(string userId)
        {
            Volunteer volunteer = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_volunteer_by_userid";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userId);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    volunteer = new Volunteer()
                    {
                        VolunteerID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        GroupID = reader.GetInt32(2),
                        Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Active = reader.GetBoolean(4),
                        StatusID = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Website = reader.IsDBNull(6) ? null : reader.GetString(6),
                        WillingnessDescription = reader.IsDBNull(7) ? null : reader.GetString(7),
                        RequestsCompleted = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                        RequestsInProgress = reader.IsDBNull(9) ? 0 : reader.GetInt32(9),
                        AvgRequestTime = reader.IsDBNull(10) ? null : reader.GetString(10),
                        SignedUp = reader.GetDateTime(11),
                        ReviewAvg = reader.IsDBNull(12) ? null : reader.GetString(12),
                        VolunteerHourTrack = reader.GetBoolean(13),
                        VolunteerHours = reader.IsDBNull(14) ? 0 : reader.GetInt32(14),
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

            return volunteer;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026   
        /// Summary: Method for inserting volunteer
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertVolunteer(Volunteer volunteer)
        {

            int result = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", volunteer.UserID);
            cmd.Parameters.AddWithValue("@GroupID", volunteer.GroupID);
            cmd.Parameters.AddWithValue("@Description", volunteer.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Active", volunteer.Active);
            cmd.Parameters.AddWithValue("@StatusID", volunteer.StatusID ?? "Pending");
            cmd.Parameters.AddWithValue("@Website", volunteer.Website ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@WillingnessDescription", volunteer.WillingnessDescription ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RequestsCompleted", volunteer.RequestsCompleted);
            cmd.Parameters.AddWithValue("@RequestsInProgress", volunteer.RequestsInProgress);
            cmd.Parameters.AddWithValue("@AvgRequestTime", volunteer.AvgRequestTime ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SignedUp", volunteer.SignedUp == default ? DateTime.Now : volunteer.SignedUp);
            cmd.Parameters.AddWithValue("@ReviewAvg", volunteer.ReviewAvg ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@VolunteerHourTrack", volunteer.VolunteerHourTrack);
            cmd.Parameters.AddWithValue("@VolunteerHours", volunteer.VolunteerHours);

            try
            {
                conn.Open();
                result = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }

            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026   
        /// Summary: Method for selecting all volunteers
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Volunteer> SelectAllVolunteers()
        {
            List<Volunteer> volunteers = new List<Volunteer>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_volunteers", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    volunteers.Add(new Volunteer()
                    {
                        VolunteerID = reader.GetInt32(reader.GetOrdinal("VolunteerID")),
                        UserID = reader.GetString(reader.GetOrdinal("UserID")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                        Active = reader.GetBoolean(reader.GetOrdinal("Active")),
                        StatusID = reader.IsDBNull(reader.GetOrdinal("StatusID")) ? null : reader.GetString(reader.GetOrdinal("StatusID")),
                        Website = reader.IsDBNull(reader.GetOrdinal("Website")) ? null : reader.GetString(reader.GetOrdinal("Website")),
                        WillingnessDescription = reader.IsDBNull(reader.GetOrdinal("WillingnessDescription")) ? null : reader.GetString(reader.GetOrdinal("WillingnessDescription")),
                        RequestsCompleted = reader.IsDBNull(reader.GetOrdinal("RequestsCompleted")) ? 0 : reader.GetInt32(reader.GetOrdinal("RequestsCompleted")),
                        RequestsInProgress = reader.IsDBNull(reader.GetOrdinal("RequestsInProgress")) ? 0 : reader.GetInt32(reader.GetOrdinal("RequestsInProgress")),
                        AvgRequestTime = reader.IsDBNull(reader.GetOrdinal("AvgRequestTime")) ? null : reader.GetString(reader.GetOrdinal("AvgRequestTime")),
                        SignedUp = reader.GetDateTime(reader.GetOrdinal("SignedUp")),
                        ReviewAvg = reader.IsDBNull(reader.GetOrdinal("ReviewAvg")) ? null : reader.GetString(reader.GetOrdinal("ReviewAvg")),
                        VolunteerHourTrack = reader.GetBoolean(reader.GetOrdinal("VolunteerHourTrack")),
                        VolunteerHours = reader.IsDBNull(reader.GetOrdinal("VolunteerHours")) ? 0 : reader.GetInt32(reader.GetOrdinal("VolunteerHours"))
                    });
                }
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return volunteers;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026   
        /// Summary: Method for selecting all volunteersVM, has no difference between the SelectAllVolunteersVM
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<VolunteerVM> SelectAllVolunteersVM()
        {
            List<VolunteerVM> volunteers = new List<VolunteerVM>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_volunteers", conn);
            var cmdem = new SqlCommand("sp_select_user", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmdem.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    volunteers.Add(new VolunteerVM()
                    {
                        VolunteerID = reader.GetInt32(reader.GetOrdinal("VolunteerID")),
                        UserID = reader.GetString(reader.GetOrdinal("UserID")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                        Active = reader.GetBoolean(reader.GetOrdinal("Active")),
                        StatusID = reader.IsDBNull(reader.GetOrdinal("StatusID")) ? null : reader.GetString(reader.GetOrdinal("StatusID")),
                        Website = reader.IsDBNull(reader.GetOrdinal("Website")) ? null : reader.GetString(reader.GetOrdinal("Website")),
                        WillingnessDescription = reader.IsDBNull(reader.GetOrdinal("WillingnessDescription")) ? null : reader.GetString(reader.GetOrdinal("WillingnessDescription")),
                        RequestsCompleted = reader.IsDBNull(reader.GetOrdinal("RequestsCompleted")) ? 0 : reader.GetInt32(reader.GetOrdinal("RequestsCompleted")),
                        RequestsInProgress = reader.IsDBNull(reader.GetOrdinal("RequestsInProgress")) ? 0 : reader.GetInt32(reader.GetOrdinal("RequestsInProgress")),
                        AvgRequestTime = reader.IsDBNull(reader.GetOrdinal("AvgRequestTime")) ? null : reader.GetString(reader.GetOrdinal("AvgRequestTime")),
                        SignedUp = reader.GetDateTime(reader.GetOrdinal("SignedUp")),
                        ReviewAvg = reader.IsDBNull(reader.GetOrdinal("ReviewAvg")) ? null : reader.GetString(reader.GetOrdinal("ReviewAvg")),
                        VolunteerHourTrack = reader.GetBoolean(reader.GetOrdinal("VolunteerHourTrack")),
                        VolunteerHours = reader.IsDBNull(reader.GetOrdinal("VolunteerHours")) ? 0 : reader.GetInt32(reader.GetOrdinal("VolunteerHours"))
                    });
                }
                reader.Close();
                foreach (var s in volunteers)
                {
                    cmdem.Parameters.AddWithValue("@UserID", s.UserID);
                    var readervm = cmdem.ExecuteReader();
                    if (readervm.HasRows)
                    {
                        readervm.Read();
                        s.Email = readervm.GetString(1);
                    }
                    cmdem.Parameters.Clear();
                    readervm.Close();
                }
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return volunteers;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026   
        /// Summary: Method for updating a volunteer
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateVolunteer(Volunteer oldVolunteer, Volunteer newVolunteer)
        {
            int result = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VolunteerID", newVolunteer.VolunteerID);
            cmd.Parameters.AddWithValue("@UserID", newVolunteer.UserID);
            cmd.Parameters.AddWithValue("@GroupID", newVolunteer.GroupID);
            cmd.Parameters.AddWithValue("@Description", newVolunteer.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Active", newVolunteer.Active);
            cmd.Parameters.AddWithValue("@StatusID", newVolunteer.StatusID ?? "Pending");
            cmd.Parameters.AddWithValue("@Website", newVolunteer.Website ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@WillingnessDescription", newVolunteer.WillingnessDescription ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RequestsCompleted", newVolunteer.RequestsCompleted);
            cmd.Parameters.AddWithValue("@RequestsInProgress", newVolunteer.RequestsInProgress);
            cmd.Parameters.AddWithValue("@AvgRequestTime", newVolunteer.AvgRequestTime ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SignedUp", newVolunteer.SignedUp);
            cmd.Parameters.AddWithValue("@ReviewAvg", newVolunteer.ReviewAvg ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@VolunteerHourTrack", newVolunteer.VolunteerHourTrack);
            cmd.Parameters.AddWithValue("@VolunteerHours", newVolunteer.VolunteerHours);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026   
        /// Summary: Method for updating a volunteer's status
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateVolunteerStatus(int volunteerID, string statusID)
        {
            int result = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_volunteer_status", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@StatusID", statusID);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026   
        /// Summary: Method for deactivating a volunteer
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateVolunteer(int volunteerID)
        {
            int result = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_deactivate_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/22/2026   
        /// Summary: Method for activating a volunteer
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ActivateVolunteer(int volunteerID)
        {
            int result = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_activate_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026   
        /// Summary: Method for selecting all groups
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Group> SelectAllGroups()
        {
            List<Group> groups = new List<Group>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_groups", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    groups.Add(new Group()
                    {
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        GroupName = reader.GetString(reader.GetOrdinal("GroupName")),
                        UserID = reader.GetString(reader.GetOrdinal("UserID"))
                    });
                }
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return groups;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/23/2026   
        /// Summary: Method for selecting all statuses
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Status> SelectAllStatuses()
        {
            List<Status> statuses = new List<Status>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_statuses", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    statuses.Add(new Status()
                    {
                        StatusID = reader.GetString(reader.GetOrdinal("StatusID")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description"))
                    });
                }
            }
            catch (Exception) { throw; }
            finally { conn.Close(); }
            return statuses;
        }

    }
}
