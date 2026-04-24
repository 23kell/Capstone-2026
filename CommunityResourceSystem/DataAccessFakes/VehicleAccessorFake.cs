using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessInterfaces;
using Microsoft.IdentityModel.Tokens;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 01/29/2026
    /// Summary: Provides fake Vehicle objects for testing. Interacts
    ///          with the IVehicleAccessor. 
    /// 
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class VehicleAccessorFake : IVehicleAccessor
    {
        List<Vehicle> _vehicles = new List<Vehicle>();

        public VehicleAccessorFake()
        {
            _vehicles.Add(new Vehicle()
            {
                VehicleID = 100,
                UserID = "a1",
                Make = "Volvo",
                Active = true
            });
            _vehicles.Add(new Vehicle()
            {
                VehicleID = 101,
                UserID = "a1",
                Make = "Subaru",
                Active = true
            });
            _vehicles.Add(new Vehicle()
            {
                VehicleID = 102,
                UserID = "a2",
                Active = true
            });
            _vehicles.Add(new Vehicle()
            {
                VehicleID = 103,
                UserID = "a1",
                Make = "BMW",
                Active = true
            });
            _vehicles.Add(new Vehicle()
            {
                VehicleID = 104,
                UserID = "a1",
                Make = "Toyota",
                Active = false
            });
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Adds a vehicle record to fake list.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int InsertVehicle(Vehicle vehicle)
        {
            if (vehicle.UserID == null ||
                vehicle.Model == null ||
                vehicle.Make == null ||
                vehicle.MaxCapacity == null)
            {
                throw new ArgumentException("Vehicle not added!");
            }

            int result = 0;

            try
            {
                _vehicles.Add(vehicle);
                result = 1;
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Vehicle not added!");
            }
            return result;
        }

        public int DeactivateVehicle(Vehicle vehicle)
        {
            int result = 0;

            var foundVehicle = _vehicles.FirstOrDefault(v =>
                v.VehicleID == vehicle.VehicleID &&
                v.UserID == vehicle.UserID);

            if (foundVehicle != null)
            {
                foundVehicle.Active = false;
                result = 1;
            }

            return result;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Loops through the list of fake Vehicles and
        ///          checks for a matching UserId.
        ///          If found, sets active status and returns 1.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int ActivateVehicle(Vehicle vehicle)
        {
            int result = 0;

            var foundVehicle = _vehicles.FirstOrDefault(v =>
                v.VehicleID == vehicle.VehicleID &&
                v.UserID == vehicle.UserID);

            if (foundVehicle != null)
            {
                foundVehicle.Active = true;
                result = 1;
            }

            return result;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Loops through the list of fake Vehicles and
        ///          checks for a matching UserId and active status. 
        ///          If found, adds it to the list and returns the list.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int UpdateVehicle(Vehicle vehicle)
        {
            int result = 0;

            var foundVehicle = _vehicles.FirstOrDefault(v =>
                v.VehicleID == vehicle.VehicleID &&
                v.UserID == vehicle.UserID);

            if (foundVehicle != null)
            {
                foundVehicle.Make = vehicle.Make;
                foundVehicle.Model = vehicle.Model;
                foundVehicle.ModelYear = vehicle.ModelYear;
                foundVehicle.MaxCapacity = vehicle.MaxCapacity;
                foundVehicle.Accessible = vehicle.Accessible;
                foundVehicle.Active = vehicle.Active;
            }

            return result;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Loops through the list of fake Vehicles and
        ///          checks for a matching UserId and active status. 
        ///          If found, adds it to the list and returns the list.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<Vehicle> SelectActiveVehiclesByUserId(string userId)
        {
            List<Vehicle> vehicles = new List<Vehicle>();

            foreach (Vehicle vehicle in _vehicles)
            {
                if (vehicle.UserID == userId
                    && vehicle.Active)
                {
                    vehicles.Add(vehicle);
                }
            }
            if (vehicles.IsNullOrEmpty())
            {
                throw new ArgumentException("No active vehicles found!");
            }
            return vehicles;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Loops through the list of fake Vehicles and
        ///          checks for a matching UserId and inactive status. 
        ///          If found, adds it to the list and returns the list.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<Vehicle> SelectInactiveVehiclesByUserId(string userId)
        {
            List<Vehicle> vehicles = new List<Vehicle>();

            foreach (Vehicle vehicle in _vehicles)
            {
                if (vehicle.UserID == userId
                    && !vehicle.Active)
                {
                    vehicles.Add(vehicle);
                }
            }
            if (vehicles.IsNullOrEmpty())
            {
                throw new ArgumentException("No inactive vehicles found!");
            }
            return vehicles;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 01/29/2026
        /// Summary: Loops through the list of fake Vehicles and
        ///          checks for a matching VehicleID. 
        ///          If found, returns the vehicle.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public Vehicle SelectVehicleByID(int id)
        {
            Vehicle foundVehicle = null;

            foreach (Vehicle v in _vehicles)
            {
                if (v.VehicleID == id)
                {
                    foundVehicle = v;
                }
            }
            if (foundVehicle == null)
            {
                throw new ArgumentException("Vehicle not found!");
            }
            return foundVehicle;
        }
    }
}

