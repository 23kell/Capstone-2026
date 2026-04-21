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
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 01/29/2026
    /// Summary: Provides methods for accessing Vehicles in
    ///          the database
    ///          
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class VehicleAccessor : IVehicleAccessor
    {

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Selects all active vehicles associated with
        ///          a specific userId. Returns a list of
        ///          type Vehicle
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<Vehicle> SelectActiveVehiclesByUserId(string userId)
        {
            List<Vehicle> vehicles = new List<Vehicle>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_active_vehicles_for_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = userId;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var vehicle = new Vehicle()
                    {
                        UserID = reader["UserID"].ToString(),
                        VehicleID = (int)reader["VehicleID"],
                        Make = reader["Make"].ToString(),
                        Model = reader["Model"].ToString(),
                        ModelYear = (int)reader["ModelYear"],
                        MaxCapacity = (int)reader["MaxCapacity"],
                        Accessible = (bool)reader["Accessible"],
                        Active = (bool)reader["Active"]
                    };

                    vehicles.Add(vehicle);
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
            return vehicles;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 02/5/2026
        /// Summary: Selects all inactive vehicles associated with
        ///          a specific userId. Returns a list of
        ///          type Vehicle
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<Vehicle> SelectInactiveVehiclesByUserId(string userId)
        {
            List<Vehicle> vehicles = new List<Vehicle>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_inactive_vehicles_for_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = userId;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var vehicle = new Vehicle()
                    {
                        UserID = reader["UserID"].ToString(),
                        VehicleID = (int)reader["VehicleID"],
                        Make = reader["Make"].ToString(),
                        Model = reader["Model"].ToString(),
                        ModelYear = (int)reader["ModelYear"],
                        MaxCapacity = (int)reader["MaxCapacity"],
                        Accessible = (bool)reader["Accessible"],
                        Active = (bool)reader["Active"]
                    };

                    vehicles.Add(vehicle);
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
            return vehicles;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 02/5/2026
        /// Summary: Inserts a new vehicle record.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int InsertVehicle(Vehicle vehicle)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_vehicle";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = vehicle.UserID;
            cmd.Parameters.Add("@Make", SqlDbType.NVarChar, 50).Value = vehicle.Make;
            cmd.Parameters.Add("@Model", SqlDbType.NVarChar, 100).Value = vehicle.Model;
            cmd.Parameters.Add("@ModelYear", SqlDbType.Int).Value = vehicle.ModelYear;
            cmd.Parameters.Add("@MaxCapacity", SqlDbType.Int).Value = vehicle.MaxCapacity;
            cmd.Parameters.Add("@Accessible", SqlDbType.Bit).Value = vehicle.Accessible;


            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 02/5/2026
        /// Summary: Sets a vehicle record as inactive.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int DeactivateVehicle(Vehicle vehicle)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_vehicle";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = vehicle.UserID;
            cmd.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.VehicleID;



            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }


        /// <summary>
        /// Creator: Blake Blong
        /// Created: 02/5/2026
        /// Summary: Sets a vehicle record as active.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int ActivateVehicle(Vehicle vehicle)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_activate_vehicle";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = vehicle.UserID;
            cmd.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.VehicleID;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 02/5/2026
        /// Summary: Updates all vehicle fields besides VehicleID and UserID
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int UpdateVehicle(Vehicle vehicle)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_vehicle";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50).Value = vehicle.UserID;
            cmd.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.VehicleID;
            cmd.Parameters.Add("@Make", SqlDbType.NVarChar, 50).Value = vehicle.Make;
            cmd.Parameters.Add("@Model", SqlDbType.NVarChar, 100).Value = vehicle.Model;
            cmd.Parameters.Add("@ModelYear", SqlDbType.Int).Value = vehicle.ModelYear;
            cmd.Parameters.Add("@MaxCapacity", SqlDbType.Int).Value = vehicle.MaxCapacity;
            cmd.Parameters.Add("@Accessible", SqlDbType.Bit).Value = vehicle.Accessible;
            cmd.Parameters.Add("@Active", SqlDbType.Bit).Value = vehicle.Active;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Initializes a new vehicle object and attempts to populate the properties using the 
        ///          procedure sp_select_vehicle_by_id.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public Vehicle SelectVehicleByID(int id)
        {
            Vehicle vehicle = new Vehicle();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_vehicle_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@VehicleID", SqlDbType.NVarChar, 50).Value = id;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    vehicle.UserID = reader["UserID"].ToString();
                    vehicle.VehicleID = (int)reader["VehicleID"];
                    vehicle.Make = reader["Make"].ToString();
                    vehicle.Model = reader["Model"].ToString();
                    vehicle.ModelYear = (int)reader["ModelYear"];
                    vehicle.MaxCapacity = (int)reader["MaxCapacity"];
                    vehicle.Accessible = (bool)reader["Accessible"];
                    vehicle.Active = (bool)reader["Active"];
                }
                else
                {
                    throw new ApplicationException("Vehicle not found.");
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
            return vehicle;
        }
    }
}

