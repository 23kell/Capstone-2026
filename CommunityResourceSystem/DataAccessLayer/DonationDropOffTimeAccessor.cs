
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: This class provides database access functionality for donation drop-off time operations,
    ///          including creating, deleting, and retrieving drop-off times for UC-CCW-05.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationDropOffTimeAccessor : IDonationDropOffTimeAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: This method retrieves all active drop-off times for a user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public List<DonationDropOffTime> SelectDropOffTimesByUserID(string userID)
        {
            List<DonationDropOffTime> dropOffTimes = new List<DonationDropOffTime>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_dropoff_times_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dropOffTimes.Add(new DonationDropOffTime()
                    {
                        DropOffTimeID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        DonationID = reader.IsDBNull(2) ? null : reader.GetString(2),
                        DropOffDate = reader.GetDateTime(3),
                        DropOffStartTime = reader.GetTimeSpan(4),
                        DropOffEndTime = reader.GetTimeSpan(5),
                        Status = reader.GetString(6),
                        Notes = reader.IsDBNull(7) ? null : reader.GetString(7),
                        CreatedAt = reader.GetDateTime(8),
                        UpdatedAt = reader.GetDateTime(9),
                        Active = reader.GetBoolean(10)
                    });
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
            return dropOffTimes;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: This method retrieves a specific drop-off time by ID and user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public DonationDropOffTime? SelectDropOffTimeByID(string dropOffTimeID, string userID)
        {
            DonationDropOffTime? dropOffTime = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_dropoff_time_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DropOffTimeID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DropOffTimeID"].Value = dropOffTimeID;
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    dropOffTime = new DonationDropOffTime()
                    {
                        DropOffTimeID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        DonationID = reader.IsDBNull(2) ? null : reader.GetString(2),
                        DropOffDate = reader.GetDateTime(3),
                        DropOffStartTime = reader.GetTimeSpan(4),
                        DropOffEndTime = reader.GetTimeSpan(5),
                        Status = reader.GetString(6),
                        Notes = reader.IsDBNull(7) ? null : reader.GetString(7),
                        CreatedAt = reader.GetDateTime(8),
                        UpdatedAt = reader.GetDateTime(9),
                        Active = reader.GetBoolean(10)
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
            return dropOffTime;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: This method deletes (deactivates) a drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int DeleteDropOffTime(string dropOffTimeID, string userID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_dropoff_time_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DropOffTimeID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DropOffTimeID"].Value = dropOffTimeID;
            cmd.Parameters["@UserID"].Value = userID;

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
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: This method inserts a new drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int InsertDropOffTime(DonationDropOffTime dropOffTime)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_dropoff_time";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DropOffTimeID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@DropOffDate", System.Data.SqlDbType.Date);
            cmd.Parameters.Add("@DropOffStartTime", System.Data.SqlDbType.Time, 7);
            cmd.Parameters.Add("@DropOffEndTime", System.Data.SqlDbType.Time, 7);
            cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 20);
            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.NVarChar, 500);
            
            cmd.Parameters["@DropOffTimeID"].Value = dropOffTime.DropOffTimeID;
            cmd.Parameters["@UserID"].Value = dropOffTime.UserID;
            cmd.Parameters["@DonationID"].Value = (object?)dropOffTime.DonationID ?? DBNull.Value;
            cmd.Parameters["@DropOffDate"].Value = dropOffTime.DropOffDate;
            cmd.Parameters["@DropOffStartTime"].Value = dropOffTime.DropOffStartTime;
            cmd.Parameters["@DropOffEndTime"].Value = dropOffTime.DropOffEndTime;
            cmd.Parameters["@Status"].Value = dropOffTime.Status;
            cmd.Parameters["@Notes"].Value = (object?)dropOffTime.Notes ?? DBNull.Value;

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
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: This method retrieves drop-off time by donation ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public DonationDropOffTime? SelectDropOffTimeByDonationID(string donationID, string userID)
        {
            
            DonationDropOffTime? dropOffTime = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_dropoff_time_by_donation_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    dropOffTime = new DonationDropOffTime()
                    {
                        DropOffTimeID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        DonationID = reader.IsDBNull(2) ? null : reader.GetString(2),
                        DropOffDate = reader.GetDateTime(3),
                        DropOffStartTime = reader.GetTimeSpan(4),
                        DropOffEndTime = reader.GetTimeSpan(5),
                        Status = reader.GetString(6),
                        Notes = reader.IsDBNull(7) ? null : reader.GetString(7),
                        CreatedAt = reader.GetDateTime(8),
                        UpdatedAt = reader.GetDateTime(9),
                        Active = reader.GetBoolean(10)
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

            return dropOffTime;
        }
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: This method updates drop-off time status.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int UpdateDropOffTimeStatus(string dropOffTimeID, string userID, string status)
        {
            
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_dropoff_time_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DropOffTimeID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 20);
            cmd.Parameters["@DropOffTimeID"].Value = dropOffTimeID;
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@Status"].Value = status;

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
