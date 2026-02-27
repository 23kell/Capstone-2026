using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
   
      /// <Summary>
      /// Creator: Asle Hagen
      /// Created: 01/29/2026
      /// Summary: Item Accessor class to access item database stored procedures
      /// Last Updated By: Asle Hagen 
      /// Last Updated: 02/12/2026 
      /// What Was Changed: Moved GetAllPerishableBatches to BatchAccessor.
      /// <Summary>
   
    public class ItemAccessor : IItemAccessor
    {
       

        /// <Summary>
        /// Creator: Asle Hagen
        /// Created: 01/29/2026
        /// Summary: Method to get all items from the database
        /// Last Updated By: Asle Hagen 
        /// Last Updated: 02/06/2026 
        /// What Was Changed: Changing item image to get byte[] instead of nvarchar to properly hold image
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
                            Weight = (double)reader.GetDecimal(3),
                            IsFragile = reader.GetBoolean(4),
                            AvgValue = reader.IsDBNull(5) ? 0.0 : (double)reader.GetDecimal(5),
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



        
    }
}

