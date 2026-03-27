using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace DataAccessFakes
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Fake data-access implementation for section operations used for unit testing. Stores SectionRequest objects in memory and simulates insert, select, and update behavior without a database.
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 03/25/2026
    /// What Was Changed: Added fake data and a section by course id method
    /// </Summary>
    /// </summary>
    public class FakeSectionAccessor : ISectionAccessor
    {
        private readonly List<SectionRequest> _sections;

        public FakeSectionAccessor()
        {
            _sections = new List<SectionRequest>();
            _sections.Add(new SectionRequest()
            {
                SectionId = "Section 1",
                CourseId = 100001,
                SectionSummary = "Section 1 Summary",
                SectionDetails = "section 1 details",
                IsOnlineOnly = false,
                SectionStartDate = DateTime.Now,
                SectionEndDate = DateTime.MaxValue,
                LastDayToDrop = DateTime.MaxValue,
                UserCapacity = 10,
                Active = true
            });
            _sections.Add(new SectionRequest()
            {
                SectionId = "Section 2",
                CourseId = 100001,
                SectionSummary = "Section 2 Is Online Only",
                SectionDetails = "section 2 details",
                IsOnlineOnly = true,
                SectionStartDate = DateTime.Now,
                SectionEndDate = DateTime.MaxValue,
                LastDayToDrop = DateTime.MaxValue,
                UserCapacity = 10,
                Active = true
            });
            _sections.Add(new SectionRequest()
            {
                SectionId = "Section 3",
                CourseId = 100002,
                SectionSummary = "Section 3 Summary",
                SectionDetails = "section 3 details",
                IsOnlineOnly = false,
                SectionStartDate = DateTime.Now,
                SectionEndDate = DateTime.MaxValue,
                LastDayToDrop = DateTime.MaxValue,
                UserCapacity = 20,
                Active = true
            });
            _sections.Add(new SectionRequest()
            {
                SectionId = "Section 4",
                CourseId = 100003,
                SectionSummary = "Inactive section 4",
                SectionDetails = "section 1 details",
                IsOnlineOnly = false,
                SectionStartDate = DateTime.Now,
                SectionEndDate = DateTime.MaxValue,
                LastDayToDrop = DateTime.MaxValue,
                UserCapacity = 10,
                Active = false
            });
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 03/24/2026
        /// Summary: Returns a list of sections for a specific course ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 03/24/2026
        /// What Was Changed: Initial Creation 
        /// </summary>
        public List<SectionRequest> SelectSectionsForCourseID(int id)
        {
            List<SectionRequest> sections = new List<SectionRequest>();
            foreach (SectionRequest s in _sections)
            {
                if (s.CourseId == id)
                {
                    sections.Add(s);
                }
            }
            return sections;
        }


        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/06/2026
        /// Summary: Simulates inserting a section by adding the request to an in-memory list and returning 1 to indicate success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/06/2026
        /// What Was Changed: correct method name from InsertSectionRequest to InsertSection
        /// </summary>
        public int InsertSection(SectionRequest request)
        {
            _sections.Add(request);
            return 1;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Returns all section requests currently stored in the in-memory list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public List<SectionRequest> SelectSections()
        {
            return _sections;
        }



        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Simulates updating a section by adding the provided request to the in-memory list and returning 1 to indicate success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/06/2026
        /// What Was Changed: changed method name from UpdateSectionRequest to UpdateSection and corrected implementation to add the request to the list instead of updating an existing entry for simplicity in this fake accessor.
        /// </Summary>
        /// </summary>
        public int UpdateSection(SectionRequest request)
        {
            _sections.Add(request);
            return 1;
        }
    }
}
