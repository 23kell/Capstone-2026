using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 02/08/2026
    /// Summary: This interface contains methods that define the logic operations of sponsors.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 02/08/2026
    /// Changes: ISponsorManager Initial Creation.
    /// </summary>
    public interface ISponsorManager
    {
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/08/2026
        /// Summary: Retrieves all sponsors.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/08/2026
        /// Changes: GetSponsors Initial Creation.
        /// </summary>
        List<Sponsor> GetAllSponsors();

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: Retrieves a specified sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: GetSponsorByID Initial Creation.
        /// </summary>
        Sponsor GetSponsorByID(string sponsorid);
    }
}
