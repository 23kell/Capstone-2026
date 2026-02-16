using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 02/08/2026
    /// Summary: This interface contains methods for accessing and viewing sponsor data.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 02/08/2026
    /// Changes: ISponsorAccessor Initial Creation.
    /// </summary>
    public interface ISponsorAccessor
    {
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/08/2026
        /// Summary: This method calls sp_select_sponsors and returns a list of sponsors.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/08/2026
        /// Changes: SelectSponsors Initial Creation.
        /// </summary>
        List<Sponsor> SelectAllSponsors();
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/12/2026
        /// Summary: This method calls sp_select_sponsor_by_id and returns a specified sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/12/2026
        /// Changes: SelectSponsorByID Initial Creation.
        /// </summary>
        Sponsor SelectSponsorByID(string sponsorid);
    }
}
