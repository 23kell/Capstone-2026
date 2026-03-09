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
    /// Creator: Mohmed Ahmed
    /// Created: 03/02/2026
    /// Summary: This class implements the IShipperAccessor interface f
    ///          or database operations.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/02/2026
    /// Changes: ShipperAccessor Initial creation.
    /// </summary>
    public class ShipperAccessor : IShipperAccessor
    {
        public int ActivateShipper(int shipperId)
        {
            throw new NotImplementedException();
        }

        public int DeactivateShipper(int shipperId)
        {
            throw new NotImplementedException();
        }

        public int InsertShipper(Shipper shipper)
        {
            throw new NotImplementedException();
        }

        public List<Shipper> SelectActiveShippers(bool isActive = true)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/02/2026
        /// Summary: This method retrieves all shippers from the database 
        ///          using the sp_select_all_shippers stored procedure.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/02/2026
        /// Changes: SelectAllShippers Initial creation.
        /// </summary>
        public List<Shipper> SelectAllShippers()
        {
            List<Shipper> shippers = new List<Shipper>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_shippers";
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
                        shippers.Add(new Shipper()
                        {
                            ShipperID = reader.GetInt32(0),
                            ShipperName = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        });
                    }
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return shippers;
        }

        public int UpdateShipper(Shipper newShipper, Shipper oldShipper)
        {
            throw new NotImplementedException();
        }
    }
}