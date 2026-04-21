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
    /// Created: 04/15/2026
    /// Summary: This class provides fake data access implementation for SectionUser methods for unit testing.
    /// Last updated by: Cooper Wilson
    /// Last updated: 04/17/2026
    /// Changes: Added method for deactivating a section user
    /// </summary>
    public class SectionUserAccessorFakes : ISectionUserAccessor
    {
        private List<SectionUser> _sectionUsers = new List<SectionUser>();

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Constructor that populates the in-memory list with fake SectionUser data.
        /// </summary>
        public SectionUserAccessorFakes()
        {
            _sectionUsers.Add(new SectionUser()
            {
                SectionID = "SEC100",
                UserID = "user1@test.com",
                LetterGrade = 'A',
                CreatedAt = DateTime.Now.AddDays(-30),
                UpdatedAt = DateTime.Now.AddDays(-10),
                Active = true
            });

            _sectionUsers.Add(new SectionUser()
            {
                SectionID = "SEC100",
                UserID = "user2@test.com",
                LetterGrade = 'B',
                CreatedAt = DateTime.Now.AddDays(-30),
                UpdatedAt = DateTime.Now.AddDays(-10),
                Active = true
            });

            _sectionUsers.Add(new SectionUser()
            {
                SectionID = "SEC101",
                UserID = "user3@test.com",
                LetterGrade = 'D',
                CreatedAt = DateTime.Now.AddDays(-45),
                UpdatedAt = DateTime.Now.AddDays(-5),
                Active = false
            });

            _sectionUsers.Add(new SectionUser()
            {
                SectionID = "SEC102",
                UserID = "user4@test.com",
                LetterGrade = 'C',
                CreatedAt = DateTime.Now.AddDays(-10),
                UpdatedAt = DateTime.Now,
                Active = true
            });
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Fake method for deactivating a section user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateSectionUser(SectionUser sectionUser)
        {
            int result = 0;
            for (int i = 0; i < _sectionUsers.Count; i++)
            {
                if (_sectionUsers[i].SectionID.Equals(sectionUser.SectionID)
                    && _sectionUsers[i].UserID.Equals(sectionUser.UserID))
                {
                    _sectionUsers[i].Active = false;
                    result++;
                }
            }
            return result;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Inserts a new section user into the fake data list.
        /// </summary>
        public int InsertSectionUser(SectionUser sectionUser)
        {
            if (sectionUser == null)
            {
                throw new ArgumentNullException(nameof(sectionUser));
            }
            
            _sectionUsers.Add(sectionUser);
            return 1;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Retrieves a section user by their UserID from the fake list.
        /// </summary>
        public SectionUser SelectSectionUserById(string sectionId, string userId)
        {
            // Mimics the real accessor by returning a new empty object if not found
            return _sectionUsers.FirstOrDefault(su => su.UserID == userId && su.SectionID == sectionId) ?? new SectionUser();
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Retrieves all section users from the fake list.
        /// </summary>
        public List<SectionUser> SelectSectionUsers()
        {
            return _sectionUsers.ToList();
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Retrieves section users filtered by active status.
        /// </summary>
        public List<SectionUser> SelectSectionUsersByActive(bool active)
        {
            return _sectionUsers.Where(su => su.Active == active).ToList();
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Retrieves section users filtered by letter grade.
        /// </summary>
        public List<SectionUser> SelectSectionUsersByGrade(char grade)
        {
            return _sectionUsers.Where(su => su.LetterGrade == grade).ToList();
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Updates an existing section user in the fake data list based on SectionID and UserID.
        /// </summary>
        public int UpdateSectionUser(SectionUser sectionUser)
        {
            var existingUser = _sectionUsers.FirstOrDefault(su => su.UserID == sectionUser.UserID && su.SectionID == sectionUser.SectionID);
            
            if (existingUser != null)
            {
                existingUser.LetterGrade = sectionUser.LetterGrade;
                existingUser.Active = sectionUser.Active;
                existingUser.UpdatedAt = DateTime.Now;
                return 1; // 1 row updated
            }

            return 0; // 0 rows updated
        }
    }
}
