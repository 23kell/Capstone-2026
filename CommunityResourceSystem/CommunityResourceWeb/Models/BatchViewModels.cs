using DataDomain;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-14
    /// Summary: Model for Create and Edit forms for a PerishableBatch
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-14
    /// What Was Changed: Inital Creation
    /// </summary>
    public class BatchFormViewModel
    {
        public PerishableBatch Batch { get; set; }

        [BindNever]
        public List<string> ItemTypeIDs { get; set; }

        [BindNever]
        public List<int> LocationIDs { get; set; }
    }
}
