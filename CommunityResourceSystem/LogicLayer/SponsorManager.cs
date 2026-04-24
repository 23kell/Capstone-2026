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
        /// Created: 03/03/2026
        /// Summary: This method is used to activate a specified sponsor in the database.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: ActivateSponsor Initial Creation.
        /// </summary>
        public void ActivateSponsor(string sponsorID)
        {
            try
            {
                if (string.IsNullOrEmpty(sponsorID))
                {
                    throw new ArgumentNullException(nameof(sponsorID), "Sponsor ID cannot be null or empty");
                }
                var sponsor = _sponsorAccessor.SelectSponsorByID(sponsorID);
                ///Credit for this if statement goes to Edward McKeown
                if (sponsor.Active)
                {
                    throw new InvalidOperationException($"Sponsor '{sponsor.Name}' (ID: {sponsorID}) is already active");
                }

                int rowsAffected = _sponsorAccessor.ActivateSponsor(sponsorID);
                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException($"Failed to activate sponsor '{sponsor.Name}' (ID: {sponsorID}). No records were updated.");
                }
                else if (rowsAffected > 1)
                {
                    throw new InvalidOperationException($"Failed to activate sponsor '{sponsor.Name}' (ID: {sponsorID}). Multiple records were updated.");
                }
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot activate sponsor.", ex);
            }
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method is used to create a new sponsor in the database and return the created sponsor with its new ID.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: CreateSponsor Initial Creation.
        /// </summary>
        public Sponsor CreateSponsor(Sponsor sponsor)
        {
            try
            {
                if (sponsor == null)
                {
                    throw new ArgumentNullException(nameof(sponsor), "Sponsor cannot be null");
                }

                string sponsorID = _sponsorAccessor.InsertSponsor(sponsor);
                if (string.IsNullOrEmpty(sponsorID))
                {
                    throw new InvalidOperationException("Failed to create sponsor. Database insert cancelled.");
                }

                return _sponsorAccessor.SelectSponsorByID(sponsorID);
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot create sponsor.", ex);
            }
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method is used to deactivate a specified sponsor in the database.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: DeactivateSponsor Initial Creation.
        /// </summary>
        public void DeactivateSponsor(string sponsorID)
        {
            try
            {
                if (string.IsNullOrEmpty(sponsorID))
                {
                    throw new ArgumentNullException(nameof(sponsorID), "Sponsor ID cannot be null or empty");
                }
                var sponsor = _sponsorAccessor.SelectSponsorByID(sponsorID);
                ///Credit for this if statement goes to Edward McKeown
                if (!sponsor.Active)
                {
                    throw new InvalidOperationException($"Sponsor '{sponsor.Name}' (ID: {sponsorID}) is already deactivated");
                }

                int rowsAffected = _sponsorAccessor.DeactivateSponsor(sponsorID);
                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException($"Failed to deactivate sponsor '{sponsor.Name}' (ID: {sponsorID}). No records were updated.");
                }
                else if (rowsAffected > 1)
                {
                    throw new InvalidOperationException($"Failed to deactivate sponsor '{sponsor.Name}' (ID: {sponsorID}). Multiple records were updated.");
                }
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot deactivate sponsor.", ex);
            }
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

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: This method is used to update a specified sponsor in the database and return the updated sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: Changed UpdateSponsor to be a bool rather than a Sponsor.
        /// </summary>
        public bool UpdateSponsor(Sponsor oldSponsor, Sponsor newSponsor)
        {
            try
            {
                if (oldSponsor == null)
                {
                    throw new ArgumentNullException(nameof(oldSponsor),
                        "Original provider object cannot be null");
                }

                if (newSponsor == null)
                {
                    throw new ArgumentNullException(nameof(newSponsor),
                        "Updated provider object cannot be null");
                }

                if (oldSponsor.SponsorID != newSponsor.SponsorID)
                {
                    throw new ArgumentException("Sponor IDs do not match.");
                }

                int rowsAffected = _sponsorAccessor.UpdateSponsor(oldSponsor, newSponsor);
                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException("No records were updated. Update failed.");
                }
                else if (rowsAffected > 1)
                {
                    throw new InvalidOperationException("Multiple records were updated. Update failed.");
                }
                return true;
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot update sponsor.", ex);
            }
        }
    }
}
