using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessInterfaces;
using DataAccessLayer;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 01/29/2026
    /// Summary: Provides methods for accessing interacting with the 
    ///          IVehicleAccessor interface
    ///          
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class VehicleManager : IVehicleManager
    {
        private IVehicleAccessor _vehicleAccessor;

        public VehicleManager()
        {
            _vehicleAccessor = new VehicleAccessor();
        }

        public VehicleManager(IVehicleAccessor vehicleAccessor)
        {
            _vehicleAccessor = vehicleAccessor;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Calls the vehicle accessor and attempts to insert vehicle.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool AddVehicle(Vehicle vehicle)
        {
            try
            {
                return _vehicleAccessor.InsertVehicle(vehicle) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Calls the vehicle accessor and attempts to deactivate vehicle.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool RemoveVehicle(Vehicle vehicle)
        {
            try
            {
                return _vehicleAccessor.DeactivateVehicle(vehicle) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Calls the vehicle accessor and attempts to activate vehicle.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool ActivateVehicle(Vehicle vehicle)
        {
            try
            {
                return _vehicleAccessor.ActivateVehicle(vehicle) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Calls the vehicle accessor and attempts to edit vehicle.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool EditVehicle(Vehicle vehicle)
        {
            try
            {
                return _vehicleAccessor.UpdateVehicle(vehicle) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Returns a list of active Vehicles matching the 
        ///          supplied userId
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<Vehicle> GetActiveVehiclesByUserId(string userId)
        {
            List<Vehicle> vehicles = null;

            try
            {
                vehicles = _vehicleAccessor.SelectActiveVehiclesByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No active vehicles found!", ex);
            }

            return vehicles;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Returns a list of inactive Vehicles matching the 
        ///          supplied userId
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<Vehicle> GetInactiveVehiclesByUserId(string userId)
        {
            List<Vehicle> vehicles = null;

            try
            {
                vehicles = _vehicleAccessor.SelectInactiveVehiclesByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No inactive vehicles found!", ex);
            }

            return vehicles;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/10/2026
        /// Summary: Returns a single vehicle matching the supplied id
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public Vehicle GetVehicleByID(int id)
        {
            Vehicle vehicle = null;

            try
            {
                vehicle = _vehicleAccessor.SelectVehicleByID(id);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No vehicles found for vehcicle ID.", ex);
            }

            return vehicle;
        }
    }

}
