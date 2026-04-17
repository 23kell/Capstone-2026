using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 3/11/2026
         Summary: This Interface contains all of the methods relating to adding, deleting, and viewing Ship To logs
         Last Updated By: Camren Munn
         Last Updated: 3/11/2026
         What Was Changed: Initial Creation
         */
    public interface IShipToAccessor
    {
         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 3/11/2026
         Summary: This method defines the method for inserting a ship to log into the database using the 6 parameters of userID, streetAddress, city, state, zip, and notes
         Last Updated By: Camren Munn
         Last Updated: 3/11/2026
         What Was Changed: Initial Creation
         */
        int InsertShipToLog(string userID, string streetAddress, string city, string state, string zip, string notes);

         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 3/11/2026
         Summary: This method defines the method for deactivating a ship to log in the database
         Last Updated By: Camren Munn
         Last Updated: 3/11/2026
         What Was Changed: Initial Creation
         */
        int DeactivateShipToLog(ShipTo selectedShipToLog);

         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 3/11/2026
         Summary: This method defines the method for getting all ship to logs whos active bool is true and whos userID matches the current user
         Last Updated By: Camren Munn
         Last Updated: 3/11/2026
         What Was Changed: Initial Creation
         */
        List<ShipTo> SelectAllActiveShipToLogs(string userID);

        /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 3/24/2026
         Summary: This method defines the method for getting and changing the data of a ship to log
         Last Updated By: Camren Munn
         Last Updated: 3/24/2026
         What Was Changed: Initial Creation
         */
        public int UpdateShipToLog(ShipTo selectedShipToLog, ShipTo newShipToLog);

        /*                                                                
            <Summary>                                                         
            Creator: Camren Munn
            Created: 4/16/2026
            Summary: This method defines the method for getting a ship to log by its ID
            Last Updated By: Camren Munn
            Last Updated: 4/16/2026
            What Was Changed: Initial Creation
            */
        public ShipTo SelectShipToByID(int shipToID);

    }
}
