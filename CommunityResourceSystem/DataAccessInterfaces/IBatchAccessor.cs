using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Asle Hagen 
    /// Created: 2/12/2026
    /// Summary: Interface for Batch Accessor
    /// Last Updated By: Asle Hagen
    /// Last Updated: 2/12/2026
    /// What was Changed: Initial Creation
    /// </summary>
    public interface IBatchAccessor
    {
        public List<PerishableBatch> GetAllPerishableBatches();
        public List<PerishableBatch> GetPerishableBatchesByType(string perishableItemTypeID);
    }
}
