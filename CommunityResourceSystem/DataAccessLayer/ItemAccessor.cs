using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
   
      /// <Summary>
      /// Creator: Former Team Member
      /// Created: 01/29/2026
      /// Summary: Item Accessor class to access item database stored procedures
      /// Last Updated By: Former Team Member 
      /// Last Updated: 02/12/2026 
      /// What Was Changed: Moved GetAllPerishableBatches to BatchAccessor.
      /// <Summary>
   
    public class ItemAccessor : IItemAccessor
    {


        /// <Summary>
        /// Creator: Former Team Member
        /// Created: 01/29/2026
        /// Summary: Method to get all items from the database
        /// Last Updated By: Former Team Member 
        /// Last Updated: 02/06/2026 
        /// What Was Changed: Changing item image to get byte[] instead of nvarchar to properly hold image
        /// 
        /// Updated By: Nicole Shireman
        /// Updated On: 2026-03-07
        /// What Was Changed: Updated Weight and AvgValue because they are both type decimal - GetDecimal(), etc.
        /// <Summary>

        public List<Item> GetAllItems()
        { 
         List<Item> items = new List<Item>();

        // ADO.NET needs a connection
        var conn = DBConnection.GetConnection();

        // next, we need command
        var cmdText = "sp_select_all_items";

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
                        items.Add(new Item()
                        {

                            ItemID = reader.GetString(0),
                            ItemLocationID = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                            ItemTypeID = reader.GetString(2),
                            Weight = reader.GetDecimal(3),
                            IsFragile = reader.GetBoolean(4),
                            AvgValue = reader.IsDBNull(5) ? 0.0m : reader.GetDecimal(5),
                            QtyOnHand = reader.GetInt32(6),
                            QtyReserved = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                            ItemImage = reader.IsDBNull(8) ? null : (byte[])reader[8]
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
            return items;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/25/2026
        /// Summary: Returns all unique ItemTypeIDs in the database
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <returns>A list of all ItemTypeIDs</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public List<string> SelectItemTypeNames()
        {
            List<string> ids = new List<string>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_item_type_names";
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
                        ids.Add(reader.GetString(0));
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
            return ids;
        }

        /// <summary>
        /// Creator: Former Team Member, Caspian Wilson
        /// Created: 2/27/2026
        /// Summary: Alternate for getallitems, gets them in a different order to correspond with a stored procedure.
        /// Last Updated By: Former Team Member
        /// Last Updated: 2/27/2026
        /// What was Changed: Initial Creation
        /// </summary>

        public List<string> GetAllItemIDs()
        {
            List<string> items = new List<string>();

            // ADO.NET needs a connection
            var conn = DBConnection.GetConnection();

            // next, we need command
            var cmdText = "sp_select_all_item_ids";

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
                        items.Add(reader.GetString(0));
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
            return items;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 3/08/2026
        /// Summary: Calls sp_insert_item_type to insert a new item type into the db
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/08/2026
        /// What was Changed: Initial Creation
        /// </summary>

        public int InsertNewItemType(ItemType itemType)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_item_type", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ItemTypeID", SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@Requirements", SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@Active", SqlDbType.Bit);
            cmd.Parameters["@ItemTypeID"].Value = itemType.ItemTypeID;
            cmd.Parameters["@Description"].Value = itemType.Description != null ? itemType.Description : DBNull.Value;
            cmd.Parameters["@Requirements"].Value = itemType.Requirements != null ? itemType.Requirements : DBNull.Value;
            cmd.Parameters["@Active"].Value = itemType.IsActive;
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
        /// Creator: Nicole Shireman
        /// Created: 3/08/2026
        /// Summary: Calls sp_insert_item to insert a new item into the db
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/08/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int InsertNewItem(Item item)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_item", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@ItemLocationID", SqlDbType.Int);
            cmd.Parameters.Add("@Weight", SqlDbType.Decimal);
            cmd.Parameters.Add("@Fragile", SqlDbType.Bit);
            cmd.Parameters.Add("@ItemTypeID", SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@AvgValue", SqlDbType.Decimal);
            cmd.Parameters.Add("@QtyOnHand", SqlDbType.Int);
            cmd.Parameters.Add("@QtyReserved", SqlDbType.Int);
            cmd.Parameters.Add("@ItemImage", SqlDbType.VarBinary, -1);
            cmd.Parameters["@ItemID"].Value = item.ItemID;
            cmd.Parameters["@ItemLocationID"].Value = item.ItemLocationID != null ? item.ItemLocationID : DBNull.Value;
            cmd.Parameters["@Weight"].Value = item.Weight;
            cmd.Parameters["@Fragile"].Value = item.IsFragile;
            cmd.Parameters["@ItemTypeID"].Value = item.ItemTypeID;
            cmd.Parameters["@AvgValue"].Value = item.AvgValue != null ? item.AvgValue : DBNull.Value;
            cmd.Parameters["@QtyOnHand"].Value = item.QtyOnHand;
            cmd.Parameters["@QtyReserved"].Value = item.QtyReserved != null ? item.QtyReserved : DBNull.Value;
            cmd.Parameters["@ItemImage"].Value = item.ItemImage != null ? item.ItemImage : DBNull.Value;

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
        /// Creator: Nicole Shireman
        /// Created: 3/22/2026
        /// Summary: Calls sp_select_item_by_ID to select an item from the database by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public Item SelectItemByID(string id)
        {
            Item item = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_item_by_ID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters["@ItemID"].Value = id;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if(reader.HasRows)
                {
                    reader.Read();
                    item = new Item()
                    {
                        ItemID = id,
                        Weight = reader.GetDecimal(0),
                        IsFragile = reader.GetBoolean(1),
                        ItemTypeID = reader.GetString(2),
                        AvgValue = reader.IsDBNull(3) ?  null : reader.GetDecimal(3),
                        QtyOnHand = reader.GetInt32(4),
                        QtyReserved = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                        IsActive = reader.GetBoolean(6)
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

            return item;
        }

        /// <summary>
        /// Creator: Nicole Shireman
        /// Created: 3/22/2026
        /// Summary: Calls sp_deactivate_reactivate_item_by_ID to deactivate or reactivate an item from the database by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int DeactivateReactivateItemByID(string id, bool newActiveStatus)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_deactivate_reactivate_item_by_ID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@NewActive", SqlDbType.Bit);
            cmd.Parameters["@ItemID"].Value = id;
            cmd.Parameters["@NewActive"].Value = newActiveStatus;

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
        /// Creator: Nicole Shireman
        /// Created: 3/22/2026
        /// Summary: Calls sp_update_item_by_ID to update an item from the database by the ID
        /// Last Updated By: Nicole Shireman
        /// Last Updated: 3/22/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int UpdateItemByID(string id, Item oldItem, Item newItem)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_item_by_ID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ItemID", SqlDbType.NVarChar, 100);
            cmd.Parameters.Add("@OldWeight", SqlDbType.Decimal);
            cmd.Parameters.Add("@OldFragile", SqlDbType.Bit);
            cmd.Parameters.Add("@OldItemTypeID", SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@OldAvgValue", SqlDbType.Decimal);
            cmd.Parameters.Add("@OldQtyOnHand", SqlDbType.Int);
            cmd.Parameters.Add("@OldQtyReserved", SqlDbType.Int);
            cmd.Parameters.Add("@NewWeight", SqlDbType.Decimal);
            cmd.Parameters.Add("@NewFragile", SqlDbType.Bit);
            cmd.Parameters.Add("@NewItemTypeID", SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@NewAvgValue", SqlDbType.Decimal);
            cmd.Parameters.Add("@NewQtyOnHand", SqlDbType.Int);
            cmd.Parameters.Add("@NewQtyReserved", SqlDbType.Int);
            cmd.Parameters["@ItemID"].Value = oldItem.ItemID;
            cmd.Parameters["@OldWeight"].Value = oldItem.Weight;
            cmd.Parameters["@OldFragile"].Value = oldItem.IsFragile;
            cmd.Parameters["@OldItemTypeID"].Value = oldItem.ItemTypeID;
            cmd.Parameters["@OldAvgValue"].Value = oldItem.AvgValue != null ? oldItem.AvgValue : DBNull.Value;
            cmd.Parameters["@OldQtyOnHand"].Value = oldItem.QtyOnHand;
            cmd.Parameters["@OldQtyReserved"].Value = oldItem.QtyReserved != null ? oldItem.QtyReserved : DBNull.Value;
            cmd.Parameters["@NewWeight"].Value = newItem.Weight;
            cmd.Parameters["@NewFragile"].Value = newItem.IsFragile;
            cmd.Parameters["@NewItemTypeID"].Value = newItem.ItemTypeID;
            cmd.Parameters["@NewAvgValue"].Value = newItem.AvgValue != null ? newItem.AvgValue : DBNull.Value;
            cmd.Parameters["@NewQtyOnHand"].Value = newItem.QtyOnHand;
            cmd.Parameters["@NewQtyReserved"].Value = newItem.QtyReserved != null ? newItem.QtyReserved : DBNull.Value;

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
    }
}

