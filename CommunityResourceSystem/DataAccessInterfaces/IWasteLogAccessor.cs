using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 2/6/2026
         Summary: This Interface contains all of the methods relating to adding, deleting, and viewing waste logs
         Last Updated By: Camren Munn
         Last Updated: 2/6/2026
         What Was Changed: Initial Creation
         */
    public interface IWasteLogAccessor
    {
         /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 2/12/2026
         Summary: This method defines the method for inserting a waste log into the database using the three parameters of ItemID, ItemCount, and WasteReason
         Last Updated By: Camren Munn
         Last Updated: 2/12/2026
         What Was Changed: Initial Creation
         */
        int InsertWasteLog(string itemID, int itemCount, string wasteReason);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/12/2026
        Summary: This method defines the method for deleting a waste log from the database
        Last Updated By: Camren Munn
        Last Updated: 2/12/2026
        What Was Changed: Initial Creation
        */
        int DeleteWasteLog(WasteLog selectedWasteLog);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/27/2026
        Summary: This method defines the method for editing a waste log from the database
        Last Updated By: Camren Munn
        Last Updated: 2/27/2026
        What Was Changed: Initial Creation
        */

        int EditWasteLog(WasteLog selectedWasteLog, WasteLog newWasteLog);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/12/2026
        Summary: This method defines the retrieval of all active waste logs
        Last Updated By: Camren Munn
        Last Updated: 2/12/2026
        What Was Changed: Initial Creation
        */
        List<WasteLog> SelectAllActiveWasteLogs();

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/12/2026
        Summary: This method defines the retrieval of all Items with a QtyOnHand greater than 0 
        Last Updated By: Camren Munn
        Last Updated: 2/12/2026
        What Was Changed: Initial Creation
        */
        List<Item> GetAllItems();

        /*                                                                
          <Summary>                                                         
          Creator: Camren Munn
          Created: 3/13/2026
          Summary: This method defines the retrieval of a wastelog's information by ID number.
          Last Updated By: Camren Munn
          Last Updated: 3/13/2026
          What Was Changed: Initial Creation
          */
        public WasteLog SelectWasteLogByID(int selectedWasteLogID);


    }
}
