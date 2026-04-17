using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /*                                                                
    <Summary>                                                         
    Creator: Camren Munn
    Created: 3/05/2026
    Summary: This class provides data access functionality for adding, deleting, and viewing Ship To logs
    Last Updated By: Camren Munn
    Last Updated: 3/05/2026
    What Was Changed: Initial Creation
    */
    public class ShipToAccessor : IShipToAccessor
    {

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/05/2026
        Summary: This method inserts a ship to log into the database.
        Last Updated By: Camren Munn
        Last Updated: 3/05/2026
        What Was Changed: Initial Creation
        */
        public int InsertShipToLog(string userID, string streetAddress, string city, string state, string zip, string notes)
        {
            int rowsAffected = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_add_ship_to_log";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StreetAddress", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters.Add("@City", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@State", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@Zip", System.Data.SqlDbType.NVarChar, 15);
            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.NVarChar, 250);

            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@StreetAddress"].Value = streetAddress;
            cmd.Parameters["@City"].Value = city;
            cmd.Parameters["@State"].Value = state;
            cmd.Parameters["@Zip"].Value = zip;
            cmd.Parameters["@Notes"].Value = notes;
            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to insert Ship To Log!", ex);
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
        Created: 3/05/2026
        Summary: This method Deactivates a Ship To log from the database using a selected Ship To log from the datagrid
        Last Updated By: Camren Munn
        Last Updated: 3/05/2026
        What Was Changed: Initial Creation
        */
        public int DeactivateShipToLog(ShipTo selectedShipToLog)
        {
            int rowsAffected = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_ship_to_log";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ShipToID", System.Data.SqlDbType.Int);
            cmd.Parameters["@ShipToID"].Value = selectedShipToLog.ShipToID;
            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate Ship To Log!", ex);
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
        Created: 3/11/2026
        Summary: This method retrieves all active Ship To logs from the database
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */
        public List<ShipTo> SelectAllActiveShipToLogs(string userID)
        {
            List<ShipTo> shipToLogs = new List<ShipTo>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_active_ship_to_logs";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    shipToLogs.Add(new ShipTo()
                    {
                        ShipToID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        StreetAddress = reader.GetString(2),
                        City = reader.GetString(3),
                        State = reader.GetString(4),
                        Zip = reader.GetString(5),
                        Notes = reader.GetString(6),
                        Active = reader.GetBoolean(7)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve Ship To Logs!", ex);
            }
            finally
            {
                conn.Close();
            }
            return shipToLogs;
        }


        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/24/2026
        Summary: This method accesses the data used to update a ship to log. 
        Last Updated By: Camren Munn
        Last Updated: 3/24/2026
        What Was Changed: Initial Creation
        */
        public int UpdateShipToLog(ShipTo selectedShipToLog, ShipTo newShipToLog)
        {
            int rowsAffected = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_ship_to_log";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@OldStreetAddress", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@OldStreetAddress"].Value = selectedShipToLog.StreetAddress;
            cmd.Parameters.Add("@OldCity", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters["@OldCity"].Value = selectedShipToLog.City;
            cmd.Parameters.Add("@OldState", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters["@OldState"].Value = selectedShipToLog.State;
            cmd.Parameters.Add("@OldZip", System.Data.SqlDbType.NVarChar, 15);
            cmd.Parameters["@OldZip"].Value = selectedShipToLog.Zip;
            cmd.Parameters.Add("@OldNotes", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@OldNotes"].Value = selectedShipToLog.Notes;


            cmd.Parameters.Add("@NewStreetAddress", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@NewStreetAddress"].Value = newShipToLog.StreetAddress;
            cmd.Parameters.Add("@NewCity", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters["@NewCity"].Value = newShipToLog.City;
            cmd.Parameters.Add("@NewState", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters["@NewState"].Value = newShipToLog.State;
            cmd.Parameters.Add("@NewZip", System.Data.SqlDbType.NVarChar, 15);
            cmd.Parameters["@NewZip"].Value = newShipToLog.Zip;
            cmd.Parameters.Add("@NewNotes", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@NewNotes"].Value = newShipToLog.Notes;

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to update Ship To Log!", ex);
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
       Created: 4/16/2026
       Summary: This method retrieves a ship to log by its ID
       Last Updated By: Camren Munn
       Last Updated: 4/16/2026
       What Was Changed: Initial Creation
       */
        public ShipTo SelectShipToByID(int shipToID)
        {
            ShipTo selectedShipTo = new ShipTo();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_ship_to_by_id";
            var cmd = new Microsoft.Data.SqlClient.SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ShipToID", System.Data.SqlDbType.Int);
            cmd.Parameters["@ShipToID"].Value = shipToID;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    selectedShipTo = new ShipTo()
                    {
                        ShipToID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        StreetAddress = reader.GetString(2),
                        City = reader.GetString(3),
                        State = reader.GetString(4),
                        Zip = reader.GetString(5),
                        Notes = reader.GetString(6),
                        Active = reader.GetBoolean(7)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve Ship To Log!", ex);
            }
            finally
            {
                conn.Close();
            }
            return selectedShipTo;
        }
    }
}
