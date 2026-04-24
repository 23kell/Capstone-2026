using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: Data fakes for section user records
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 04/22/2026
    /// What Was Changed: Renames Class to correct typo
    /// </summary>
    public class SectionUserRecordAccessorFakes : ISectionUserRecordAccessor
    {
        List<SectionUserRecord> _records = new List<SectionUserRecord>();
        public SectionUserRecordAccessorFakes()
        {
            _records.Add(new SectionUserRecord()
            {
                SectionID = "SEC100",
                UserID = "user1@test.com",
                LetterGrade = 'A',
                FinishedOn = new DateOnly(),
                Result = "Banned"
            });

            _records.Add(new SectionUserRecord()
            {
                SectionID = "SEC100",
                UserID = "user2@test.com",
                LetterGrade = 'B',
                FinishedOn = new DateOnly(),
                Result = "Passed"
            });

            _records.Add(new SectionUserRecord()
            {
                SectionID = "SEC101",
                UserID = "user3@test.com",
                LetterGrade = 'D',
                FinishedOn = new DateOnly(),
                Result = "Failed"
            });

            _records.Add(new SectionUserRecord()
            {
                SectionID = "SEC102",
                UserID = "user4@test.com",
                LetterGrade = 'C',
                FinishedOn = new DateOnly(),
                Result = "Withdrew"
            });
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Fake method for inserting a new section user record
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertSectionUserRecord(SectionUserRecord record)
        {
            _records.Add(new SectionUserRecord()
            {
                SectionID = record.SectionID,
                UserID = record.UserID,
                LetterGrade= record.LetterGrade,
                FinishedOn= record.FinishedOn,
                Result = record.Result
            });
            return 1;
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Retrieves all fakes section user records
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<SectionUserRecord> SelectAllSectionUserRecords()
        {
           return _records;
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Changes banned to withdrew for a users section user records
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UnbanSectionUserRecord(string userID)
        {
            int unbanned = 0;

            for (int i = 0; i < _records.Count; i++)
            {
                if (_records[i].UserID.Equals(userID) && _records[i].Result.Equals("Banned"))
                {
                    _records[i].Result = "Withdrew";
                    unbanned++;
                }
            }
            return unbanned >= 1 ? 1 : 0;
        }
    }
}
