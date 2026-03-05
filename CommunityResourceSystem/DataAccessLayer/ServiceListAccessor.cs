using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/28/2026     
    /// Summary: Accessor for ServiceList to DB
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/28/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ServiceListAccessor : IServiceListAccessor
    {
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/28/2026     
        /// Summary: Insert a service list.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/28/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertServiceList(ServiceListVM serviceListVM)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_servicelist";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceName", serviceListVM.ServiceName);
            cmd.Parameters.AddWithValue("@ServiceDescription", serviceListVM.ServiceDescription);
            cmd.Parameters.AddWithValue("@ListingRequirements", serviceListVM.ListingRequirements);
            cmd.Parameters.AddWithValue("@WebsiteLink", serviceListVM.WebsiteLink);
            if (serviceListVM.Email == null)
            {
                // if c# object attribute is null then it is set to sql null, because c# null != sql null.
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Email", serviceListVM.Email);
            }

            if (serviceListVM.Phone == null)
            {

                cmd.Parameters.AddWithValue("@Phone", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Phone", serviceListVM.Phone);
            }
            cmd.Parameters.AddWithValue("@GeneralAvailability", serviceListVM.GeneralAvailability);

            // location info is optional this is done to handle that
            if (serviceListVM.USState == null
                    && serviceListVM.City == null
                    && serviceListVM.ZipCode == null
                    && serviceListVM.Address == null)
            {
                cmd.Parameters.AddWithValue("@USState", DBNull.Value);
                cmd.Parameters.AddWithValue("@City", DBNull.Value);
                cmd.Parameters.AddWithValue("@ZipCode", DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@USState", serviceListVM.USState);
                cmd.Parameters.AddWithValue("@City", serviceListVM.City);
                cmd.Parameters.AddWithValue("@ZipCode", serviceListVM.ZipCode);
                cmd.Parameters.AddWithValue("@Address", serviceListVM.Address);
            }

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
        /// Creator: Emilia Keller
        /// Created: 01/28/2026     
        /// Summary: Get a list of service list to display by active state.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/28/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> SelectActiveServiceLists(bool active = true)
        {
            List<ServiceListVM> _serviceListVMs = new List<ServiceListVM>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_servicelists_by_activation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Active", active);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    _serviceListVMs.Add(new ServiceListVM
                    {
                        ServiceListID = reader.GetInt32(0),
                        ServiceName = reader.GetString(1),
                        WebsiteLink = reader.GetString(2),
                        // below turnary operations check using sqldatareader method IsDBNull()
                        // if provided value is sql null then sets to not provided string or reader get string if not null.
                        Email = reader.IsDBNull(3) ? "N/A" : reader.GetString(3),
                        Phone = reader.IsDBNull(4) ? "N/A" : reader.GetString(4),
                    });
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
            return _serviceListVMs;
        }

        public List<ServiceListVM> SelectActiveServiceListsForFilter(bool active = true, bool location = false)
        {
            List<ServiceListVM> _serviceListVMs = new List<ServiceListVM>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_servicelists_by_activation_with_locations";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Active", active);
            cmd.Parameters.AddWithValue("@GetLocations", location);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                int fields = reader.FieldCount;
                while (reader.Read())
                {
                    _serviceListVMs.Add(new ServiceListVM
                    {
                        ServiceListID = reader.GetInt32(0),
                        ServiceName = reader.GetString(1),
                        ServiceDescription = reader.GetString(2),
                        ListingRequirements = reader.GetString(3),
                        WebsiteLink = reader.GetString(4),
                        // below turnary operations check using sqldatareader method IsDBNull()
                        // if provided value is sql null then sets to not provided string or reader get string if not null.
                        Email = reader.IsDBNull(5) ? "N/A" : reader.GetString(5),
                        Phone = reader.IsDBNull(6) ? "N/A" : reader.GetString(6),
                        GeneralAvailability = reader.GetString(7),
                        // if field count == 8, set to empty to avoid oob index exeption else set values fron database
                        City = fields == 8 ? "" : reader.GetString(8),
                        USState = fields == 8 ? "" : reader.GetString(9),
                        ZipCode = fields == 8 ? "" : reader.GetInt32(10).ToString(),
                        Address = fields == 8 ? "" : reader.GetString(11),
                    });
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
            return _serviceListVMs;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/07/2026     
        /// Summary: Get a service list full info by id.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ServiceListVM SelectServiceListDetails(int serviceListID)
        {

            ServiceListVM _serviceListVM = new ServiceListVM();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_servicelist_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceListID", serviceListID);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                // get how many fields are in the reader
                int fields = reader.FieldCount;
                while (reader.Read())
                {

                    _serviceListVM = (new ServiceListVM
                    {
                        ServiceListID = reader.GetInt32(0),
                        ServiceName = reader.GetString(1),
                        ServiceDescription = reader.GetString(2),
                        ListingRequirements = reader.GetString(3),
                        WebsiteLink = reader.GetString(4),
                        // below turnary operations check using sqldatareader method IsDBNull()
                        // if provided value is sql null then sets to not provided string or reader get string if not null.
                        Email = reader.IsDBNull(5) ? "" : reader.GetString(5),
                        Phone = reader.IsDBNull(6) ? "" : reader.GetString(6),
                        GeneralAvailability = reader.GetString(7),
                        // if field count == 8, set to empty to avoid oob index exeption else set values fron database
                        City = fields == 8 ? "" : reader.GetString(8),
                        USState = fields == 8 ? "" : reader.GetString(9),
                        ZipCode = fields == 8 ? "" : reader.GetInt32(10).ToString(),
                        Address = fields == 8 ? "" : reader.GetString(11),
                    });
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
            return _serviceListVM;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Data access de/reactivate for a service list to db.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int SetActivationOfAServiceList(int serviceListID, bool activate = false)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_set_activation_servicelist";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Active", activate);
            cmd.Parameters.AddWithValue("@ServiceListID", serviceListID);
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
        /// Creator: Emilia Keller
        /// Created: 02/07/2026     
        /// Summary: Data access method for updating a servicelist in the database.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        public int UpdateServiceList(int serviceListID, ServiceListVM serviceListVM)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_servicelist";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceListID", serviceListID);
            cmd.Parameters.AddWithValue("@ServiceName", serviceListVM.ServiceName);
            cmd.Parameters.AddWithValue("@ServiceDescription", serviceListVM.ServiceDescription);
            cmd.Parameters.AddWithValue("@ListingRequirements", serviceListVM.ListingRequirements);
            cmd.Parameters.AddWithValue("@WebsiteLink", serviceListVM.WebsiteLink);
            if (serviceListVM.Email == null)
            {
                // if c# object attribute is null then it is set to sql null, because c# null != sql null.
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Email", serviceListVM.Email);
            }

            if (serviceListVM.Phone == null)
            {

                cmd.Parameters.AddWithValue("@Phone", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Phone", serviceListVM.Phone);
            }
            cmd.Parameters.AddWithValue("@GeneralAvailability", serviceListVM.GeneralAvailability);

            // location info is optional this is done to handle that
            if (serviceListVM.USState == null
                    && serviceListVM.City == null
                    && serviceListVM.ZipCode == null
                    && serviceListVM.Address == null)
            {
                cmd.Parameters.AddWithValue("@USState", DBNull.Value);
                cmd.Parameters.AddWithValue("@City", DBNull.Value);
                cmd.Parameters.AddWithValue("@ZipCode", DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@USState", serviceListVM.USState);
                cmd.Parameters.AddWithValue("@City", serviceListVM.City);
                cmd.Parameters.AddWithValue("@ZipCode", serviceListVM.ZipCode);
                cmd.Parameters.AddWithValue("@Address", serviceListVM.Address);
            }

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
