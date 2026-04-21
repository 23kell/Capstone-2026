using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessLayer
{

    /*                                                                
     <Summary>                                                         
     Creator: Camren Munn
     Created: 2/6/2026
     Summary: This class provides data access functionality for adding, deleting, and viewing waste logs
     Last Updated By: Camren Munn
     Last Updated: 2/12/2026
     What Was Changed: Get Methods were added for Items and waste logs
     */
    public class WasteLogAccessor : IWasteLogAccessor
    {
        /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 2/6/2026
         Summary: This method inserts a waste log into the database using the ItemID, ItemCount, and WasteReason parameters
         Last Updated By: Camren Munn
         Last Updated: 2/6/2026
         What Was Changed: Initial Creation
         */
        public int InsertWasteLog(string itemID, int itemCount, string wasteReason)
        {
            int rowsAffected = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_add_waste_log";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ItemID", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@ItemCount", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@WasteReason", System.Data.SqlDbType.NVarChar, 250);

            cmd.Parameters["@ItemID"].Value = itemID;
            cmd.Parameters["@ItemCount"].Value = itemCount;
            cmd.Parameters["@WasteReason"].Value = wasteReason;
            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add Waste Log!", ex);
            }
            finally
            {
                conn.Close();
            }
            return rowsAffected;
        }

         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 2/7/2026
         Summary: This method deletes a waste log from the database using a selected waste log from the datagrid
         Last Updated By: Camren Munn
         Last Updated: 2/7/2026
         What Was Changed: Initial Creation
         */
        public int DeleteWasteLog(WasteLog selectedWasteLog)
        {
            int rowsAffected = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_waste_log";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@WasteLogID", System.Data.SqlDbType.Int);
            cmd.Parameters["@WasteLogID"].Value = selectedWasteLog.WasteLogID;
            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to delete Waste Log!", ex);
            }
            finally
            {
                conn.Close();
            }
            return rowsAffected;
        }

         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 2/12/2026
         Summary: This method retrieves all active waste logs from the database
         Last Updated By: Camren Munn
         Last Updated: 2/12/2026
         What Was Changed: Initial Creation
         */
        public List<WasteLog> SelectAllActiveWasteLogs()
        {
            List<WasteLog> wasteLogs = new List<WasteLog>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_wastelogs_by_active";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    wasteLogs.Add(new WasteLog()
                    {
                        WasteLogID = reader.GetInt32(0),
                        ItemID = reader.GetString(1),
                        ItemCount = reader.GetInt32(2),
                        WasteReason = reader.GetString(3),
                        DateRemoved = reader.GetDateTime(4),
                        Active = reader.GetBoolean(5)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve Waste Logs!", ex);
            }
            finally
            {
                conn.Close();
            }
            return wasteLogs;
        }


        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/27/2026
        Summary: This method handles all of the data related to editing a waste log using a selected waste log from the manage waste log data grid, and replacing it with an edited Item Count and WasteReason
        Last Updated By: Camren Munn
        Last Updated: 2/27/2026
        What Was Changed: Initial Creation
        */

        public int EditWasteLog(WasteLog selectedWasteLog, WasteLog newWasteLog)
        {
            int rowsAffected = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_edit_waste_log";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@WasteLogID", System.Data.SqlDbType.Int);
            cmd.Parameters["@WasteLogID"].Value = selectedWasteLog.WasteLogID;
            cmd.Parameters.Add("@OldItemCount", System.Data.SqlDbType.Int);
            cmd.Parameters["@OldItemCount"].Value = selectedWasteLog.ItemCount;
            cmd.Parameters.Add("@OldWasteReason", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@OldWasteReason"].Value = selectedWasteLog.WasteReason;
            cmd.Parameters.Add("@NewItemCount", System.Data.SqlDbType.Int);
            cmd.Parameters["@NewItemCount"].Value = newWasteLog.ItemCount;
            cmd.Parameters.Add("@NewWasteReason", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@NewWasteReason"].Value = newWasteLog.WasteReason;
            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to edit Waste Log!", ex);
            }
            finally
            {
                conn.Close();
            }

            return rowsAffected;
        }

            /*                                                                
           <Summary>                                                         
           Creator: Camren Munn
           Created: 2/12/2026
           Summary: This method retrieves all Items with a QtyOnHand greater than 0 from the database. It is specifically used for the Create Waste Log page
           Last Updated By: Camren Munn
           Last Updated: 2/27/2026
           What Was Changed: cmdText was updated to reflect the new stored procedure name
           */
        public List<Item> GetAllItems()
        {
            List<Item> items = new List<Item>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_items_for_create_waste_log";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    items.Add(new Item()
                    {
                        ItemID = reader.GetString(0),
                        ItemLocationID = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                        Weight = reader.GetDecimal(2),
                        IsFragile = reader.GetBoolean(3),
                        ItemTypeID = reader.GetString(4),
                        AvgValue = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                        QtyOnHand = reader.GetInt32(6),
                        QtyReserved = reader.IsDBNull(7) ? null : reader.GetInt32(7)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve Items!", ex);
            }
            finally
            {
                conn.Close();
            }
            return items;
        }

        /*                                                                
       <Summary>                                                         
       Creator: Camren Munn
       Created: 3/13/2026
       Summary: This method retrieves a wastelog's information by ID number.
       Last Updated By: Camren Munn
       Last Updated: 3/13/2026
       What Was Changed: Initial Creation
       */
        public WasteLog SelectWasteLogByID(int selectedWasteLogID)
        {
            WasteLog wasteLog = new WasteLog();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_wastelog_by_id";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@WasteLogID", System.Data.SqlDbType.Int);
            cmd.Parameters["@WasteLogID"].Value = selectedWasteLogID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    wasteLog = new WasteLog()
                    {
                        WasteLogID = reader.GetInt32(0),
                        ItemID = reader.GetString(1),
                        ItemCount = reader.GetInt32(2),
                        WasteReason = reader.GetString(3),
                        DateRemoved = reader.GetDateTime(4),
                        Active = reader.GetBoolean(5)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve Waste Log!", ex);
            }
            finally
            {
                conn.Close();
            }
            return wasteLog;
        }
    }
}
