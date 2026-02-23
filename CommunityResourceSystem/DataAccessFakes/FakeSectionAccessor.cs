using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Fake data-access implementation for section operations used for unit testing. Stores SectionRequest objects in memory and simulates insert, select, and update behavior without a database.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/04/2026
    /// What Was Changed: Initian Creation
    /// </Summary>
    /// </summary>
    public class FakeSectionAccessor : ISectionAccessor
    {
        private readonly List<SectionRequest> sections = new List<SectionRequest>();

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
            sections.Add(request);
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
            return sections;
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
            sections.Add(request);
            return 1;
        }
    }
}
