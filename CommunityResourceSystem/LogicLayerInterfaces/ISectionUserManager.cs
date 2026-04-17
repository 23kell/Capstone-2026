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
    /// Created: 04/14/2026
    /// Summary: This interface contains methods that define the logic operations of section users.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 04/14/2026
    /// Changes: ISectionUserManager Initial Creation.
    /// </summary>
    public interface ISectionUserManager
    {
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: Retrieves all section users.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUsers Initial Creation.
        /// </summary>
        List<SectionUser> GetSectionUsers();
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: Retrieves a section user based on a section users id.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUsers Initial Creation.
        /// </summary>
        SectionUser GetSectionUserById(string sectionid, string userid);
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: Retrieves all section users based of grade.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUsersByGrade Initial Creation.
        /// </summary>
        List<SectionUser> GetSectionUsersByGrade(char grade);
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: Retrieves all section users based on active status.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: GetSectionUsersByActive Initial Creation.
        /// </summary>
        List<SectionUser> GetSectionUsersByActive(bool active);
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: Creates a section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: CreateSectionUsers Initial Creation.
        /// </summary>
        bool CreateSectionUsers(SectionUser sectionUser);
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/14/2026
        /// Summary: Updates a section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/14/2026
        /// Changes: UpdateSectionUsers Initial Creation.
        /// </summary>
        bool UpdateSectionUsers(SectionUser sectionUser);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for deactivating a section user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool DeactivateSectionUser(SectionUser sectionUser);
    }
}
