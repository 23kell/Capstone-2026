using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using LogicLayerInterfaces;
using DataDomain;
using Microsoft.Identity.Client;

namespace LogicLayer
{

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/11/2026
        Summary: This class provides Logic for Creating, viewing, and deleting Ship To Logs
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */

    public class ShipToManager : IShipToManager
    {
        private IShipToAccessor _shipToAccessor;

        public ShipToManager()
        {
            _shipToAccessor = new ShipToAccessor();
        }
        public ShipToManager(IShipToAccessor shipToAccessor)
        {
            _shipToAccessor = shipToAccessor;
        }

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/11/2026
        Summary: This method provides the Logic for Creating a ship to log
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */

        public int CreateShipToLog(string userID, string streetAddress, string city, string state, string zip, string? notes)
        {
            int rowsaffected = 0;
            try
            {
               rowsaffected = _shipToAccessor.InsertShipToLog(userID, streetAddress, city, state, zip, notes);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to create ship to log!", ex);
            }
            return rowsaffected;
        }

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/11/2026
        Summary: This method provides the Logic for deactivating a ship to log
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */
        public int DeactivateShipToLog(ShipTo selectedShipToLog)
        {
            int rowsaffected = 0;
            try
            {
                rowsaffected = _shipToAccessor.DeactivateShipToLog(selectedShipToLog);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to deactivate this ship to log!", ex);
            }
            return rowsaffected;
        }

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/11/2026
        Summary: This method provides the Logic for getting all ship to logs from the database
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */
        public List<ShipTo> GetAllActiveShipToLogs(string userID)
        {
            List<ShipTo> shipToLogs = new List<ShipTo>();

            try
            {
               shipToLogs = _shipToAccessor.SelectAllActiveShipToLogs(userID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to get all active ship to logs!", ex);
            }


            return shipToLogs ?? new List<ShipTo>();
        }

        /*                                                                
    <Summary>                                                         
    Creator: Camren Munn
    Created: 3/24/2026
    Summary: This method provides the Logic for updating a ship to log
    Last Updated By: Camren Munn
    Last Updated: 3/24/2026
    What Was Changed: Initial Creation
    */

        public int UpdateShipToLog(ShipTo selectedShipToLog, ShipTo newShipToLog)
        {
            int rowsaffected = 0;

            try
            {
                rowsaffected = _shipToAccessor.UpdateShipToLog(selectedShipToLog, newShipToLog);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to process update of this ship to log!", ex);
            }

            return rowsaffected;
        }

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 4/16/2026
        Summary: This method provides the Logic for getting a ship to log by its ID.
        Last Updated By: Camren Munn
        Last Updated: 4/16/2026
        What Was Changed: Initial Creation
        */
        public ShipTo GetShipToByiD(int shipToID)
        {
            ShipTo selectedShipTo = new ShipTo();

            try
            {
                selectedShipTo = _shipToAccessor.SelectShipToByID(shipToID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to get all active ship to logs!", ex);
            }


            return selectedShipTo ?? new ShipTo();
        }
    }
}
