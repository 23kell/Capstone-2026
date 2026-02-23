using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces.Managers
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Defines the logic-layer contract for section-related operations that can be implemented by manager classes.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/04/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public interface ISectionAccessor
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Inserts a new section using the provided SectionRequest and returns an integer indicating success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int InsertSection(SectionRequest request);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Retrieves a list of sections available to the logic layer.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        List<SectionRequest> SelectSections();
    }
}
