using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessInterfaces;

namespace DataAccessFakes
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 02/08/2026
    /// Summary: This class creates fake data used for testing sponsor functionality.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 02/08/2026
    /// Changes: SponsorAccessorFake Initial Creation.
    /// </summary>
    public class SponsorAccessorFake : ISponsorAccessor
    {
        private List<Sponsor> _sponsors = new List<Sponsor>();

        public SponsorAccessorFake()
        {
            _sponsors.Add(new Sponsor()
            {
                SponsorID = "10101010-1010-1010-1010-101010101010",
                UserID = "11111111-1111-1111-1111-111111111111",
                Name = "FakeFoundation",
                Active = true,
                ContactPerson = "John Smith",
                ContactEmail = "jsmith@fakemail.com",
                ContactPhone = "1111111110",
                Description = "",
                Notes = ""
            });
            _sponsors.Add(new Sponsor()
            {
                SponsorID = "98989898-9898-9898-9898-989898989898",
                UserID = "22222222-2222-2222-2222-222222222222",
                Name = "RealFoundation",
                Active = false,
                ContactPerson = "Jane Smith",
                ContactEmail = "jsmith@realmail.com",
                ContactPhone = "1111111101",
                Description = "",
                Notes = ""
            });
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method uses fake sponsor data to activate a specific sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: ActivateSponsor Initial Creation.
        /// </summary>
        public int ActivateSponsor(string sponsorID)
        {
            if (string.IsNullOrWhiteSpace(sponsorID))
            {
                throw new ArgumentNullException(nameof(sponsorID), "Sponsor ID cannot be null or empty.");
            }

            var sponsor = _sponsors.FirstOrDefault(s => s.SponsorID == sponsorID);
            if (sponsor == null)
            {
                throw new ApplicationException("Sponsor not found.");
            }

            if (sponsor.Active)
            {
                return 0;
            }

            sponsor.Active = true;
            return 1;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method uses fake sponsor data to deactivate a specific sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: DeactivateSponsor Initial Creation.
        /// </summary>
        public int DeactivateSponsor(string sponsorID)
        {
            if (string.IsNullOrWhiteSpace(sponsorID))
            {
                throw new ArgumentNullException(nameof(sponsorID), "Sponsor ID cannot be null or empty.");
            }

            var sponsor = _sponsors.FirstOrDefault(s => s.SponsorID == sponsorID);
            if (sponsor == null)
            {
                throw new ApplicationException("Sponsor not found.");
            }

            if (!sponsor.Active)
            {
                return 0;
            }

            sponsor.Active = false;
            return 1;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method uses fake sponsor data to insert a new sponsor. 
        ///          It checks for null values and required fields before adding the sponsor to the list.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: InsertSponsor Initial Creation.
        /// </summary>
        public string InsertSponsor(Sponsor sponsor)
        {
            if (sponsor == null)
            {
                throw new ArgumentNullException(nameof(sponsor), "Sponsor cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(sponsor.Name))
            {
                throw new ArgumentException("Sponsor name is required.");
            }

            string newSponsorID = Guid.NewGuid().ToString();
            sponsor.SponsorID = newSponsorID;
            sponsor.Active = true;

            _sponsors.Add(sponsor);
            return newSponsorID;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/08/2026
        /// Summary: This method uses fake sponsor data to return a list of sponsors.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/08/2026
        /// Changes: SelectAllSponsor Initial Creation.
        /// </summary>
        public List<Sponsor> SelectAllSponsors()
        {
            List<Sponsor> sponsors = new List<Sponsor>();
            foreach (var sponsor in _sponsors)
            {
              sponsors.Add(sponsor);
            
            }
            return sponsors;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: This method uses fake sponsor data to return a specific sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: SelectSponsorByID Initial Creation.
        /// </summary>
        public Sponsor SelectSponsorByID(string sponsorid)
        {
            if (string.IsNullOrWhiteSpace(sponsorid))
            {
                throw new ArgumentNullException("Please provide a sponsor.");
            }
            foreach (var sp in _sponsors)
            {
                if(sp.SponsorID.Equals(sponsorid))
                {
                    return sp;
                }
            }
            throw new ApplicationException("Sponsor not found");
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method uses fake sponsor data to update a specific sponsor. 
        ///          It checks for null values, verifies the sponsor exists, and checks for concurrent 
        ///          modifications before updating the sponsor's information.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: UpdateSponsor Initial Creation.
        /// </summary>
        public int UpdateSponsor(Sponsor oldSponsor, Sponsor newSponsor)
        {
            if (oldSponsor == null)
            {
                throw new ArgumentNullException(nameof(oldSponsor), "Old sponsor cannot be null.");
            }

            if (newSponsor == null)
            {
                throw new ArgumentNullException(nameof(newSponsor), "New sponsor cannot be null.");
            }

            var existingSponsor = _sponsors.FirstOrDefault(s => s.SponsorID == oldSponsor.SponsorID);
            if (existingSponsor == null)
            {
                throw new ApplicationException("Sponsor not found.");
            }

            if (!existingSponsor.Name.Equals(oldSponsor.Name) ||
                existingSponsor.Active != oldSponsor.Active ||
                !existingSponsor.ContactPerson.Equals(oldSponsor.ContactPerson) ||
                !existingSponsor.ContactEmail.Equals(oldSponsor.ContactEmail) ||
                !existingSponsor.ContactPhone.Equals(oldSponsor.ContactPhone))
            {
                throw new ApplicationException("Sponsor data has been modified by another user.");
            }

            existingSponsor.Name = newSponsor.Name;
            existingSponsor.UserID = newSponsor.UserID;
            existingSponsor.Active = newSponsor.Active;
            existingSponsor.ContactPerson = newSponsor.ContactPerson;
            existingSponsor.ContactEmail = newSponsor.ContactEmail;
            existingSponsor.ContactPhone = newSponsor.ContactPhone;
            existingSponsor.Description = newSponsor.Description;
            existingSponsor.Notes = newSponsor.Notes;
            existingSponsor.Image = newSponsor.Image;

            return 1;
        }
    }
}
