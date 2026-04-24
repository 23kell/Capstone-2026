using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 2026-04-05
    /// Summary: Interface to manage Vehicle objects
    /// Last Updated By: Blake Blong
    /// Last Updated: 2026-04-05
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IVehicleManager
    {
        bool AddVehicle(Vehicle vehicle);
        bool RemoveVehicle(Vehicle vehicle);
        bool ActivateVehicle(Vehicle vehicle);
        bool EditVehicle(Vehicle vehicle);
        Vehicle GetVehicleByID(int id);
        List<Vehicle> GetActiveVehiclesByUserId(string userId);
        List<Vehicle> GetInactiveVehiclesByUserId(string userId);

    }
}
