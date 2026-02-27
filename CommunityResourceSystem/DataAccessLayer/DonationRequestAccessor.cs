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
    /// Creator: Ethan Thompson
    /// Created: 02/26/2026
    /// Summary: The data access class for donation request and donation request
    ///          line database operations.
    /// Last Updated By: Ethan Thompson
    /// Last Updated: 02/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestAccessor : IDonationRequestAccessor
    {
        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Calls sp_insert_donation_request to insert a new donation
        ///          request header row and returns the new DonationRequestID.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertDonationRequest(string userID, string statusID, int pickupDeliveryDetailsID)
        {
            int newDonationRequestID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_donation_request", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StatusID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@PickupDeliveryDetailsID", SqlDbType.Int);

            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@StatusID"].Value = statusID;
            cmd.Parameters["@PickupDeliveryDetailsID"].Value = pickupDeliveryDetailsID;

            try
            {
                conn.Open();
                newDonationRequestID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return newDonationRequestID;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Calls sp_insert_donation_request_line to insert a single
        ///          line item into the DonationRequestLine table.
        /// Last Updated By: Ethan Thompson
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
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Calls sp_select_donation_requests_by_user and maps each
        ///          result row to a DonationRequest object.
        /// Last Updated By: Ethan Thompson
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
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
                        StatusID = reader.GetString(reader.GetOrdinal("StatusID")),
                        PickupDeliveryDetailsID = reader.GetInt32(reader.GetOrdinal("PickupDeliveryDetailsID")),
                        RequestDate = reader.GetDateTime(reader.GetOrdinal("RequestDate"))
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

            return donationRequests;
        }

        /// <summary>
        /// Creator: Ethan Thompson
        /// Created: 02/26/2026
        /// Summary: Calls sp_select_donation_request_lines_by_request_id and
        ///          maps each result row to a DonationRequestLine object.
        /// Last Updated By: Ethan Thompson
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
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return lines;
        }
    }
}