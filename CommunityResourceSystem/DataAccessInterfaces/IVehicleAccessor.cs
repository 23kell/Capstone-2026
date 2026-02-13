using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    public interface IVehicleAccessor
    {
        public int InsertVehicle(Vehicle vehicle);
        public int DeactivateVehicle(Vehicle vehicle);
        public int ActivateVehicle(Vehicle vehicle);
        public int UpdateVehicle(Vehicle vehicle);
        List<Vehicle> SelectActiveVehiclesByUserId(string userId);
        List<Vehicle> SelectInactiveVehiclesByUserId(string userId);
    }
}
