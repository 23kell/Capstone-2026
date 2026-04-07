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

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: Inserts a sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: CreateSponsor Initial Creation.
        /// </summary>
        Sponsor CreateSponsor(Sponsor sponsor);

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: Updates a sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/02/2026
        /// Changes: Changed UpdateSponsor to be a bool rather than a Sponsor
        /// </summary>
        bool UpdateSponsor(Sponsor oldSponsor, Sponsor newSponsor);

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: Deactivates a sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: DeactivateSponsor Initial Creation.
        /// </summary>
        void DeactivateSponsor(string sponsorID);

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: Activates a sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: ActivateSponsor Initial Creation.
        /// </summary>
        void ActivateSponsor(string sponsorID);
    }
}
