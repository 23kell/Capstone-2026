using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 2026-04-10
    /// Summary: Interface for managing the database activity relating to user vehicles
    /// Last Updated By: Blake Blong
    /// Last Updated: 2026-04-10
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IVehicleAccessor
    {
        public int InsertVehicle(Vehicle vehicle);
        public int DeactivateVehicle(Vehicle vehicle);
        public int ActivateVehicle(Vehicle vehicle);
        public int UpdateVehicle(Vehicle vehicle);
        public Vehicle SelectVehicleByID(int id);
        public List<Vehicle> SelectActiveVehiclesByUserId(string userId);
        public List<Vehicle> SelectInactiveVehiclesByUserId(string userId);
    }
}

