using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Collections.Specialized.BitVector32;


namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Fake data-access implementation for section operations used for unit testing. Stores SectionRequest objects in memory and simulates insert, select, and update behavior without a database.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/25/2026
    /// What Was Changed: Added starter data, proper update logic, and SelectFirstValidCourseId method.
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added SelectSectionByID and DeactivateSectionByID
    /// </summary>
    public class FakeSectionAccessor : ISectionAccessor
    {
        private readonly List<SectionRequest> sections = new List<SectionRequest>();

        private List<(string SectionId, string UserId, bool Active)> _sectionUsers
                                  = new List<(string, string, bool)>();

        private List<SectionRequest> _sections = new List<SectionRequest>();
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/25/2026
        /// Summary: Initializes the fake accessor with sample section data for testing purposes.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added initial test data similar to NoticeAccessorFake.
        /// </Summary>
        /// </summary>
        public FakeSectionAccessor()
        {
            sections.Add(new SectionRequest
            {
                SectionId = "Nvar-Sec1",
                CourseId = 1,
                SectionSummary = "Sample Section",
                SectionDetails = "This is a fake section for testing.",
                UserCapacity = 30,
                IsOnlineOnly = false,
                SectionStartDate = DateTime.Now,
                SectionEndDate = DateTime.Now.AddMonths(3),
                Monday = true,
                Tuesday = false,
                Wednesday = true,
                Thursday = false,
                Friday = true,
                LastDayToDrop = null,
                Active = true
            });
            sections.Add(new SectionRequest()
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
            sections.Add(new SectionRequest()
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
            sections.Add(new SectionRequest()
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

            // Added inactive fake section
            sections.Add(new SectionRequest()
            {
                SectionId = "Section 5",
                CourseId = 100004,
                SectionSummary = "Inactive Section 5",
                SectionDetails = "section 5 details",
                IsOnlineOnly = false,
                SectionStartDate = DateTime.Now,
                SectionEndDate = DateTime.MaxValue,
                LastDayToDrop = DateTime.MaxValue,
                UserCapacity = 15,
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
            foreach (SectionRequest s in sections)
            {
                if (s.CourseId == id)
                {
                    sections.Add(s);
                }
            }
            return sections;
        }

        public List<SectionRequest> GetSectionsForCourseID(int courseId)
        {
            List<SectionRequest> result = new List<SectionRequest>();

            foreach (var section in sections)
            {
                if (section.CourseId == courseId)
                {
                    result.Add(section);
                }
            }

            return result;
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/06/2026
        /// Summary: Simulates inserting a section by adding the request to an in-memory list and returning 1 to indicate success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: No changes.
        /// </Summary>
        /// </summary>
        public int InsertSection(SectionRequest request)
        {
            sections.Add(request);
            return 1;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Returns all section requests currently stored in the in-memory list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: No changes.
        /// </Summary>
        /// </summary>
        public List<SectionRequest> SelectSections()
        {
            return sections;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Simulates updating a section by finding it by SectionId and replacing its values.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Updated logic to modify existing section instead of adding duplicate.
        /// </Summary>
        /// </summary>
        public int UpdateSection(SectionRequest request)
        {
            SectionRequest existing = sections.FirstOrDefault(s => s.SectionId == request.SectionId);

            if (existing == null)
            {
                return 0;
            }

            existing.CourseId = request.CourseId;
            existing.SectionSummary = request.SectionSummary;
            existing.SectionDetails = request.SectionDetails;
            existing.UserCapacity = request.UserCapacity;
            existing.IsOnlineOnly = request.IsOnlineOnly;
            existing.SectionStartDate = request.SectionStartDate;
            existing.SectionEndDate = request.SectionEndDate;

            existing.Monday = request.Monday;
            existing.Tuesday = request.Tuesday;
            existing.Wednesday = request.Wednesday;
            existing.Thursday = request.Thursday;
            existing.Friday = request.Friday;

            existing.LastDayToDrop = request.LastDayToDrop;
            existing.Active = request.Active;

            return 1;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/25/2026
        /// Summary: Returns the first valid CourseId from the in-memory list to simulate database lookup.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added method to match ISectionAccessor implementation.
        /// </Summary>
        /// </summary>
        public int SelectFirstValidCourseId()
        {
            if (sections.Count == 0)
            {
                throw new ApplicationException("No sections available to retrieve CourseID.");
            }

            return sections.First().CourseId;
        }
        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Simulates inserting a user into a section in the fake data store and prevents duplicate entries.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public int InsertSectionUser(string sectionId, string userId)
        {
            var existing = _sectionUsers
                .FirstOrDefault(su => su.SectionId == sectionId && su.UserId == userId);

            if (existing.SectionId != null)
            {
                return 0; // simulate PK violation
            }

            _sectionUsers.Add((sectionId, userId, true));
            return 1;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Simulates canceling a user's section enrollment by marking the record as inactive in the fake data store.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public int CancelSectionUser(string sectionId, string userId)
        {
            for (int i = 0; i < _sectionUsers.Count; i++)
            {
                if (_sectionUsers[i].SectionId == sectionId &&
                    _sectionUsers[i].UserId == userId)
                {
                    _sectionUsers[i] = (sectionId, userId, false);
                    return 1;
                }
            }

            return 0;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves all active sections that a user is signed up for from the fake data store.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public List<SectionRequest> GetSignedUpSectionsForUser(string userId)
        {
            var signedUpSectionIds = _sectionUsers
                .Where(su => su.UserId == userId && su.Active)
                .Select(su => su.SectionId)
                .ToList();

            return _sections
                .Where(s => signedUpSectionIds.Contains(s.SectionId))
                .ToList();
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Checks whether a user is currently signed up for a specific section in the fake data store.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public bool IsUserSignedUpForSection(string sectionId, string userId)
        {
            return _sectionUsers.Any(su =>
                su.SectionId == sectionId &&
                su.UserId == userId &&
                su.Active);
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Simulates reactivating a previously canceled section sign-up for a user in the fake data store.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public int ReactivateSectionUser(string sectionId, string userId)
        {
            for (int i = 0; i < _sectionUsers.Count; i++)
            {
                if (_sectionUsers[i].SectionId == sectionId &&
                    _sectionUsers[i].UserId == userId)
                {
                    _sectionUsers[i] = (sectionId, userId, true);
                    return 1;
                }
            }

            return 0;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Returns a SectionRequest with data based on the given Section ID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="id">The id of the section</param>
        /// <returns>A SectionRequest object containing Section data</returns>
        public SectionRequest SelectSectionByID(string id)
        {
            SectionRequest result = null;

            foreach (SectionRequest section in sections)
            {
                if (section.SectionId.Equals(id))
                {
                    result = section;
                    break;
                }
            }

            return result;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Deactivates a section with the given id, returning the number of rows affected
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="id">The id of the section</param>
        /// <returns>The number of rows affected</returns>
        public int DeactivateSectionByID(string id)
        {
            int rows = 0;

            foreach (SectionRequest section in sections)
            {
                if (section.SectionId.Equals(id))
                {
                    section.Active = false;
                    rows++;
                    break;
                }
            }

            return rows;
        }
    }
}
