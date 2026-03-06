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
    /// Creator: Cooper Wilson
    /// Created: 03/05/2026
    /// Summary: Data Accessor class for retrieving donation request data
    ///          from a mssql database
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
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
                            DonationRequestLineID = reader.GetInt32(0),
                            ItemID = reader.GetString(1),
                            Quantity = reader.GetInt32(2),
                            Perishable = reader.GetBoolean(3),
                            Status = reader.GetString(4),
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

            return requestLines;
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
        private PickupDeliveryDetail SelectPickupDeliveryDetail(int pickupDeliveryDetailID)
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
            catch (Exception ex)
            {

                throw ex;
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
                        request.RequestID = reader.GetInt32(0);
                        request.UserID = reader.GetString(1);
                        request.StreetAddress = reader.GetString(2);
                        request.City = reader.GetString(3);
                        request.State = reader.GetString(4);
                        request.ZipCode = reader.GetString(5);
                        request.Status = reader.GetString(6);
                        request.DeliveryDetail = SelectPickupDeliveryDetail(reader.GetInt32(7));
                        request.RequestDate = reader.GetDateTime(8);
                        request.Active = reader.GetBoolean(9);
                        request.RequestLines = SelectDonationRequestLines(reader.GetInt32(0));
                        requests.Add(request);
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

            return requests;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Selects a donation request by its id including
        ///          the donation request lines and pickup delivery details
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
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
                        request.RequestID = reader.GetInt32(0);
                        request.UserID = reader.GetString(1);
                        request.StreetAddress = reader.GetString(2);
                        request.City = reader.GetString(3);
                        request.State = reader.GetString(4);
                        request.ZipCode = reader.GetString(5);
                        request.Status = reader.GetString(6);
                        request.DeliveryDetail = SelectPickupDeliveryDetail(reader.GetInt32(7));
                        request.RequestDate = reader.GetDateTime(8);
                        request.Active = reader.GetBoolean(9);
                        request.RequestLines = SelectDonationRequestLines(reader.GetInt32(0));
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

            return request;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Deactivates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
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
    }
}
