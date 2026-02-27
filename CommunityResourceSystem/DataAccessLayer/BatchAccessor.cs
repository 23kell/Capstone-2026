using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Asle Hagen 
    /// Created: 2/12/2026
    /// Summary: Batch Accessor class to access batch database stored procedures
    /// Last Updated By: Asle Hagen
    /// Last Updated: 2/12/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public class BatchAccessor : IBatchAccessor
    {
          /// <Summary>
          /// Creator: Asle Hagen
          /// Created: 2/10/2026
          /// Summary: Method to get all perishable batches from the database
          /// Last Updated By: Asle Hagen 
          /// Last Updated: 02/10/2026 
          /// What Was Changed: Initial Creation
          /// <Summary>
         
        public List<PerishableBatch> GetAllPerishableBatches()
        {
            List<PerishableBatch> batches = new List<PerishableBatch>();

            // ADO.NET needs a connection
            var conn = DBConnection.GetConnection();

            // next, we need command
            var cmdText = "sp_select_all_perishable_batches";

            // create a command object from the connection and command text 
            var cmd = new SqlCommand(cmdText, conn);

            //set the command type 
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // we need to open a connection, execute the command 

            // and capture the results in a try block
            try
            {
                // open connection 
                conn.Open();

                // execute the command and capture the results
                // returns select query from database
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        batches.Add(new PerishableBatch()
                        {
                            PerishableBatchID = reader.GetInt32(0),
                            PerishableItemTypeID = reader.GetString(1),
                            PerishableLocationID = reader.GetInt32(2),
                            ItemCount = reader.GetInt32(3),
                            Description = reader.GetString(4),
                            ExpirationDate = reader.GetDateTime(5),
                            DateObtained = reader.GetDateTime(6),
                            Weight = reader.GetDecimal(7),
                            Fragile = reader.GetBoolean(8),
                            Active = reader.GetBoolean(9),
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
                // close connection
                conn.Close();
            }
            return batches;
        }

        
         /// <Summary>
         /// Creator: Asle Hagen
         /// Created: 2/12/2026
         /// Summary: Method to get all perishable batches by type from the database
         /// Last Updated By: Asle Hagen 
         /// Last Updated: 02/12/2026 
         /// What Was Changed: Initial Creation
         /// <Summary>
        

        public List<PerishableBatch> GetPerishableBatchesByType(string perishableItemTypeID)
        {
            List<PerishableBatch> batches = new List<PerishableBatch>();

            // ADO.NET needs a connection
            var conn = DBConnection.GetConnection();

            // next, we need command
            var cmdText = "sp_select_perishable_batch_by_type";

            // create a command object from the connection and command text 
            var cmd = new SqlCommand(cmdText, conn);

            //set the command type 
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // we need to open a connection, execute the command
            // Add params 
            cmd.Parameters.AddWithValue("@PerishableItemTypeID", perishableItemTypeID);

            // and capture the results in a try block
            try
            {
                // open connection 
                conn.Open();

                // execute the command and capture the results
                // returns select query from database
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        batches.Add(new PerishableBatch()
                        {
                            PerishableBatchID = reader.GetInt32(0),
                            PerishableItemTypeID = reader.GetString(1),
                            PerishableLocationID = reader.GetInt32(2),
                            ItemCount = reader.GetInt32(3),
                            Description = reader.GetString(4),
                            ExpirationDate = reader.GetDateTime(5),
                            DateObtained = reader.GetDateTime(6),
                            Weight = reader.GetDecimal(7),
                            Fragile = reader.GetBoolean(8),
                            Active = reader.GetBoolean(9),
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
                // close connection
                conn.Close();
            }
            return batches;
        }
    }
}
