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
    /// Created: 04/14/2026
    /// Summary: This interface contains methods for accessing and viewing section user data.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 04/14/2026
    /// Changes: ISectionUserAccessor Initial Creation.
    /// </summary>
    public interface ISectionUserAccessor
    {
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method calls sp_select_all_sectionusers and returns a list of section users.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: SelectSectionUsers Initial Creation.
        /// </summary>
        public List<SectionUser> SelectSectionUsers();

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method calls sp_select_sectionuser_by_id and returns a section user by their ID.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: SelectSectionUserById Initial Creation.
        /// </summary>
        public SectionUser SelectSectionUserById(string sectionId, string userId);

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method calls sp_select_sectionuser_by_grade and returns a section user by their grade.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: SelectSectionUserByGrade Initial Creation.
        /// </summary>
        public List<SectionUser> SelectSectionUsersByGrade(char grade);

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method calls sp_select_sectionuser_by_active and returns a section user by their active status.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: SelectSectionUserByActive Initial Creation.
        /// </summary>
        public List<SectionUser> SelectSectionUsersByActive(bool active);

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method calls sp_insert_sectionuser and inserts a new section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: InsertSectionUser Initial Creation.
        /// </summary>
        public int InsertSectionUser(SectionUser sectionUser);

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: This method calls sp_update_sectionuser and updates an existing section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: UpdateSectionUser Initial Creation.
        /// </summary>
        public int UpdateSectionUser(SectionUser sectionUser);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for deactivating a section user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateSectionUser(SectionUser sectionUser);
    }
}
