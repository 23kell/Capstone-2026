using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Former Team Member 
    /// Created: 2/12/2026
    /// Summary: Batch Accessor class to access batch database stored procedures
    /// Last Updated By: Former Team Member
    /// Last Updated: 2/12/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public class BatchAccessor : IBatchAccessor
    {
          /// <Summary>
          /// Creator: Former Team Member
          /// Created: 2/10/2026
          /// Summary: Method to get all perishable batches from the database
          /// Last Updated By: Former Team Member 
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
         /// Creator: Former Team Member
         /// Created: 2/12/2026
         /// Summary: Method to get all perishable batches by type from the database
         /// Last Updated By: Former Team Member 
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

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/20/2026
        /// Summary: deactivates a perishable batch, or enables it.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 02/12/2026 
        /// What Was Changed: Initial Creation
        /// <Summary>

        public int DeactivateReactivatePerishableBatchByID(int id, bool active)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_deactivate_reactivate_perishablebatch_by_ID", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PerishableBatchID", id);
            cmd.Parameters.AddWithValue("@NewActive", active);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Selects a PerishableBatch by the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public PerishableBatchVM SelectPerishableBatchByID(int perishableBatchID)
        {
            PerishableBatchVM result = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_perishable_batch_by_id";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PerishableBatchID", perishableBatchID);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    result = new PerishableBatchVM()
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
                        CorrectTemperature = reader.GetDecimal(10),
                        PerishableItemTypeImage = reader.IsDBNull(11) ? null : (byte[])reader[11],
                        NuritionLabelImage = reader.IsDBNull(12) ? null : (byte[])reader[12],
                    };
                }
            }
            catch (Exception ex)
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
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Inserts a new PerishableBatch into the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        /// </summary>
        public int InsertPerishableBatch(PerishableBatch perishableBatch)
        {
            int newID = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_insert_perishable_batch";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PerishableLocationID", perishableBatch.PerishableLocationID);
            cmd.Parameters.AddWithValue("@PerishableItemTypeID", perishableBatch.PerishableItemTypeID);
            cmd.Parameters.AddWithValue("@ItemCount", perishableBatch.ItemCount);
            cmd.Parameters.AddWithValue("@Description", perishableBatch.Description);
            cmd.Parameters.AddWithValue("@ExpirationDate", perishableBatch.ExpirationDate);
            cmd.Parameters.AddWithValue("@Weight", perishableBatch.Weight);
            cmd.Parameters.AddWithValue("@Fragile", perishableBatch.Fragile);

            try
            {
                conn.Open();
                newID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return newID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Updates an existing PerishableBatch in the database where the 
        ///          PerishableBatchIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Inital Creation
        public int UpdatePerishableBatch(PerishableBatch perishableBatch)
        {
            int rowCount = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_update_perishable_batch";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PerishableBatchID", perishableBatch.PerishableBatchID);
            cmd.Parameters.AddWithValue("@PerishableItemTypeID", perishableBatch.PerishableItemTypeID);
            cmd.Parameters.AddWithValue("@PerishableLocationID", perishableBatch.PerishableLocationID);
            cmd.Parameters.AddWithValue("@ItemCount", perishableBatch.ItemCount);
            cmd.Parameters.AddWithValue("@Description", perishableBatch.Description);
            cmd.Parameters.AddWithValue("@ExpirationDate", perishableBatch.ExpirationDate);
            cmd.Parameters.AddWithValue("@DateObtained", perishableBatch.DateObtained);
            cmd.Parameters.AddWithValue("@Weight", perishableBatch.Weight);
            cmd.Parameters.AddWithValue("@Fragile", perishableBatch.Fragile);
            cmd.Parameters.AddWithValue("@Active", perishableBatch.Active);

            try
            {
                conn.Open();
                rowCount = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rowCount;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Selects a list of all distinct PerishableItemTypeIDs
        ///          from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectPerishableItemTypeIDs()
        {
            List<string> results = new List<string>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_perishable_item_type_ids";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    results.Add(reader.GetString(0));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return results;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Deactivates the PerishableBatch at the id.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public int DeactivatePerishableBatch(int perishableBatchID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            string cmdText = "sp_deactivate_perishable_batch";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PerishableBatchID", perishableBatchID);

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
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
        /// Creator: Ryan VandenBerg
        /// Created: 2026-04-24
        /// Summary: Reactivates the PerishableBatch at the id.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 2026-04-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public int ReactivatePerishableBatch(int perishableBatchID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            string cmdText = "sp_reactivate_perishable_batch";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PerishableBatchID", perishableBatchID);

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }
    }
}
