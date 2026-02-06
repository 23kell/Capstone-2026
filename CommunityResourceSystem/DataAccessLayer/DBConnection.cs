using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/28/2026
    /// Summary: This class provides a method for creating and returning
    ///          SQL database connections used throughout the data access layer.
    /// Last updated by:
    /// Last updated: 
    /// Changes: DBConnection Initial Creation.
    /// </summary>
    internal class DBConnection
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method creates and returns a new SqlConnection object
        ///          using connection string.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetConnection Initial Creation.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            SqlConnection conn = null;

            string connectionString = "Data Source=GABETHEMEH\\SQL;Initial Catalog=TestProceduresCapstone;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
            conn = new SqlConnection(connectionString);

            return conn;
        }
    }
}
