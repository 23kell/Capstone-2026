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
    /// Summary: Data access implementation for volunteer request sign up operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class RequestSignUpAccessor : IRequestSignUpAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Inserts a new volunteer sign up for a task and returns the generated SignUpID.
        /// </summary>
        public int InsertRequestSignUp(int volunteerID, int taskID)
        {
            int newSignUpID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_request_sign_up", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@TaskID", taskID);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    newSignUpID = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem creating the volunteer sign up.", ex);
            }
            finally
            {
                conn.Close();
            }

            return newSignUpID;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Updates the status of a volunteer sign up record.
        /// </summary>
        public int UpdateRequestSignUp(int volunteerID, int taskID, string signUpStatus, string approvedBy)
        {
            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_request_sign_up", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@TaskID", taskID);
            cmd.Parameters.AddWithValue("@SignUpStatus", signUpStatus);

            if (string.IsNullOrWhiteSpace(approvedBy))
            {
                cmd.Parameters.Add("@ApprovedBy", SqlDbType.NVarChar, 50).Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue("@ApprovedBy", approvedBy);
            }

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem updating the volunteer sign up.", ex);
            }
            finally
            {
                conn.Close();
            }

            return rowsAffected;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Cancels (soft-deletes) an active volunteer sign up.
        /// </summary>
        public int DeleteRequestSignUp(int volunteerID, int taskID)
        {
            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_delete_request_sign_up", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@TaskID", taskID);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem cancelling the volunteer sign up.", ex);
            }
            finally
            {
                conn.Close();
            }

            return rowsAffected;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all active sign ups for a specific task.
        /// </summary>
        public List<RequestSignUp> SelectVolunteerSignUpsByTask(int taskID)
        {
            List<RequestSignUp> signUps = new List<RequestSignUp>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_volunteer_sign_up_by_task", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TaskID", taskID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    signUps.Add(new RequestSignUp()
                    {
                        SignUpID = reader.GetInt32(0),
                        VolunteerID = reader.GetInt32(1),
                        TaskID = reader.GetInt32(2),
                        SignUpStatus = reader.GetString(3),
                        Active = reader.GetBoolean(4),
                        DateCreated = reader.GetDateTime(5),
                        DateModified = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                        ApprovedBy = reader.IsDBNull(7) ? null : reader.GetString(7),
                        ApprovedDate = reader.IsDBNull(8) ? null : reader.GetDateTime(8)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving sign ups for the task.", ex);
            }
            finally
            {
                conn.Close();
            }

            return signUps;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves all active sign ups for a specific volunteer.
        /// </summary>
        public List<RequestSignUp> SelectRequestSignUpsByVolunteer(int volunteerID)
        {
            List<RequestSignUp> signUps = new List<RequestSignUp>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_request_sign_up_by_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    signUps.Add(new RequestSignUp()
                    {
                        SignUpID = reader.GetInt32(0),
                        VolunteerID = reader.GetInt32(1),
                        TaskID = reader.GetInt32(2),
                        SignUpStatus = reader.GetString(3),
                        Active = reader.GetBoolean(4),
                        DateCreated = reader.GetDateTime(5),
                        DateModified = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                        ApprovedBy = reader.IsDBNull(7) ? null : reader.GetString(7),
                        ApprovedDate = reader.IsDBNull(8) ? null : reader.GetDateTime(8)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving sign ups for the volunteer.", ex);
            }
            finally
            {
                conn.Close();
            }

            return signUps;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves a single sign up record matching the volunteer and task IDs.
        ///          Returns null if no record is found.
        /// </summary>
        public RequestSignUp SelectRequestSignUpByVolunteerAndTask(int volunteerID, int taskID)
        {
            RequestSignUp signUp = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_request_sign_up_by_volunteer_and_task", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@TaskID", taskID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    signUp = new RequestSignUp()
                    {
                        SignUpID = reader.GetInt32(0),
                        VolunteerID = reader.GetInt32(1),
                        TaskID = reader.GetInt32(2),
                        SignUpStatus = reader.GetString(3),
                        Active = reader.GetBoolean(4),
                        DateCreated = reader.GetDateTime(5),
                        DateModified = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                        ApprovedBy = reader.IsDBNull(7) ? null : reader.GetString(7),
                        ApprovedDate = reader.IsDBNull(8) ? null : reader.GetDateTime(8)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving the volunteer sign up.", ex);
            }
            finally
            {
                conn.Close();
            }

            return signUp;
        }
    }
}
