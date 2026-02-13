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
    /// Summary: Connects to the database to access the ItemLocationType Table
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ItemLocationTypeDataAccess : IItemLocationTypeDataAccess
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-01-26
        /// Summary: Selects all ItemLocationTypes in the CommunityDb
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ItemLocationType> SelectItemLocationTypes()
        {
            List<ItemLocationType> results = new List<ItemLocationType>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_item_location_types";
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
                        results.Add(new ItemLocationType()
                        {
                            ItemLocationTypeID = reader.GetString(0),
                            Description = reader.GetString(1),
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
                conn.Close();
            }

            return results;
        }
    }
}
