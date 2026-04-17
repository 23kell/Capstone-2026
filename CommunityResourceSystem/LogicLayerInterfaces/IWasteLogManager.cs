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
    Created: 2/12/2026
    Summary: This interface contains definitions for all methods relating to creating, deleting, and viewing waste logs
    Last Updated By: Camren Munn
    Last Updated: 2/12/2026
    What Was Changed: Initial Creation
    */
    public interface IWasteLogManager
    {

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/12/2026
        Summary: This method defines the logic involved in the creation of a new waste log using the following parameters of ItemID, ItemCount, and WasteReason
        Last Updated By: Camren Munn
        Last Updated: 2/12/2026
        What Was Changed: Initial Creation
        */
        int CreateWasteLog(string itemID, int itemCount, string wasteReason);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/12/2026
        Summary: This method defines the logic involved with deleting a waste log from the database
        Last Updated By: Camren Munn
        Last Updated: 2/12/2026
        What Was Changed: Initial Creation
        */
        int DeleteWasteLog(WasteLog selectedWasteLog);


         /*                                                                
         <Summary>
         Creator: Camren Munn
         Created: 2/27/2026
         Summary: This method defines the logic involved with editing a waste log
         Last Updated By: Camren Munn
         Last Updated: 2/27/2026
         What Was Changed: Initial Creation
         */

        int EditWasteLog(WasteLog selectedWasteLog, WasteLog newWasteLog);

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/12/2026
        Summary: This method defines the logic involved in retrieving all active waste logs from the database
        Last Updated By: Camren Munn
        Last Updated: 2/12/2026
        What Was Changed: Initial Creation
        */


        List<WasteLog> RetrieveAllActiveWasteLogs();

        /*                                                                
        <Summary>                                                         
        Creator: Camren Munn
        Created: 2/12/2026
        Summary: This method defines the logic involved with retrieving all Items with a QtyOnHand greater than 0 from the database
        Last Updated By: Camren Munn
        Last Updated: 2/12/2026
        What Was Changed: Initial Creation
        */
        List<Item> RetrieveAllItems();

        /*                                                                
       <Summary>                                                         
       Creator: Camren Munn
       Created: 3/13/2026
       Summary: This method defines the logic involved with retrieving a wastelog and its information by ID
       Last Updated By: Camren Munn
       Last Updated: 3/13/2026
       What Was Changed: Initial Creation
       */
        public WasteLog RetrieveWasteLogByID(int selectedWasteLogID);

    }
}
