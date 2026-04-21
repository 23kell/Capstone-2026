using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: Manager for section user record
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class SectionUserRecordManager : ISectionUserRecordManager
    {
        private ISectionUserRecordAccessor _sectionUserRecordAccessor;
        public SectionUserRecordManager()
        {
            _sectionUserRecordAccessor = new SectionUserRecordAccessor();
        }

        public SectionUserRecordManager(ISectionUserRecordAccessor sectionUserRecordAccessor)
        {
            _sectionUserRecordAccessor = sectionUserRecordAccessor;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Adds a new section user record
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool AddSectionUserRecord(SectionUserRecord record)
        {
            bool result = false;
            try
            {
                result = (1 == _sectionUserRecordAccessor.InsertSectionUserRecord(record) ? true : false);
                if (!result)
                {
                    throw new ApplicationException("Failed to create new section user record.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed while creating a new section user record.", ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Retrieves all section user records
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<SectionUserRecord> GetAllSectionUserRecords()
        {
            List<SectionUserRecord> records = null;
            try
            {
                records = _sectionUserRecordAccessor.SelectAllSectionUserRecords();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Cannot retrieve section user records.", ex);
            }
            return records;
        }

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
        public bool UnbanSectionUserRecord(string userID)
        {
            bool result = false;
            try
            {
                // Possible for a user to be banned from multiple classes before this runs
                result = (1 <= _sectionUserRecordAccessor.UnbanSectionUserRecord(userID) ? true : false);
                if (!result)
                {
                    throw new ApplicationException("Failed to unban section user record.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed while unbanning section user record.", ex);
            }
            return result;
        }
    }
}
