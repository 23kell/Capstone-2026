using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/26/2026
    /// Summary: This class provides database access functionality for Shipment
    ///          operations using stored procedures.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 02/26/2026
    /// What Changed: Initial Creation.
    /// </summary>
    public class ShipmentAccessor : IShipmentAccessor
    {
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method creates a new Shipment by executing 
        ///          sp_insert_shipment stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/26/2026
        /// What Changed: Initial Creation.
        /// </summary>
        public int InsertShipment(Shipment shipment)
        {
            int newShipmentId = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_shipment";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@DonationRequestID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@ShipperID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@Instructions", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@IsActive", System.Data.SqlDbType.Bit);
            cmd.Parameters.Add("@SendOutTime", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@ReceivedTime", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@LastRecordedTemp", System.Data.SqlDbType.Decimal).Precision = 3; // decimal(3,1)

            cmd.Parameters["@UserID"].Value = shipment.UserID;
            cmd.Parameters["@DonationRequestID"].Value = shipment.DonationRequestID;
            cmd.Parameters["@ShipperID"].Value = shipment.ShipperID ?? (object)DBNull.Value;
            cmd.Parameters["@Instructions"].Value = shipment.Instructions ?? (object)DBNull.Value;
            cmd.Parameters["@IsActive"].Value = shipment.IsActive;
            cmd.Parameters["@SendOutTime"].Value = shipment.SendOutTime ?? (object)DBNull.Value;
            cmd.Parameters["@ReceivedTime"].Value = shipment.ReceivedTime ?? (object)DBNull.Value;
            cmd.Parameters["@LastRecordedTemp"].Value = shipment.LastRecordedTemp ?? (object)DBNull.Value;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    newShipmentId = Convert.ToInt32(result);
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
            return newShipmentId;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method updates current shipment record with a new data by executing 
        ///          sp_update_shipment stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/26/2026
        /// What Changed: Initial Creation.
        /// </summary>
        public int UpdateShipment(Shipment newShipment, Shipment oldShipment)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_shipment";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;


            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@OldUserID", System.Data.SqlDbType.NVarChar, 50);

            cmd.Parameters.Add("@DonationRequestID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@OldDonationRequestID", System.Data.SqlDbType.Int);

            cmd.Parameters.Add("@ShipperID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@OldShipperID", System.Data.SqlDbType.Int);

            cmd.Parameters.Add("@Instructions", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@OldInstructions", System.Data.SqlDbType.NVarChar, 500);

            cmd.Parameters.Add("@IsActive", System.Data.SqlDbType.Bit);
            cmd.Parameters.Add("@OldIsActive", System.Data.SqlDbType.Bit);

            cmd.Parameters.Add("@SendOutTime", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@OldSendOutTime", System.Data.SqlDbType.DateTime);

            cmd.Parameters.Add("@ReceivedTime", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@OldReceivedTime", System.Data.SqlDbType.DateTime);

            cmd.Parameters.Add("@LastRecordedTemp", System.Data.SqlDbType.Decimal).Precision = 3;
            cmd.Parameters.Add("@OldLastRecordedTemp", System.Data.SqlDbType.Decimal).Precision = 3;


            cmd.Parameters["@UserID"].Value = newShipment.UserID;
            cmd.Parameters["@OldUserID"].Value = oldShipment.UserID;

            cmd.Parameters["@DonationRequestID"].Value = newShipment.DonationRequestID;
            cmd.Parameters["@OldDonationRequestID"].Value = oldShipment.DonationRequestID;

            cmd.Parameters["@ShipperID"].Value = newShipment.ShipperID ?? (object)DBNull.Value;
            cmd.Parameters["@OldShipperID"].Value = oldShipment.ShipperID ?? (object)DBNull.Value;

            cmd.Parameters["@Instructions"].Value = newShipment.Instructions ?? (object)DBNull.Value;
            cmd.Parameters["@OldInstructions"].Value = oldShipment.Instructions ?? (object)DBNull.Value;

            cmd.Parameters["@IsActive"].Value = newShipment.IsActive;
            cmd.Parameters["@OldIsActive"].Value = oldShipment.IsActive;

            cmd.Parameters["@SendOutTime"].Value = newShipment.SendOutTime ?? (object)DBNull.Value;
            cmd.Parameters["@OldSendOutTime"].Value = oldShipment.SendOutTime ?? (object)DBNull.Value;

            cmd.Parameters["@ReceivedTime"].Value = newShipment.ReceivedTime ?? (object)DBNull.Value;
            cmd.Parameters["@OldReceivedTime"].Value = oldShipment.ReceivedTime ?? (object)DBNull.Value;

            cmd.Parameters["@LastRecordedTemp"].Value = newShipment.LastRecordedTemp ?? (object)DBNull.Value;
            cmd.Parameters["@OldLastRecordedTemp"].Value = oldShipment.LastRecordedTemp ?? (object)DBNull.Value;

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
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method retrieves all shipments data from the database
        ///          using the sp_select_all_shipment stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/26/2026
        /// What Changed: Initial Creation.
        /// </summary>
        public List<ShipmentVM> SelectAllShipments()
        {
            List<ShipmentVM> shipments = new List<ShipmentVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_shipment";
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
                        shipments.Add(new ShipmentVM
                        {
                            ShipmentID = reader.GetInt32(0),
                            UserID = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                            RequesterFullName = reader.IsDBNull(2) ? null : reader.GetString(2),
                            DonationRequestID = reader.GetInt32(3),
                            RequestStreetAddress = reader.IsDBNull(4) ? null : reader.GetString(4),
                            RequestCity = reader.IsDBNull(5) ? null : reader.GetString(5),
                            RequestState = reader.IsDBNull(6) ? null : reader.GetString(6),
                            RequestZipCode = reader.IsDBNull(7) ? null : reader.GetString(7),
                            ShipperID = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                            ShipperName = reader.IsDBNull(9) ? null : reader.GetString(9),
                            Instructions = reader.IsDBNull(10) ? null : reader.GetString(10),
                            IsActive = reader.GetBoolean(11),
                            SendOutTime = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                            ReceivedTime = reader.IsDBNull(13) ? (DateTime?)null : reader.GetDateTime(13),
                            LastRecordedTemp = reader.IsDBNull(14) ? (decimal?)null : reader.GetDecimal(14)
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
            return shipments;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method retrieves only active shipments data from the database
        ///          using the sp_select_active_shipment stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/26/2026
        /// What Changed: Initial Creation.
        /// </summary>
        public List<ShipmentVM> SelectActiveShipments(bool isActive = true)
        {
            List<ShipmentVM> shipments = new List<ShipmentVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_active_shipment";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@IsActive", System.Data.SqlDbType.Bit);
            cmd.Parameters["@IsActive"].Value = isActive;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        shipments.Add(new ShipmentVM
                        {
                            ShipmentID = reader.GetInt32(0),
                            UserID = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                            RequesterFullName = reader.IsDBNull(2) ? null : reader.GetString(2),
                            DonationRequestID = reader.GetInt32(3),
                            RequestStreetAddress = reader.IsDBNull(4) ? null : reader.GetString(4),
                            RequestCity = reader.IsDBNull(5) ? null : reader.GetString(5),
                            RequestState = reader.IsDBNull(6) ? null : reader.GetString(6),
                            RequestZipCode = reader.IsDBNull(7) ? null : reader.GetString(7),
                            ShipperID = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                            ShipperName = reader.IsDBNull(9) ? null : reader.GetString(9),
                            Instructions = reader.IsDBNull(10) ? null : reader.GetString(10),
                            IsActive = reader.GetBoolean(11),
                            SendOutTime = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                            ReceivedTime = reader.IsDBNull(13) ? (DateTime?)null : reader.GetDateTime(13),
                            LastRecordedTemp = reader.IsDBNull(14) ? (decimal?)null : reader.GetDecimal(14)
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
            return shipments;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method deactivate an active shipment from the database
        ///          using the sp_deactivate_shipment stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/26/2026
        /// What Changed: Initial Creation.
        /// </summary>
        public int DeactivateShipment(int shipmentId)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_shipment";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ShipmentID", System.Data.SqlDbType.Int);
            cmd.Parameters["@ShipmentID"].Value = shipmentId;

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
        /// Creator: Mohmed Ahmed
        /// Created: 02/26/2026
        /// Summary: This method reactivate deactivated shipment from the database
        ///          using the sp_activate_shipment stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 02/26/2026
        /// What Changed: Initial Creation.
        /// </summary>
        public int ActivateShipment(int shipmentId)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_activate_shipment";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ShipmentID", System.Data.SqlDbType.Int);
            cmd.Parameters["@ShipmentID"].Value = shipmentId;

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