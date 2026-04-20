using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 04/14/2026
    /// Summary: ViewModel for a single section row on the browse sign-up page. Stores the section and whether the current user is already signed up.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/14/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class SectionRowViewModel
    {
        public SectionRequest Section { get; set; } = new SectionRequest();
        public bool IsSignedUp { get; set; }
    }
}