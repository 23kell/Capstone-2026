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
    /// Created: 01/29/2026
    /// Summary: Fake data access class for Recipient Requests used in unit testing.
    ///          Stores request records in memory and simulates database behavior.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 02/20/2026
    /// What Was Changed: Added in-memory seed data for request feature tests.
    /// </summary>
    public class RequestAccessor : IRequestAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Cancels an active request in the database
        /// </summary>
        /// <param name="requestId">The ID of the request to cancel</param>
        /// <param name="cancellationReason">The reason for cancellation</param>
        /// <returns>Number of rows affected (1 if successful, 0 if failed)</returns>
        /// <exception cref="ApplicationException">Thrown when database operation fails</exception>
        public int CancelRequest(int requestId, string cancellationReason)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_request_cancel", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
            cmd.Parameters.Add("@CancellationReason", SqlDbType.NVarChar, 1000).Value = cancellationReason;
            cmd.Parameters.Add("@DateCancelled", SqlDbType.DateTime).Value = DateTime.Now;

            // Capture RETURN value (RETURN @@ROWCOUNT)
            var returnParam = cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);
            returnParam.Direction = ParameterDirection.ReturnValue;

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();

                // This will be 1 when cancellation succeeded, 0 if not found/already cancelled
                return (int)returnParam.Value;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error cancelling request.", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/30/2026
        /// Summary: Retrieves all requests for a specific user from database
        /// </summary>
        /// <param name="userId">The user's ID</param>
        /// <returns>List of all requests for the user</returns>
        /// <exception cref="ApplicationException">Thrown when database operation fails</exception>
        public List<Request> SelectRequestsByUser(string userId)
        {
            List<Request> requests = new List<Request>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_requests_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userId);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        requests.Add(new Request()
                        {
                            RequestID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            VolunteerID = reader.GetInt32(2),
                            RequestTypeID = reader.GetString(3),
                            RequestDescription = reader.GetString(4),
                            StartDateTime = reader.GetDateTime(5),
                            StartAddress = reader.GetString(6),
                            EndDateTime = reader.GetDateTime(7),
                            EndAddress = reader.GetString(8),
                            Active = reader.GetBoolean(9),
                            DateCreated = reader.GetDateTime(10),
                            DateModified = reader.IsDBNull(11) ? (DateTime?)null : reader.GetDateTime(11),
                            DateCancelled = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                            CreatedBy = reader.GetInt32(13),
                            ModifiedBy = reader.IsDBNull(14) ? (int?)null : reader.GetInt32(14),
                            CancellationReason = reader.IsDBNull(15) ? null : reader.GetString(15)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving requests.", ex);
            }
            finally
            {
                conn.Close();
            }

            return requests;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/30/2026
        /// Summary: Retrieves requests by user and status from database
        /// </summary>
        /// <param name="userId">The user's ID</param>
        /// <param name="active">True for active requests, false for cancelled</param>
        /// <returns>List of requests matching criteria</returns>
        /// <exception cref="ApplicationException">Thrown when database operation fails</exception>
        public List<Request> SelectRequestsByUserAndStatus(string userId, bool active)
        {
            List<Request> requests = new List<Request>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_requests_by_user_and_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Active", active);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        requests.Add(new Request()
                        {
                            RequestID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            VolunteerID = reader.GetInt32(2),
                            RequestTypeID = reader.GetString(3),
                            RequestDescription = reader.GetString(4),
                            StartDateTime = reader.GetDateTime(5),
                            StartAddress = reader.GetString(6),
                            EndDateTime = reader.GetDateTime(7),
                            EndAddress = reader.GetString(8),
                            Active = reader.GetBoolean(9),
                            DateCreated = reader.GetDateTime(10),
                            DateModified = reader.IsDBNull(11) ? (DateTime?)null : reader.GetDateTime(11),
                            DateCancelled = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                            CreatedBy = reader.GetInt32(13),
                            ModifiedBy = reader.IsDBNull(14) ? (int?)null : reader.GetInt32(14),
                            CancellationReason = reader.IsDBNull(15) ? null : reader.GetString(15)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving requests by status.", ex);
            }
            finally
            {
                conn.Close();
            }

            return requests;
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/29/2026
        /// Summary: Retrieves all active requests from the database.
        ///          Executes the sp_select_all_active_requests stored procedure
        ///          and maps each record to a Request object.
        /// </summary>
        /// <returns>
        /// A list of active Request records. Returns an empty list if no active requests are found.
        /// </returns>
        /// <exception cref="ApplicationException">
        /// Thrown when an error occurs while retrieving active requests from the database.
        /// </exception>
        public List<Request> SelectAllActiveRequests()
        {
            List<Request> requests = new List<Request>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_active_requests"; 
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
                        requests.Add(new Request()
                        {
                            RequestID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            VolunteerID = reader.GetInt32(2),
                            RequestTypeID = reader.GetString(3),
                            RequestDescription = reader.GetString(4),
                            StartDateTime = reader.GetDateTime(5),
                            StartAddress = reader.GetString(6),
                            EndDateTime = reader.GetDateTime(7),
                            EndAddress = reader.GetString(8),
                            Active = reader.GetBoolean(9),
                            DateCreated = reader.GetDateTime(10),
                            DateModified = reader.IsDBNull(11) ? (DateTime?)null : reader.GetDateTime(11),
                            DateCancelled = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                            CreatedBy = reader.GetInt32(13),
                            ModifiedBy = reader.IsDBNull(14) ? (int?)null : reader.GetInt32(14),
                            CancellationReason = reader.IsDBNull(15) ? null : reader.GetString(15)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving all active requests.", ex);
            }
            finally
            {
                conn.Close();
            }

            return requests;
        }


        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 01/30/2026
        /// Summary: Retrieves a single request by ID from database
        /// </summary>
        /// <param name="requestId">The request ID</param>
        /// <returns>Request object or null if not found</returns>
        /// <exception cref="ApplicationException">Thrown when database operation fails</exception>
        public Request SelectRequestById(int requestId)
        {
            Request request = null;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_request_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequestID", requestId);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    request = new Request()
                    {
                        RequestID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        VolunteerID = reader.GetInt32(2),
                        RequestTypeID = reader.GetString(3),
                        RequestDescription = reader.GetString(4),
                        StartDateTime = reader.GetDateTime(5),
                        StartAddress = reader.GetString(6),
                        EndDateTime = reader.GetDateTime(7),
                        EndAddress = reader.GetString(8),
                        Active = reader.GetBoolean(9),
                        DateCreated = reader.GetDateTime(10),
                        DateModified = reader.IsDBNull(11) ? (DateTime?)null : reader.GetDateTime(11),
                        DateCancelled = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                        CreatedBy = reader.GetInt32(13),
                        ModifiedBy = reader.IsDBNull(14) ? (int?)null : reader.GetInt32(14),
                        CancellationReason = reader.IsDBNull(15) ? null : reader.GetString(15)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving request details.", ex);
            }
            finally
            {
                conn.Close();
            }

            return request;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/18/2026
        /// Summary: Inserts a new request into the in-memory data store.
        /// </summary>
        /// <param name="request">The request to be insert </param>
        /// <returns>The newly generated RequestID</returns>
        /// <exception cref="ApplicationException"></exception>
        public int InsertRequest(Request request)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_request", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserID", request.UserID);
            cmd.Parameters.AddWithValue("@VolunteerID", request.VolunteerID);
            cmd.Parameters.AddWithValue("@RequestTypeID", request.RequestTypeID);
            cmd.Parameters.AddWithValue("@RequestDescription", request.RequestDescription);
            cmd.Parameters.AddWithValue("@StartDateTime", request.StartDateTime);
            cmd.Parameters.AddWithValue("@StartAddress", request.StartAddress);
            cmd.Parameters.AddWithValue("@EndDateTime", request.EndDateTime);
            cmd.Parameters.AddWithValue("@EndAddress", request.EndAddress);
            cmd.Parameters.AddWithValue("@CreatedBy", request.CreatedBy);

            try
            {
                conn.Open();
                
                return (int)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error inserting request.", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 02/20/2026
        /// Summary: Updates an existing request in the database by executing the
        ///          stored procedure sp_update_request. Returns the number of rows
        ///          affected via the stored procedure RETURN value (0 or 1).
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 02/20/2026
        /// What Was Changed: Added documentation and improved parameter handling.
        /// </summary>
        /// <param name="request">The request containing updated values (must include RequestID).</param>
        /// <returns>Rows affected: 1 if updated successfully; otherwise 0.</returns>
        /// <exception cref="ApplicationException">Thrown when a database error occurs.</exception>
        public int UpdateRequest(Request request)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_request", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@RequestID", request.RequestID);
            cmd.Parameters.AddWithValue("@RequestTypeID", request.RequestTypeID);
            cmd.Parameters.AddWithValue("@RequestDescription", request.RequestDescription);
            cmd.Parameters.AddWithValue("@StartDateTime", request.StartDateTime);
            cmd.Parameters.AddWithValue("@StartAddress", request.StartAddress);
            cmd.Parameters.AddWithValue("@EndDateTime", request.EndDateTime);
            cmd.Parameters.AddWithValue("@EndAddress", request.EndAddress);
            cmd.Parameters.AddWithValue("@ModifiedBy", request.ModifiedBy ?? 0);

            var returnParam = cmd.Parameters.Add("@ReturnValue", SqlDbType.Int);
            returnParam.Direction = ParameterDirection.ReturnValue;

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                return (int)returnParam.Value; 
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error updating request.", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/16/2026
        /// Summary: Returns all Requests with the specified VolunteerID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/16/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Request> SelectRequestsByVolunteerID(int volunteerID)
        {
            List<Request> requests = new List<Request>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_requests_by_volunteer_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VolunteerID", volunteerID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var request = new Request()
                    {
                        RequestID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        VolunteerID = reader.GetInt32(2),
                        RequestTypeID = reader.GetString(3),
                        RequestDescription = reader.GetString(4),
                        StartDateTime = reader.GetDateTime(5),
                        StartAddress = reader.GetString(6),
                        EndDateTime = reader.GetDateTime(7),
                        EndAddress = reader.GetString(8),
                        Active = reader.GetBoolean(9),
                        DateCreated = reader.GetDateTime(10),
                        DateModified = reader.IsDBNull(11) ? null : reader.GetDateTime(11),
                        DateCancelled = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                        CreatedBy = reader.GetInt32(13),
                        ModifiedBy = reader.IsDBNull(14) ? null : reader.GetInt32(14),
                        CancellationReason = reader.IsDBNull(15) ? null : reader.GetString(15)
                    };
                    requests.Add(request);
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

            return requests;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/16/2026
        /// Summary: Retracts a Volunteer's signup by changing the VolunteerID to 0
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/16/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public int RetractVolunteerRequestSignup(int requestID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_retract_volunteer_request_signup";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequestID", requestID);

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
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns all active Open requests the given volunteer has not yet responded to.
        ///          Calls sp_select_open_requests_for_volunteer. Accepted requests are excluded
        ///          by RequestStatus; declined requests are excluded by NOT EXISTS on
        ///          VolunteerRequestResponse inside the stored procedure.
        /// </summary>
        /// <param name="volunteerID">The volunteer whose prior responses drive the exclusion</param>
        /// <returns>List of actionable open requests for that volunteer</returns>
        /// <exception cref="ApplicationException">Thrown when the database operation fails</exception>
        public List<Request> SelectOpenRequestsForVolunteer(int volunteerID)
        {
            List<Request> requests = new List<Request>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_open_requests_for_volunteer", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@VolunteerID", SqlDbType.Int).Value = volunteerID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        requests.Add(new Request()
                        {
                            RequestID           = reader.GetInt32(0),
                            UserID              = reader.GetString(1),
                            VolunteerID         = reader.GetInt32(2),
                            RequestTypeID       = reader.GetString(3),
                            RequestDescription  = reader.GetString(4),
                            StartDateTime       = reader.GetDateTime(5),
                            StartAddress        = reader.GetString(6),
                            EndDateTime         = reader.GetDateTime(7),
                            EndAddress          = reader.GetString(8),
                            Active              = reader.GetBoolean(9),
                            DateCreated         = reader.GetDateTime(10),
                            DateModified        = reader.IsDBNull(11) ? (DateTime?)null : reader.GetDateTime(11),
                            DateCancelled       = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                            CreatedBy           = reader.GetInt32(13),
                            ModifiedBy          = reader.IsDBNull(14) ? (int?)null : reader.GetInt32(14),
                            CancellationReason  = reader.IsDBNull(15) ? null : reader.GetString(15),
                            RequestStatus       = reader.GetString(16)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving open requests for volunteer.", ex);
            }
            finally
            {
                conn.Close();
            }

            return requests;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/12/2026
        /// Summary: Gets a list of active Requests and puts them in as RequestVMs for use in views.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/12/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<RequestVM> SelectListOfActiveRequests()
        {
            List<RequestVM> requests = new List<RequestVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_active_requests";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var request = new RequestVM()
                    {
                        RequestID = reader.GetInt32(0),
                        FullName = reader.GetString(1) + " " + reader.GetString(2),
                        UserID = reader.GetString(3),
                        RequestTypeID = reader.GetString(4),
                        RequestDescription = reader.GetString(5),
                        StartAddress = reader.GetString(7),
                        StartDateTime = reader.GetDateTime(6),
                        EndAddress = reader.GetString(9),
                        EndDateTime = reader.GetDateTime(8),
                        Active = reader.GetBoolean(10),
                    };
                    requests.Add(request);
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("There was an issue getting all the requests, " + ex);
            }
            finally
            {
                conn.Close();
            }

            return requests;

        }
    }
}
