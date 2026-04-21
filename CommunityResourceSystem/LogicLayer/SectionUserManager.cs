using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/14/2026
    /// Summary: This class contains methods that define the logic operations of section users.
    /// Last updated by: Cooper Wilson
    /// Last updated: 04/17/2026
    /// Changes: Added method for deactivating a section user
    /// </summary>
    public class SectionUserManager : ISectionUserManager
    {
        private ISectionUserAccessor _sectionUserAccessor;
        public SectionUserManager()
        {
            _sectionUserAccessor = new SectionUserAccessor();
        }
        public SectionUserManager(ISectionUserAccessor sectionUserAccessor)
        {
            _sectionUserAccessor = sectionUserAccessor;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method is used to create a new section user
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: CreateSectionUsers Initial Creation.
        /// </summary>
        public bool CreateSectionUsers(SectionUser sectionUser)
        {
            bool result = false;
            try
            {
                if (sectionUser.LetterGrade == null || sectionUser.LetterGrade == ' ')
                {
                    throw new ApplicationException("Letter grade cannot be null or empty.");
                }
                
                // Changed from 1 == to != 0 to prevent artificial exceptions when SET NOCOUNT ON is used
                if (_sectionUserAccessor.InsertSectionUser(sectionUser) != 0)
                {
                    result = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for deactivating a section user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateSectionUser(SectionUser sectionUser)
        {
            bool result = false;
            try
            {
                result = (1 == _sectionUserAccessor.DeactivateSectionUser(sectionUser) ? true : false);
                if (!result)
                {
                    throw new ApplicationException("No records were deactivated.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate section user.", ex);
            }
            return result;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method is used to retieve a section user by their ID
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUserById Initial Creation.
        /// </summary>
        public SectionUser GetSectionUserById(string sectionId, string userid)
        {
            SectionUser sectionUser = null;
            try
            {
                sectionUser = _sectionUserAccessor.SelectSectionUserById(sectionId, userid);
            }
            catch (ArgumentNullException anex)
            {
                throw new ArgumentNullException("UserID not found", anex);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Cannot retrieve section user", ex);
            }
            return sectionUser;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method is used to retieve a list of all section users
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUsers Initial Creation.
        /// </summary>
        public List<SectionUser> GetSectionUsers()
        {
            List<SectionUser> sectionUsers = null;
            try
            {
                sectionUsers = _sectionUserAccessor.SelectSectionUsers();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot retrieve section users.", ex);
            }
            return sectionUsers;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method is used to retrieve a list of section users by their active status
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUsersByActive Initial Creation.
        /// </summary>
        public List<SectionUser> GetSectionUsersByActive(bool active)
        {
            List<SectionUser> sectionUsers = null;
            try
            {
                sectionUsers = _sectionUserAccessor.SelectSectionUsersByActive(active);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot retrieve section users.", ex);
            }
            return sectionUsers;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method is used to retrieve a list of section users by their grade
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUsersByGrade Initial Creation.
        /// </summary>
        public List<SectionUser> GetSectionUsersByGrade(char grade)
        {
            List<SectionUser> sectionUsers = null;
            try
            {
                sectionUsers = _sectionUserAccessor.SelectSectionUsersByGrade(grade);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot retrieve section users.", ex);
            }
            return sectionUsers;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method is used to update an existing section user
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: UpdateSectionUsers Initial Creation.
        /// </summary>
        public bool UpdateSectionUsers(SectionUser sectionUser)
        {
            bool result = false;
            try
            {
                // Changed from 1 == to != 0 to prevent artificial exceptions when SET NOCOUNT ON is used
                result = (_sectionUserAccessor.UpdateSectionUser(sectionUser) != 0);
                if (!result)
                {
                    throw new ApplicationException("No records were updated. Update failed.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to update section user.", ex);
            }
            return result;
        }

        
    }
}
