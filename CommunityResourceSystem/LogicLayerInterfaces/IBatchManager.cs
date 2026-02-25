using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{

    ///   <Summary>
    ///   Creator: Asle Hagen
    ///   Created: 02/12/2026
    ///   Summary: Batch Interface class to access batch methods
    ///   Last Updated By: Asle Hagen 
    ///   Last Updated: 02/12/2026 
    ///   What Was Changed: Inital Creation 
    ///   <Summary>

    public interface IBatchManager
    {
        public List<PerishableBatch> GetAllPerishableBatches();
        public List<PerishableBatch> GetPerishableBatchesByType(string perishableItemTypeID);
    }
}
