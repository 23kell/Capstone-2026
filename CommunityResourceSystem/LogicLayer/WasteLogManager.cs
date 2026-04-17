using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using LogicLayerInterfaces;
using DataDomain;

namespace LogicLayer
{
    /*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 2/12/2026
Summary: This class provides Logic for Creating, viewing, and deleting Waste Logs
Last Updated By: Camren Munn
Last Updated: 2/12/2026
What Was Changed: Initial Creation
*/
    public class WasteLogManager : IWasteLogManager
    {


        private IWasteLogAccessor _WasteLogAccessor;

        public WasteLogManager()
        {

            _WasteLogAccessor = new WasteLogAccessor();
        }

        public WasteLogManager(IWasteLogAccessor WasteLogAccessor)
        {
            _WasteLogAccessor = WasteLogAccessor;
        }


                                                                        
        ///<Summary>                                                         
        ///Creator: Camren Munn
        ///Created: 2/12/2026
        ///Summary: This method provides the logic to delete a waste log using the accessor and being used by the Presentation Layer
        ///Last Updated By: Camren Munn
        ///Last Updated: 2/12/2026
        ///What Was Changed: Initial Creation

        public int DeleteWasteLog(WasteLog selectedWasteLog)
        {
            int rowsAffected = 0;

            try
            {
                rowsAffected = _WasteLogAccessor.DeleteWasteLog(selectedWasteLog);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to delete WasteLog!", ex);

            }

            return rowsAffected;
        }

        /*                                                                
        <Summary>                                                         
         Creator: Camren Munn
         Created: 2/12/2026
         Summary: This method provides the logic to Create a waste log using the accessor and being used by the Presentation Layer
         Last Updated By: Camren Munn
         Last Updated: 2/12/2026
         What Was Changed: Initial Creation
         */
        public int CreateWasteLog(string itemID, int itemCount, string wasteReason)
        {
            int rowsAffected = 0;
            try
            {
                rowsAffected = _WasteLogAccessor.InsertWasteLog(itemID, itemCount, wasteReason);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to create WasteLog!", ex);
            }
            return rowsAffected;
        }

        /*                                                                
        <Summary>                                                         
         Creator: Camren Munn
         Created: 2/27/2026
         Summary: This method provides the logic for editing a waste log using a selected waste
         Last Updated By: Camren Munn
         Last Updated: 2/27/2026
         What Was Changed: Initial Creation
         */

        public int EditWasteLog(WasteLog selectedWasteLog,WasteLog newWasteLog)
        {
            int rowsAffected = 0;
            try
            {
                rowsAffected = _WasteLogAccessor.EditWasteLog(selectedWasteLog, newWasteLog);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to edit waste log ", ex);
            }


            return rowsAffected;
        }

        /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 2/12/2026
         Summary: This method is used to retrieve all of the active waste logs in the database to fill out the Datagrid for viewing waste logs
         Last Updated By: Camren Munn
         Last Updated: 2/12/2026
         What Was Changed: Initial Creation
         */
        public List<WasteLog> RetrieveAllActiveWasteLogs()
        {
            List<WasteLog> wasteLogs = null;
            try
            {
                wasteLogs = _WasteLogAccessor.SelectAllActiveWasteLogs();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve Waste Logs!", ex);
            }
            return wasteLogs;
        }

        /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 2/12/2026
         Summary: This method retrieves all items with a QTYOnHand that is greater than 0 in order to fill out a dropdown list of items to select when creating a waste log
         Last Updated By: Camren Munn
         Last Updated: 2/12/2026
         What Was Changed: Initial Creation
         */
        public List<Item> RetrieveAllItems()
        {
            List<Item> items = null;
            try
            {
                items = _WasteLogAccessor.GetAllItems();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve Items!", ex);
            }
            return items;
        }

        /*                                                                
         <Summary>                                                         
         Creator: Camren Munn
         Created: 3/13/2026
         Summary: This method retrieves a wastelog by its ID
         Last Updated By: Camren Munn
         Last Updated: 3/13/2026
         What Was Changed: Initial Creation
         */

        public WasteLog RetrieveWasteLogByID(int selectedWasteLogID)
        {
            WasteLog wastelog = null;
            try
            {
                wastelog = _WasteLogAccessor.SelectWasteLogByID(selectedWasteLogID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to retrieve Waste Log!", ex);
            }

            return wastelog;
        }
    }
}
