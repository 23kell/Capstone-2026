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
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Connects to the database to access the PerishableLocation Table
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added implementation for ReactivatePerishableLocation and GetPerishableLocationVMbyID
    /// </summary>
    public class PerishableLocationDataAccess : IPerishableLocationDataAccess
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Inserts a new PerishableLocation into CommunityDb
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-03
        /// What Was Changed: Removed a IsFull parameter from the query
        /// </summary>
        public int InsertPerishableLocation(PerishableLocation perishableLocation)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_insert_perishable_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;


            cmd.Parameters.Add("@PerishableLocationTypeID", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@StorageSize", System.Data.SqlDbType.Decimal);
            cmd.Parameters.Add("@MaxWeight", System.Data.SqlDbType.Decimal);

            cmd.Parameters["@StorageSize"].Precision = 9;
            cmd.Parameters["@StorageSize"].Scale = 2;

            cmd.Parameters["@MaxWeight"].Precision = 9;
            cmd.Parameters["@MaxWeight"].Scale = 2;

            cmd.Parameters["@PerishableLocationTypeID"].Value = perishableLocation.PerishableLocationTypeID;
            cmd.Parameters["@StorageSize"].Value = perishableLocation.StorageSize;
            cmd.Parameters["@MaxWeight"].Value = perishableLocation.MaxWeight;

            try
            {
                conn.Open();
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-02
        /// Summary: Updates the PerishableLocation in the
        /// database with the same PerishableLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-03
        /// What Was Changed: Added Active parameter for the query
        /// </summary>
        public int UpdatePerishableLocation(PerishableLocation perishableLocation)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_update_perishable_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;


            cmd.Parameters.Add("@PerishableLocationID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@PerishableLocationTypeID", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@IsFull", System.Data.SqlDbType.Bit);
            cmd.Parameters.Add("@StorageSize", System.Data.SqlDbType.Decimal);
            cmd.Parameters.Add("@MaxWeight", System.Data.SqlDbType.Decimal);
            cmd.Parameters.Add("@Active", System.Data.SqlDbType.Bit);

            cmd.Parameters["@StorageSize"].Precision = 9;
            cmd.Parameters["@StorageSize"].Scale = 2;

            cmd.Parameters["@MaxWeight"].Precision = 9;
            cmd.Parameters["@MaxWeight"].Scale = 2;

            cmd.Parameters["@PerishableLocationID"].Value = perishableLocation.PerishableLocationID;
            cmd.Parameters["@PerishableLocationTypeID"].Value = perishableLocation.PerishableLocationTypeID;
            cmd.Parameters["@IsFull"].Value = perishableLocation.IsFull;
            cmd.Parameters["@StorageSize"].Value = perishableLocation.StorageSize;
            cmd.Parameters["@MaxWeight"].Value = perishableLocation.MaxWeight;
            cmd.Parameters["@Active"].Value = perishableLocation.Active;

            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-03
        /// Summary: Sets the Active field to false
        /// for the PerishableLocation with a matching PerishableLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivatePerishableLocation(int perishableLocationID)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_deactivate_perishable_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PerishableLocationID", System.Data.SqlDbType.Int);

            cmd.Parameters["@PerishableLocationID"].Value = perishableLocationID;

            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            finally
            {
                conn.Close();
            }

            return count;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns all rows in PerishableLocation as a 
        /// dictionary with the PerishableLocationID as the key,
        /// and the PerishableLocation as the value
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, PerishableLocation> SelectPerishableLocations()
        {
            Dictionary<int, PerishableLocation> results = new Dictionary<int, PerishableLocation>();
            PerishableLocation perishableLocation = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_perishable_locations";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        perishableLocation = new PerishableLocation()
                        {
                            PerishableLocationID = reader.GetInt32(0),
                            PerishableLocationTypeID = reader.GetString(1),
                            IsFull = reader.GetBoolean(2),
                            MaxWeight = reader.GetDecimal(3),
                            StorageSize = reader.GetDecimal(4),
                            Active = reader.GetBoolean(5),
                        };
                        results.Add(perishableLocation.PerishableLocationID, perishableLocation);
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns a Dictionary with the PerishableLocationID as the key,
        /// and the PerishableBatch as the value. Used to create PerishableLocationVMs
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, PerishableBatch> SelectPerishableLocationComponents()
        {
            Dictionary<int, PerishableBatch> results = new Dictionary<int, PerishableBatch>();
            PerishableBatch batch = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_perishable_locations_batch_compnents ";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        if (!results.ContainsKey(reader.GetInt32(0)))
                        {
                            batch = new PerishableBatch()
                            {
                                PerishableLocationID = reader.GetInt32(0),
                                PerishableItemTypeID = reader.GetString(1),
                                ItemCount = reader.GetInt32(2),
                                Weight = reader.GetDecimal(3),
                                ExpirationDate = reader.GetDateTime(4),

                            };
                            results.Add(batch.PerishableLocationID, batch);
                        }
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-09
        /// Summary: Returns a Dictionary with the PerishableLocationID as the key,
        /// and a list of temperatures represented as doubles as the value. Used to create PerishableLocationVMs
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, List<double>> SelectPerishableLocationsTempLogs()
        {
            Dictionary<int, List<double>> results = new Dictionary<int, List<double>>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_perishable_locations_temp_logs ";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int perishableLocationID = reader.GetInt32(0);
                        if (!results.ContainsKey(perishableLocationID))
                        {
                            results.Add(perishableLocationID, new List<double>());
                        }
                        results[perishableLocationID].Add(Convert.ToDouble(reader.GetDecimal(1)));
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Returns an PerishableLocationVM from the database
        ///          where the ids match
        /// Last Updated By: Edward McKeown
        /// Last Updated:    04/30/2026
        /// What Was Changed: Updated to read two result sets from the modified SP
        ///                   sp_select_perishable_location_by_id. First result set
        ///                   carries location and batch info; second result set
        ///                   carries temp log history. This change paired with the
        ///                   SP change eliminates the duplicate temp log entries on
        ///                   the Details page for locations with multiple batches.
        /// </summary>
        public PerishableLocationVM SelectPerishableLocationVMbyID(int perishableLocationID)
        {
            PerishableLocationVM result = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_perishable_location_by_id";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PerishableLocationID", System.Data.SqlDbType.Int);
            cmd.Parameters["@PerishableLocationID"].Value = perishableLocationID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                // ── Result set 1: location info + batch info ─────────────────────
                // For locations with no batches the LEFT JOIN returns one row with
                // NULL batch fields. For locations with N batches it returns N rows;
                // we only populate batch fields from the first batch row, matching
                // the previous accessor's behavior.
                while (reader.Read())
                {
                    if (result == null)
                    {
                        result = new PerishableLocationVM()
                        {
                            PerishableLocationID = reader.GetInt32(0),
                            PerishableLocationTypeID = reader.GetString(1),
                            IsFull = reader.GetBoolean(2),
                            MaxWeight = reader.GetDecimal(3),
                            StorageSize = reader.GetDecimal(4),
                            Active = reader.GetBoolean(5),
                            TempLog = new List<double>(),
                        };

                        // If the perishable location does not appear in the perishable batch table
                        // the PerishableItemTypeID will return null meaning all other fields from that table
                        // would be null
                        if (!reader.IsDBNull(6))
                        {
                            result.PerishableItemTypeID = reader.GetString(6);
                            result.ItemCount = reader.GetInt32(7);
                            result.CurrentWeight = reader.GetInt32(7) * reader.GetDecimal(8);
                            result.ExpirationDate = reader.GetDateTime(9);
                        }
                    }
                }

                // ── Result set 2: temp log history ───────────────────────────────
                // Only present if the SP has been updated to the two-result-set
                // version. NextResult() returns false if no second result set
                // exists, in which case TempLog stays empty.
                if (result != null && reader.NextResult())
                {
                    while (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            result.TempLog.Add((double)reader.GetDecimal(0));
                        }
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

            return result;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Returns an number of rows affected
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivatePerishableLocation(int perishableLocationID)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_reactivate_perishable_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PerishableLocationID", System.Data.SqlDbType.Int);

            cmd.Parameters["@PerishableLocationID"].Value = perishableLocationID;

            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            finally
            {
                conn.Close();
            }

            return count;
        }

        /// <summary>
        /// Creator: Camren Munn
        /// Created: 2026-04-23
        /// Summary: Inserts a new temperature log entry for the
        ///          PerishableLocation with a matching ID
        /// Last Updated By: Camren Munn
        /// Last Updated: 2026-04-23
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertTemperatureLog(int perishableLocationID, string userID, double temperature)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_insert_perishable_location_temp_log";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PerishableLocationID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Temperature", System.Data.SqlDbType.Decimal);
            cmd.Parameters.Add("@CorrectTemperature", System.Data.SqlDbType.Decimal);

            cmd.Parameters["@Temperature"].Precision = 9;
            cmd.Parameters["@Temperature"].Scale = 2;
            cmd.Parameters["@CorrectTemperature"].Precision = 9;
            cmd.Parameters["@CorrectTemperature"].Scale = 2;

            cmd.Parameters["@PerishableLocationID"].Value = perishableLocationID;
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@Temperature"].Value = (decimal)temperature;
            cmd.Parameters["@CorrectTemperature"].Value = (decimal)temperature;

            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return count;
        }
    }
}
