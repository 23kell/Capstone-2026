using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: Interface for section user record manager
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface ISectionUserRecordManager
    {
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Retrieves all section user records
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<SectionUserRecord> GetAllSectionUserRecords();

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Adds a new section user record
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool AddSectionUserRecord(SectionUserRecord record);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Changes result from "Banned" to "Withdrew" for
        ///          each section a user was banned from, allowing
        ///          them to sign up for classes again.
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool UnbanSectionUserRecord(string userID);
    }
}
