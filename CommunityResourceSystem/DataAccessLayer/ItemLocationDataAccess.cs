using System;
using System.Collections.Generic;
using System.Data.Common;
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
    /// Summary: Connects to the database to access the ItemLocation Table
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added implementation for ReactivateItemLocation and GetItemLocationVMByID
    /// </summary>
    public class ItemLocationDataAccess : IItemLocationDataAccess
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Inserts a new ItemLocation into CommunityDb
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-03
        /// What Was Changed: Removed a IsFull parameter from the query
        /// </summary>
        public int InsertItemLocation(ItemLocation itemLocation)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_insert_item_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ItemLocationTypeID", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@StorageSize", System.Data.SqlDbType.Decimal);
            cmd.Parameters.Add("@MaxWeight", System.Data.SqlDbType.Decimal);

            cmd.Parameters["@StorageSize"].Precision = 9;
            cmd.Parameters["@StorageSize"].Scale = 2;

            cmd.Parameters["@MaxWeight"].Precision = 9;
            cmd.Parameters["@MaxWeight"].Scale = 2;


            cmd.Parameters["@ItemLocationTypeID"].Value = itemLocation.ItemLocationTypeID;
            cmd.Parameters["@StorageSize"].Value = itemLocation.StorageSize;
            cmd.Parameters["@MaxWeight"].Value = itemLocation.MaxWeight;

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
        /// Summary: Updates the ItemLocation in the
        /// database with the same ItemLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-03
        /// What Was Changed: Added Active parameter for the query
        /// </summary>
        public int UpdateItemLocation(ItemLocation itemLocation)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_update_item_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ItemLocationID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@ItemLocationTypeID", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@IsFull", System.Data.SqlDbType.Bit);
            cmd.Parameters.Add("@StorageSize", System.Data.SqlDbType.Decimal);
            cmd.Parameters.Add("@MaxWeight", System.Data.SqlDbType.Decimal);
            cmd.Parameters.Add("@Active", System.Data.SqlDbType.Bit);

            cmd.Parameters["@StorageSize"].Precision = 9;
            cmd.Parameters["@StorageSize"].Scale = 2;

            cmd.Parameters["@MaxWeight"].Precision = 9;
            cmd.Parameters["@MaxWeight"].Scale = 2;


            cmd.Parameters["@ItemLocationID"].Value = itemLocation.ItemLocationID;
            cmd.Parameters["@ItemLocationTypeID"].Value = itemLocation.ItemLocationTypeID;
            cmd.Parameters["@IsFull"].Value = itemLocation.IsFull;
            cmd.Parameters["@StorageSize"].Value = itemLocation.StorageSize;
            cmd.Parameters["@MaxWeight"].Value = itemLocation.MaxWeight;
            cmd.Parameters["@Active"].Value = itemLocation.Active;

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
        /// for the ItemLocation with a matching ItemLocationID
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateItemLocation(int itemLocationID)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_deactivate_item_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ItemLocationID", System.Data.SqlDbType.Int);

            cmd.Parameters["@ItemLocationID"].Value = itemLocationID;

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
        /// Summary: Returns all rows in ItemLocation as a 
        /// dictionary with the ItemLocationID as the key,
        /// and the ItemLocation as the value
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Dictionary<int, ItemLocation> SelectItemLocations()
        {
            Dictionary<int, ItemLocation> results = new Dictionary<int, ItemLocation>();
            ItemLocation itemLocation = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_item_locations";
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
                            itemLocation = new ItemLocation()
                            {
                                ItemLocationID = reader.GetInt32(0),
                                ItemLocationTypeID = reader.GetString(1),
                                IsFull = reader.GetBoolean(2),
                                StorageSize = reader.GetDecimal(3),
                                MaxWeight = reader.GetDecimal(4),
                                Active = reader.GetBoolean(5),
                            };

                            results.Add(itemLocation.ItemLocationID, itemLocation);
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
        /// Summary: Returns a Dictionary with the ItemLocationID as the key,
        /// and the Item as the value. Used to create ItemLocationVMs
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-02-09
        /// What Was Changed: Initial Creation
        /// 
        /// Updated By: Nicole Shireman
        /// Updated On: 2026-03-07
        /// What Was Changed: Updated Weight because it is type decimal - GetDecimal()
        /// </summary>
        public Dictionary<int, Item> SelectItemLocationComponents()
        {
            Dictionary<int, Item> results = new Dictionary<int, Item>();
            Item item = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_item_locations_components";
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
                            item = new Item()
							{
                            ItemLocationID = reader.GetInt32(0),
                            ItemID = reader.GetString(1),
                            Weight = reader.GetDecimal(2),
                            QtyOnHand = reader.GetInt32(3)
							};
                            results.Add((int)item.ItemLocationID, item);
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
        /// Created: 2026-04-01
        /// Summary: Returns an ItemLocationVM from the database
        ///          where the ids match
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public ItemLocationVM SelectItemLocationVMByID(int itemLocationID)
        {
            ItemLocationVM itemLocation = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_item_location_by_id";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ItemLocationID", System.Data.SqlDbType.Int);

            cmd.Parameters["@ItemLocationID"].Value = itemLocationID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if(reader.HasRows)
                {
                    reader.Read();
                    itemLocation = new ItemLocationVM()
                    {
                        ItemLocationID = reader.GetInt32(0),
                        ItemLocationTypeID = reader.GetString(1),
                        IsFull = reader.GetBoolean(2),
                        StorageSize = reader.GetDecimal(3),
                        MaxWeight = reader.GetDecimal(4),
                        Active = reader.GetBoolean(5),
                    };

                    if (!reader.IsDBNull(6))
                    {
                        itemLocation.ItemID = reader.GetString(6);    
                    }

                    if (!reader.IsDBNull(7) && !reader.IsDBNull(8))
                    {
                        itemLocation.CurrentWeight = reader.GetDecimal(7) * reader.GetInt32(8);    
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

            return itemLocation;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-01
        /// Summary: Returns an number of rows affected
        /// Last Updated By: Hunter Jordan
        /// Last Updated 2026-04-01
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateItemLocation(int itemLocationID)
        {
            int count = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_reactivate_item_location";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ItemLocationID", System.Data.SqlDbType.Int);

            cmd.Parameters["@ItemLocationID"].Value = itemLocationID;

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
