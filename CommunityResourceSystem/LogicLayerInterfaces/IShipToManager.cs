using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /*                                                                
   <Summary>                                                         
   Creator: Camren Munn
   Created: 3/11/2026
   Summary: This interface contains definitions for all methods relating to creating, deleting, and viewing ship to logs
   Last Updated By: Camren Munn
   Last Updated: 3/11/2026
   What Was Changed: Initial Creation
   */
    public interface IShipToManager
    {
        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/11/2026
        Summary: This method defines the logic involved in the creation of a new ship to log using the following parameters of userID, streetAddress, city, state, zip, and notes
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */
        int CreateShipToLog(string userID, string streetAddress, string city, string state, string zip, string? notes);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/11/2026
        Summary: This method defines the logic involved in the deactivation of a ship to log using a selected ship to log from a datagrid
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */
        int DeactivateShipToLog(ShipTo selectedShipToLog);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/11/2026
        Summary: This method defines the logic involved in the retrieval of all active ship to logs
        Last Updated By: Camren Munn
        Last Updated: 3/11/2026
        What Was Changed: Initial Creation
        */
        List<ShipTo> GetAllActiveShipToLogs(string userID);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 3/24/2026
        Summary: This method defines the logic involved in updating a ship to log
        Last Updated By: Camren Munn
        Last Updated: 3/24/2026
        What Was Changed: Initial Creation
        */
        public int UpdateShipToLog(ShipTo selectedShipToLog, ShipTo newShipToLog);

        /*                                                                
       <Summary>                                                         
       Creator: Camren Munn
       Created: 4/16/2026
       Summary: This method defines the logic involved in the retrieval of a ship to log by its ID
       Last Updated By: Camren Munn
       Last Updated: 4/16/2026
       What Was Changed: Initial Creation
       */
        public ShipTo GetShipToByiD(int shipToID);

    }
}
