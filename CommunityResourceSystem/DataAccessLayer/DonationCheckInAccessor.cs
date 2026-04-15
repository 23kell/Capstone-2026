using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: Data accessor for DonationCheckIn operations
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationCheckInAccessor : IDonationCheckInAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Insert a new DonationCheckIn record
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertDonationCheckIn(string donationCheckInID, string donationID, string receivingUserID,
            string itemID, int itemQuantity, string classification, decimal? temperature,
            string storageStatus, string storageLocation, string notes)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_donation_checkin", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@DonationID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ReceivingUserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@ItemQuantity", SqlDbType.Int);
            cmd.Parameters.Add("@Classification", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Temperature", SqlDbType.Decimal);
            cmd.Parameters.Add("@StorageStatus", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StorageLocation", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500);

            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;
            cmd.Parameters["@DonationID"].Value = donationID;
            cmd.Parameters["@ReceivingUserID"].Value = receivingUserID;
            cmd.Parameters["@ItemID"].Value = (object)itemID ?? DBNull.Value;
            cmd.Parameters["@ItemQuantity"].Value = itemQuantity;
            cmd.Parameters["@Classification"].Value = (object)classification ?? DBNull.Value;
            cmd.Parameters["@Temperature"].Value = (object)temperature ?? DBNull.Value;
            cmd.Parameters["@StorageStatus"].Value = storageStatus;
            cmd.Parameters["@StorageLocation"].Value = (object)storageLocation ?? DBNull.Value;
            cmd.Parameters["@Notes"].Value = (object)notes ?? DBNull.Value;

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting donation check-in: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Select a DonationCheckIn record by ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationCheckIn SelectDonationCheckInByID(string donationCheckInID)
        {
            DonationCheckIn checkIn = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_donation_checkin_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    checkIn = new DonationCheckIn()
                    {
                        DonationCheckInID = reader.GetString(0),
                        DonationID = reader.GetString(1),
                        ReceivingUserID = reader.GetString(2),
                        ItemID = reader.IsDBNull(3) ? null : reader.GetString(3),
                        ItemQuantity = reader.GetInt32(4),
                        Classification = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Temperature = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        StorageStatus = reader.GetString(7),
                        StorageLocation = reader.IsDBNull(8) ? null : reader.GetString(8),
                        CheckInDate = reader.GetDateTime(9),
                        Notes = reader.IsDBNull(10) ? null : reader.GetString(10)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error selecting donation check-in: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return checkIn;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Select all DonationCheckIn records
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationCheckIn> SelectAllDonationCheckIns()
        {
            List<DonationCheckIn> checkIns = new List<DonationCheckIn>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_donation_checkins", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DonationCheckIn checkIn = new DonationCheckIn()
                    {
                        DonationCheckInID = reader.GetString(0),
                        DonationID = reader.GetString(1),
                        ReceivingUserID = reader.GetString(2),
                        ItemID = reader.IsDBNull(3) ? null : reader.GetString(3),
                        ItemQuantity = reader.GetInt32(4),
                        Classification = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Temperature = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        StorageStatus = reader.GetString(7),
                        StorageLocation = reader.IsDBNull(8) ? null : reader.GetString(8),
                        CheckInDate = reader.GetDateTime(9),
                        Notes = reader.IsDBNull(10) ? null : reader.GetString(10)
                    };
                    checkIns.Add(checkIn);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error selecting all donation check-ins: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return checkIns;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Select DonationCheckIn records by Donation ID
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationCheckIn> SelectDonationCheckInsByDonationID(string donationID)
        {
            List<DonationCheckIn> checkIns = new List<DonationCheckIn>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_donation_checkins_by_donation_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DonationCheckIn checkIn = new DonationCheckIn()
                    {
                        DonationCheckInID = reader.GetString(0),
                        DonationID = reader.GetString(1),
                        ReceivingUserID = reader.GetString(2),
                        ItemID = reader.IsDBNull(3) ? null : reader.GetString(3),
                        ItemQuantity = reader.GetInt32(4),
                        Classification = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Temperature = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        StorageStatus = reader.GetString(7),
                        StorageLocation = reader.IsDBNull(8) ? null : reader.GetString(8),
                        CheckInDate = reader.GetDateTime(9),
                        Notes = reader.IsDBNull(10) ? null : reader.GetString(10)
                    };
                    checkIns.Add(checkIn);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error selecting donation check-ins by donation ID: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return checkIns;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Update a DonationCheckIn record (for error fixing)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateDonationCheckIn(string donationCheckInID, string oldItemID, int oldItemQuantity,
            string oldClassification, decimal? oldTemperature, string oldStorageStatus,
            string oldStorageLocation, string oldNotes, string newItemID, int newItemQuantity,
            string newClassification, decimal? newTemperature, string newStorageStatus,
            string newStorageLocation, string newNotes)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_donation_checkin", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@OldItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@OldItemQuantity", SqlDbType.Int);
            cmd.Parameters.Add("@OldClassification", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@OldTemperature", SqlDbType.Decimal);
            cmd.Parameters.Add("@OldStorageStatus", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@OldStorageLocation", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@OldNotes", SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@NewItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@NewItemQuantity", SqlDbType.Int);
            cmd.Parameters.Add("@NewClassification", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@NewTemperature", SqlDbType.Decimal);
            cmd.Parameters.Add("@NewStorageStatus", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@NewStorageLocation", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@NewNotes", SqlDbType.NVarChar, 500);

            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;
            cmd.Parameters["@OldItemID"].Value = (object)oldItemID ?? DBNull.Value;
            cmd.Parameters["@OldItemQuantity"].Value = oldItemQuantity;
            cmd.Parameters["@OldClassification"].Value = (object)oldClassification ?? DBNull.Value;
            cmd.Parameters["@OldTemperature"].Value = (object)oldTemperature ?? DBNull.Value;
            cmd.Parameters["@OldStorageStatus"].Value = oldStorageStatus;
            cmd.Parameters["@OldStorageLocation"].Value = (object)oldStorageLocation ?? DBNull.Value;
            cmd.Parameters["@OldNotes"].Value = (object)oldNotes ?? DBNull.Value;
            cmd.Parameters["@NewItemID"].Value = (object)newItemID ?? DBNull.Value;
            cmd.Parameters["@NewItemQuantity"].Value = newItemQuantity;
            cmd.Parameters["@NewClassification"].Value = (object)newClassification ?? DBNull.Value;
            cmd.Parameters["@NewTemperature"].Value = (object)newTemperature ?? DBNull.Value;
            cmd.Parameters["@NewStorageStatus"].Value = newStorageStatus;
            cmd.Parameters["@NewStorageLocation"].Value = (object)newStorageLocation ?? DBNull.Value;
            cmd.Parameters["@NewNotes"].Value = (object)newNotes ?? DBNull.Value;

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating donation check-in: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Soft delete a DonationCheckIn record (deactivate)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int SoftDeleteDonationCheckIn(string donationCheckInID)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_soft_delete_donation_checkin", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error soft deleting donation check-in: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Update storage status for a check-in
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateDonationCheckInStatus(string donationCheckInID, string storageStatus)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_donation_checkin_status", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StorageStatus", SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;
            cmd.Parameters["@StorageStatus"].Value = storageStatus;

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating donation check-in status: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Log temperature for a check-in
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int LogCheckInTemperature(string donationCheckInID, string userID, decimal temperature, decimal correctTemperature)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_log_checkin_temperature", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Temperature", SqlDbType.Decimal);
            cmd.Parameters.Add("@CorrectTemperature", SqlDbType.Decimal);

            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@Temperature"].Value = temperature;
            cmd.Parameters["@CorrectTemperature"].Value = correctTemperature;

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error logging temperature: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Add check-in item to inventory
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddCheckInToInventory(string donationCheckInID, string itemID, int itemQuantity, int? itemLocationID, string classification)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_add_checkin_to_inventory", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@ItemQuantity", SqlDbType.Int);
            cmd.Parameters.Add("@ItemLocationID", SqlDbType.Int);
            cmd.Parameters.Add("@Classification", SqlDbType.NVarChar, 50);

            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;
            cmd.Parameters["@ItemID"].Value = itemID;
            cmd.Parameters["@ItemQuantity"].Value = itemQuantity;
            cmd.Parameters["@ItemLocationID"].Value = (object)itemLocationID ?? DBNull.Value;
            cmd.Parameters["@Classification"].Value = (object)classification ?? DBNull.Value;

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding to inventory: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/10/2026
        /// Summary: Complete donation check-in (temp log + status update + inventory add)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool CompleteDonationCheckIn(string donationCheckInID, string userID, decimal temperature,
            decimal correctTemperature, string storageStatus, int? itemLocationID)
        {
            bool result = false;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_complete_donation_checkin", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationCheckInID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Temperature", SqlDbType.Decimal);
            cmd.Parameters.Add("@CorrectTemperature", SqlDbType.Decimal);
            cmd.Parameters.Add("@StorageStatus", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ItemLocationID", SqlDbType.Int);

            cmd.Parameters["@DonationCheckInID"].Value = donationCheckInID;
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@Temperature"].Value = temperature;
            cmd.Parameters["@CorrectTemperature"].Value = correctTemperature;
            cmd.Parameters["@StorageStatus"].Value = storageStatus;
            cmd.Parameters["@ItemLocationID"].Value = (object)itemLocationID ?? DBNull.Value;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                {
                    result = reader.GetInt32(0) == 1;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error completing donation check-in: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
            return result;
        }
    }
}