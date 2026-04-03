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
    public class ReceivingRecordAccessor : IReceivingRecordAccessor
    {
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for inserting receiving records
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        public int InsertReceivingRecord(int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_receivingrecord", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@PerishableBatchID", SqlDbType.Int);
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@DonorID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ReceivingUserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@DateReceived", SqlDbType.Date);
            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50);

            cmd.Parameters["@PerishableBatchID"].Value = (object)perishableBatchID ?? DBNull.Value;
            cmd.Parameters["@ItemID"].Value = (object)itemID ?? DBNull.Value;
            cmd.Parameters["@DonorID"].Value = donorID;           // FIXED SWAP
            cmd.Parameters["@ReceivingUserID"].Value = receivingUserID; // FIXED SWAP
            cmd.Parameters["@DateReceived"].Value = dateReceived;
            cmd.Parameters["@Notes"].Value = (object)notes ?? DBNull.Value;
            cmd.Parameters["@Unit"].Value = unit;
            cmd.Parameters["@Category"].Value = (object)category ?? DBNull.Value;


            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception) 
            { 
                throw; 
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for selecting receving records.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public ReceivingRecord SelectReceivingRecord(int id)
        {
            ReceivingRecord receivingRecord = null;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_receivingrecord_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@id", SqlDbType.Int);
            cmd.Parameters["@id"].Value = id;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    receivingRecord = new ReceivingRecord()
                    {
                        ReceivingRecordID = id,
                        PerishableBatchID = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                        ItemID = reader.IsDBNull(2) ? null : reader.GetString(2),
                        DonorID = reader.GetString(3),
                        ReceivingUserID = reader.GetString(4),
                        DateReceived = reader.GetDateTime(5),
                        Notes = reader.IsDBNull(6) ? null : reader.GetString(6),
                        Unit = reader.GetString(7),
                        Category = reader.IsDBNull(8) ? null : reader.GetString(8)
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
            return receivingRecord;
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for obtaining all receiving records
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        public List<ReceivingRecord> SelectAllReceivingRecords()
        {
            List<ReceivingRecord> receivingRecords = new List<ReceivingRecord>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_receivingrecords", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ReceivingRecord s = new ReceivingRecord();
                    s.ReceivingRecordID = reader.GetInt32(0);
                    s.PerishableBatchID = reader.IsDBNull(1) ? null : reader.GetInt32(1);
                    s.ItemID = reader.IsDBNull(2) ? null : reader.GetString(2);
                    s.DonorID = reader.GetString(3);
                    s.ReceivingUserID = reader.GetString(4);
                    s.DateReceived = reader.GetDateTime(5);
                    s.Notes = reader.IsDBNull(6) ? null : reader.GetString(6);
                    s.Unit = reader.GetString(7);
                    s.Category = reader.IsDBNull(8) ? null : reader.GetString(8);
                    receivingRecords.Add(s);
                }
                ;
            }
            catch (Exception e)
            {
                throw new Exception($"Error executing sp_select_all_receivingrecords: {e.Message}", e);
            }
            finally
            {
                conn.Close();
            }
            return receivingRecords;
        }


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Method for updating receiving records.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        public int UpdateReceivingRecord(int receivingRecordID, int? perishableBatchID, string itemID, string receivingUserID, string donorID, DateTime dateReceived, string? notes, string unit, string? category)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_receivingrecord", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@id", SqlDbType.Int);
            cmd.Parameters.Add("@PerishableBatchID", SqlDbType.Int);
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@DonorID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@ReceivingUserID", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@DateReceived", SqlDbType.Date);
            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50);
 
            cmd.Parameters["@id"].Value = receivingRecordID;
            cmd.Parameters["@PerishableBatchID"].Value = (object)perishableBatchID ?? DBNull.Value;
            cmd.Parameters["@ItemID"].Value = (object)itemID ?? DBNull.Value;
            cmd.Parameters["@DonorID"].Value = donorID;           // FIXED SWAP
            cmd.Parameters["@ReceivingUserID"].Value = receivingUserID; // FIXED SWAP
            cmd.Parameters["@DateReceived"].Value = dateReceived;
            cmd.Parameters["@Notes"].Value = (object)notes ?? DBNull.Value;
            cmd.Parameters["@Unit"].Value = unit;
            cmd.Parameters["@Category"].Value = (object)category ?? DBNull.Value;


            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception) 
            { 
                throw; 
            }
            finally
            {
                conn.Close();
            }
            return result;
        }
    }
}
