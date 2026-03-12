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
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method calls sp_insert_sponsor and adds a new Sponsor to the Sponsor table.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: InsertSponsor Initial Creation.
        /// </summary>
        string InsertSponsor(Sponsor sponsor);
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method calls sp_update_sponsor and updates an existing Sponsor in the Sponsor table.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: UpdateSponsor Initial Creation.
        /// </summary>
        int UpdateSponsor(Sponsor oldSponsor, Sponsor newSponsor);
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method calls sp_deactivate_sponsor and sets the Active field of a specified sponsor to false
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: DeactivateSponsor Initial Creation.
        /// </summary>
        int DeactivateSponsor(string sponsorID);
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method calls sp_activate_sponsor and sets the Active field of a specified sponsor to true
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: ActivateSponsor Initial Creation.
        /// </summary>
        int ActivateSponsor(string sponsorID);
    }
}
