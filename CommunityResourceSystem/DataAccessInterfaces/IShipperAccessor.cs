using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/04/2026
    /// Summary: This interface contains methods for accessing shipper-related data.
    /// Last updated by: Cameron Bredberg
    /// Last Updated: 04/23/2026
    /// Changes: Removed unsused methods
    /// </summary>
    public interface IShipperAccessor
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method defines retrieving all shipper objects.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: SelectAllShippers Initial Creation.
        /// </summary>
        List<Shipper> SelectAllShippers();

    }
}