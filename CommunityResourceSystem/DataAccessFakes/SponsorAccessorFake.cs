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
        /// Creator: Ryav VandenBerg
        /// Created: 02/08/2026
        /// Summary: This class uses fake sponsor data to return a list of sponsors.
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
        /// Creator: Ryav VandenBerg
        /// Created: 02/13/2026
        /// Summary: This class uses fake sponsor data to return a specific sponsor.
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
    }
}
