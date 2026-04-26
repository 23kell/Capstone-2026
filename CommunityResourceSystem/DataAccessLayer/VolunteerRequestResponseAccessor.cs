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
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Data access implementation for volunteer request response operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class VolunteerRequestResponseAccessor : IVolunteerRequestResponseAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves the volunteer response for a specific request and volunteer combination.
        /// </summary>
        public VolunteerRequestResponse? SelectVolunteerRequestResponseByRequestAndVolunteer(int requestID, int volunteerID)
        {
            VolunteerRequestResponse? response = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_volunteer_request_response_by_request_and_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequestID", requestID);
            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    response = new VolunteerRequestResponse()
                    {
                        ResponseID = reader.GetInt32(0),
                        RequestID = reader.GetInt32(1),
                        VolunteerID = reader.GetInt32(2),
                        ResponseStatus = reader.GetString(3),
                        ResponseDate = reader.GetDateTime(4),
                        Notes = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Active = reader.GetBoolean(6)
                    };
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving the volunteer request response.", ex);
            }
            finally
            {
                conn.Close();
            }

            return response;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Inserts a new volunteer response record and returns the generated ResponseID.
        /// </summary>
        public int InsertVolunteerRequestResponse(int requestID, int volunteerID, string responseStatus, string? notes)
        {
            int newResponseID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_volunteer_request_response", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequestID", requestID);
            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@ResponseStatus", responseStatus);

            if (string.IsNullOrWhiteSpace(notes))
            {
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue("@Notes", notes);
            }

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    newResponseID = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem creating the volunteer request response.", ex);
            }
            finally
            {
                conn.Close();
            }

            return newResponseID;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Updates an existing volunteer response record with new status and notes.
        /// </summary>
        public int UpdateVolunteerRequestResponse(int requestID, int volunteerID, string responseStatus, string? notes)
        {
            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_volunteer_request_response", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequestID", requestID);
            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);
            cmd.Parameters.AddWithValue("@ResponseStatus", responseStatus);

            if (string.IsNullOrWhiteSpace(notes))
            {
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue("@Notes", notes);
            }

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem updating the volunteer request response.", ex);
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
        /// Summary: Updates the request to mark it as accepted by the volunteer.
        /// </summary>
        public int UpdateRequestAcceptByVolunteer(int requestID, int volunteerID, int? modifiedBy)
        {
            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_request_accept_by_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequestID", requestID);
            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);

            if (modifiedBy.HasValue)
            {
                cmd.Parameters.AddWithValue("@ModifiedBy", modifiedBy.Value);
            }
            else
            {
                cmd.Parameters.Add("@ModifiedBy", SqlDbType.Int).Value = DBNull.Value;
            }

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem accepting the request.", ex);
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
        /// Summary: Records a decline action while keeping the request open for other volunteers.
        /// </summary>
        public int UpdateRequestDeclineKeepOpen(int requestID)
        {
            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_request_decline_keep_open", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequestID", requestID);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem declining the request.", ex);
            }
            finally
            {
                conn.Close();
            }

            return rowsAffected;
        }
    }
}
