using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/26/2026
    /// Summary: The data access class for donation request and donation request
    ///          line database operations.
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/04/2026
    /// What Was Changed: Added methods for deactivating and viewing donation requests
    /// Last Updated By: Edward McKeown
    ///   Last Updated:    04/05/2026
    ///   What Was Changed: Added InsertPickupDeliveryDetail for UC-GRP-39 fix.
    ///                     The WPF form now calls this first to create a
    ///                     PickupDeliveryDetail record, then passes the returned
    ///                     ID to InsertDonationRequest.
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added conn.close, removed throw ex to preserve stack trace
    /// </summary>

    public class DonationRequestAccessor : IDonationRequestAccessor
    {
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: A helper method that selects all donation request 
        ///          lines associated with a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private List<DonationRequestLine> SelectDonationRequestLines(int donationRequestID)
        {
            List<DonationRequestLine> requestLines = new List<DonationRequestLine>();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_donation_request_lines";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("DonationRequestID", donationRequestID);
			
			try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        requestLines.Add(new DonationRequestLine
                        {
                            DonationRequestID = reader.GetInt32(0),
                            ItemID = reader.GetString(1),
                            Quantity = reader.GetInt32(2),
                            Perishable = reader.GetBoolean(3),
                            StatusID = reader.GetString(4),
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
			
			return requestLines;
        }

        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Calls sp_insert_donation_request to insert a new donation
        ///          request header row and returns the new DonationRequestID.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Insert a new donation request header, including new fields,
        ///                   and insert new Parameters.
        /// </summary>
        public int InsertDonationRequest(string userID, string streetAddress, string city,
        string state, string zipCode, string statusID, int pickupDeliveryDetailsID,
        bool isActive)
        {
            int newDonationRequestID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_donation_request", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StreetAddress", SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@City", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@State", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ZipCode", SqlDbType.NVarChar, 10);
            cmd.Parameters.Add("@StatusID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@PickupDeliveryDetailsID", SqlDbType.Int);
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit);

            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@StreetAddress"].Value = streetAddress;
            cmd.Parameters["@City"].Value = city;
            cmd.Parameters["@State"].Value = state;
            cmd.Parameters["@ZipCode"].Value = zipCode;
            cmd.Parameters["@StatusID"].Value = statusID;
            cmd.Parameters["@PickupDeliveryDetailsID"].Value = pickupDeliveryDetailsID;
            cmd.Parameters["@IsActive"].Value = isActive;

            try
            {
                conn.Open();

                newDonationRequestID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
			
			return newDonationRequestID;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: A helper method that selects pickup delivery detail data
        ///          tied to a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public PickupDeliveryDetail SelectPickupDeliveryDetail(int pickupDeliveryDetailID)
        {
            PickupDeliveryDetail detail = new PickupDeliveryDetail();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_donationrequests_pickupdeliverydetail";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("PickupDeliveryDetailID", pickupDeliveryDetailID);

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        detail.PickupDeliveryDetailID = reader.GetInt32(0);
                        detail.UserID = reader.GetString(1);
                        detail.Status = reader.GetString(2);
                        detail.StreetAddress = reader.GetString(3);
                        detail.City = reader.GetString(4);
                        detail.State = reader.GetString(5);
                        detail.ZipCode = reader.GetString(6);
                        detail.SpecialInstruction = reader.GetString(7);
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

            return detail;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Selects all of a users donation requests including
        ///          the donation request lines and pickup delivery details
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> SelectUserDonationRequests(string userID)
        {
            List<DonationRequest> requests = new List<DonationRequest>();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_user_donation_requests";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("UserID", userID);

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DonationRequest request = new DonationRequest();
                        request.DonationRequestID = reader.GetInt32(0);
                        request.UserID = reader.GetString(1);
                        request.StreetAddress = reader.GetString(2);
                        request.City = reader.GetString(3);
                        request.State = reader.GetString(4);
                        request.ZipCode = reader.GetString(5);
                        request.StatusID = reader.GetString(6);
                        request.PickupDeliveryDetailsID = reader.GetInt32(7);
                        request.RequestDate = reader.GetDateTime(8);
                        request.IsActive = reader.GetBoolean(9);
                        request.RequestLines = SelectDonationRequestLines(reader.GetInt32(0));
                        requests.Add(request);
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

            return requests;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Selects a donation request by its id including
        ///          the donation request lines and pickup delivery details
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Overwrote Yahya change to the method as it broke
        ///                   the principla Open to addition closed to modification
        /// </summary>
        public DonationRequest SelectDonationRequestByID(int donationRequestID)
        {
            DonationRequest request = new DonationRequest();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_donation_request_by_donationrequestid";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("DonationRequestID", donationRequestID);

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        request.DonationRequestID = reader.GetInt32(0);
                        request.UserID = reader.GetString(1);
                        request.StreetAddress = reader.GetString(2);
                        request.City = reader.GetString(3);
                        request.State = reader.GetString(4);
                        request.ZipCode = reader.GetString(5);
                        request.StatusID = reader.GetString(6);
                        request.PickupDeliveryDetailsID = reader.GetInt32(7);
                        request.RequestDate = reader.GetDateTime(8);
                        request.IsActive = reader.GetBoolean(9);
                        request.RequestLines = SelectDonationRequestLines(reader.GetInt32(0));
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

            return request;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Deactivates a donation request
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/23/20206
        /// What Was Changed: Added conn.close at the end
        /// </summary>
        public int DeactivateDonationRequestByID(int donationRequestID)
		{
            int rows = 0;

            var conn = DBConnection.GetConnection();

            var cmd = new SqlCommand("sp_deactivate_donation_request_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("DonationRequestID", donationRequestID);
			
			try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error deactivating donation request.", ex);
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Calls sp_insert_donation_request_line to insert a single
        ///          line item into the DonationRequestLine table.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertDonationRequestLine(int donationRequestID, string itemID, int quantity,
            bool perishable, string statusID)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();

            var cmd = new SqlCommand("sp_insert_donation_request_line", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationRequestID", SqlDbType.Int);
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@Quantity", SqlDbType.Int);
            cmd.Parameters.Add("@Perishable", SqlDbType.Bit);
            cmd.Parameters.Add("@StatusID", SqlDbType.NVarChar, 50);

            cmd.Parameters["@DonationRequestID"].Value = donationRequestID;
            cmd.Parameters["@ItemID"].Value = itemID;
            cmd.Parameters["@Quantity"].Value = quantity;
            cmd.Parameters["@Perishable"].Value = perishable;
            cmd.Parameters["@StatusID"].Value = statusID;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Calls sp_select_donation_requests_by_user and maps each
        ///          result row to a DonationRequest object.
        /// Last Updated By: Former Team Member
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// What Was Changed: Insert new fields to be added to donationRequests.
        /// </summary>
        public List<DonationRequest> GetDonationRequestsByUser(string userID)
        {
            var donationRequests = new List<DonationRequest>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_donation_requests_by_user", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    donationRequests.Add(new DonationRequest()
                    {
                        DonationRequestID = reader.GetInt32(reader.GetOrdinal("DonationRequestID")),
                        UserID = reader.GetString(reader.GetOrdinal("UserID")),
                        StreetAddress = reader.GetString(reader.GetOrdinal("StreetAddress")),
                        City = reader.GetString(reader.GetOrdinal("City")),
                        State = reader.GetString(reader.GetOrdinal("State")),
                        ZipCode = reader.GetString(reader.GetOrdinal("ZipCode")),
                        StatusID = reader.GetString(reader.GetOrdinal("StatusID")),
                        PickupDeliveryDetailsID = reader.GetInt32(reader.GetOrdinal("PickupDeliveryDetailsID")),
                        RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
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

            return donationRequests;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/26/2026
        /// Summary: Calls sp_select_donation_request_lines_by_request_id and
        ///          maps each result row to a DonationRequestLine object.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequestLine> GetDonationRequestLinesByRequestID(int donationRequestID)
        {
            var lines = new List<DonationRequestLine>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_donation_request_lines_by_request_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationRequestID", SqlDbType.Int);
            cmd.Parameters["@DonationRequestID"].Value = donationRequestID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lines.Add(new DonationRequestLine()
                    {
                        DonationRequestID = reader.GetInt32(reader.GetOrdinal("DonationRequestID")),
                        ItemID = reader.GetString(reader.GetOrdinal("ItemID")),
                        Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                        Perishable = reader.GetBoolean(reader.GetOrdinal("Perishable")),
                        StatusID = reader.GetString(reader.GetOrdinal("StatusID"))
                    });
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

            return lines;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method retrieves all Donation requests from the database 
        ///          using the sp_select_all_DonationRequests stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/04/2026
        /// Changes: SelectAllDonationRequests Initial creation.
        /// </summary>
        public List<DonationRequest> SelectAllDonationRequests()
        {
            List<DonationRequest> donationRequests = new List<DonationRequest>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_DonationRequests";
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
                        donationRequests.Add(new DonationRequest()
                        {
                            DonationRequestID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            StreetAddress = reader.GetString(2),
                            City = reader.GetString(3),
                            State = reader.GetString(4),
                            ZipCode = reader.GetString(5),
                            StatusID = reader.GetString(6),
                            PickupDeliveryDetailsID = reader.GetInt32(7),
                            RequestDate = reader.GetDateTime(8),
                            IsActive = reader.GetBoolean(9)
                        });
                    }
                }
                reader.Close();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return donationRequests;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateDonationRequest(DonationRequest updatedDonationRequest, DonationRequest oldDonationRequest)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_request";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DonationRequestID", oldDonationRequest.DonationRequestID);
            cmd.Parameters.AddWithValue("@NewStreetAddress", updatedDonationRequest.StreetAddress);
            cmd.Parameters.AddWithValue("@NewCity", updatedDonationRequest.City);
            cmd.Parameters.AddWithValue("@NewState", updatedDonationRequest.State);
            cmd.Parameters.AddWithValue("@NewZipCode", updatedDonationRequest.ZipCode);
            cmd.Parameters.AddWithValue("@NewStatusID", updatedDonationRequest.StatusID);
            cmd.Parameters.AddWithValue("@NewRequestDate", updatedDonationRequest.RequestDate);


            cmd.Parameters.AddWithValue("@OldStreetAddress", oldDonationRequest.StreetAddress);
            cmd.Parameters.AddWithValue("@OldCity", oldDonationRequest.City);
            cmd.Parameters.AddWithValue("@OldState", oldDonationRequest.State);
            cmd.Parameters.AddWithValue("@OldZipCode", oldDonationRequest.ZipCode);
            cmd.Parameters.AddWithValue("@OldStatusID", oldDonationRequest.StatusID);
            cmd.Parameters.AddWithValue("@OldRequestDate", oldDonationRequest.RequestDate);


            // We need to open a connection, execute a command
            // and capture the results in a try block
            try
            {
                // Open a connection
                conn.Open();

                // Execute the command and capture the results
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Deletes a donation request line by its id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeleteDonationRequestLine(int donationRequestLineID)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_donation_request_line";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DonationRequestLineID", donationRequestLineID);


            // We need to open a connection, execute a command
            // and capture the results in a try block
            try
            {
                // Open a connection
                conn.Open();

                // Execute the command and capture the results
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/26/2026
        /// Summary: Updates a pickup delivery detail
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdatePickupDeliveryDetail(PickupDeliveryDetail updatedDetail, PickupDeliveryDetail oldDetail)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_pickup_delivery_detail";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PickupDeliveryDetailID", oldDetail.PickupDeliveryDetailID);
            cmd.Parameters.AddWithValue("@NewStatusID", updatedDetail.Status);
            cmd.Parameters.AddWithValue("@NewStreetAddress", updatedDetail.StreetAddress);
            cmd.Parameters.AddWithValue("@NewCity", updatedDetail.City);
            cmd.Parameters.AddWithValue("@NewState", updatedDetail.State);
            cmd.Parameters.AddWithValue("@NewZipCode", updatedDetail.ZipCode);

            cmd.Parameters.AddWithValue("@OldStatusID", oldDetail.Status);
            cmd.Parameters.AddWithValue("@OldStreetAddress", oldDetail.StreetAddress);
            cmd.Parameters.AddWithValue("@OldCity", oldDetail.City);
            cmd.Parameters.AddWithValue("@OldState", oldDetail.State);
            cmd.Parameters.AddWithValue("@OldZipCode", oldDetail.ZipCode);

            // We need to open a connection, execute a command
            // and capture the results in a try block
            try
            {
                // Open a connection
                conn.Open();

                // Execute the command and capture the results
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Retrieves all active donation requests that have expired based on days threshold
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        public List<ExpiredDonationRequestVM> SelectExpiredDonationRequests(int daysThreshold = 30)
        {
            List<ExpiredDonationRequestVM> expiredRequests = new List<ExpiredDonationRequestVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_expired_donation_requests";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DaysThreshold", daysThreshold);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        expiredRequests.Add(new ExpiredDonationRequestVM
                        {
                            DonationRequestID = reader.GetInt32(reader.GetOrdinal("DonationRequestID")),
                            UserID = reader.GetString(reader.GetOrdinal("UserID")),
                            Email = reader.GetString(reader.GetOrdinal("Email")),
                            GivenName = reader.GetString(reader.GetOrdinal("GivenName")),
                            FamilyName = reader.GetString(reader.GetOrdinal("FamilyName")),
                            StreetAddress = reader.GetString(reader.GetOrdinal("StreetAddress")),
                            City = reader.GetString(reader.GetOrdinal("City")),
                            State = reader.GetString(reader.GetOrdinal("State")),
                            ZipCode = reader.GetString(reader.GetOrdinal("ZipCode")),
                            StatusID = reader.GetString(reader.GetOrdinal("StatusID")),
                            PickupDeliveryDetailsID = reader.GetInt32(reader.GetOrdinal("PickupDeliveryDetailsID")),
                            RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate")),
                            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            ItemsSummary = reader.IsDBNull(reader.GetOrdinal("ItemsSummary")) 
                                ? "" 
                                : reader.GetString(reader.GetOrdinal("ItemsSummary"))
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

            return expiredRequests;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Updates a donation request status to Expired
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        public int UpdateDonationRequestToExpired(int donationRequestID)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_request_to_expired";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DonationRequestID", donationRequestID);

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rows;
        }
		
		/// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Calls sp_insert_pickup_delivery_detail to insert a new
        ///          PickupDeliveryDetail record and returns the
        ///          auto-generated PickupDeliveryDetailID.
        ///          Must be called before InsertDonationRequest so the
        ///          caller has a valid FK value to pass in.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertPickupDeliveryDetail(string userID, string streetAddress,
            string city, string state, string zipCode, string specialInstruction)
        {
            int newDetailID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_pickup_delivery_detail", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StatusID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StreetAddress", SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@City", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@State", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ZipCode", SqlDbType.NVarChar, 10);
            cmd.Parameters.Add("@SpecialInstruction", SqlDbType.NVarChar, 500);

            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@StatusID"].Value = "Pending";
            cmd.Parameters["@StreetAddress"].Value = streetAddress;
            cmd.Parameters["@City"].Value = city;
            cmd.Parameters["@State"].Value = state;
            cmd.Parameters["@ZipCode"].Value = zipCode;
            cmd.Parameters["@SpecialInstruction"].Value =
                string.IsNullOrWhiteSpace(specialInstruction) ? "" : specialInstruction;

            try
            {
                conn.Open();
                newDetailID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return newDetailID;
        }

    }
}

