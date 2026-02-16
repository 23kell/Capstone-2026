using LogicLayerInterfaces;
using DataDomain;
using DataAccessInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using Microsoft.IdentityModel.Tokens;

namespace LogicLayer
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 02/08/2026
    /// Summary: This class contains methods that define the logic operations of sponsors.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 02/08/2026
    /// Changes: SponsorManager Initial Creation.
    /// </summary>
    public class SponsorManager : ISponsorManager
    {
        private ISponsorAccessor _sponsorAccessor;
        public SponsorManager()
        {
            _sponsorAccessor = new SponsorAccessor();
        }
        public SponsorManager(ISponsorAccessor sponsorAccessor)
        {
            _sponsorAccessor = sponsorAccessor;
        }
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/08/2026
        /// Summary: This method is used to retieve a list of all sponsors
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/08/2026
        /// Changes: GetAllSponsors Initial Creation.
        /// </summary>
        public List<Sponsor> GetAllSponsors()
        {
            List<Sponsor> sponsors = null;

            try
            {
                sponsors = _sponsorAccessor.SelectAllSponsors();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Cannot retrieve sponsors.", ex);
            }

            return sponsors;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: This method is used to retieve a specified sponsor
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: GetSponsorByID Initial Creation.
        /// </summary>
        public Sponsor GetSponsorByID(string sponsorid)
        {
            Sponsor sponsors = null;
            try
            {
                sponsors = _sponsorAccessor.SelectSponsorByID(sponsorid);
            }
            catch (ArgumentNullException anex)
            {
                throw new ArgumentNullException("SponsorID not found", anex);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Cannot retrieve sponsor", ex);
            }
            return sponsors;
        }
    }
}
