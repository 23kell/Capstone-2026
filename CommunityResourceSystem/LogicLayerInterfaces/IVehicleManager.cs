using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    public interface IVehicleManager
    {
        bool AddVehicle(Vehicle vehicle);
        bool RemoveVehicle(Vehicle vehicle);
        bool ActivateVehicle(Vehicle vehicle);
        bool EditVehicle(Vehicle vehicle);
        List<Vehicle> GetActiveVehiclesByUserId(string userId);
        List<Vehicle> GetInactiveVehiclesByUserId(string userId);

    }
}
