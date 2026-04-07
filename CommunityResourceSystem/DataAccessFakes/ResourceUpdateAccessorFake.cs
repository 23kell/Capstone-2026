using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Fake accessor for ResourceUpdate used in unit tests.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/21/2026
    /// What Was Changed: Added InsertResourceUpdate, UpdateResourceUpdate,
    ///                   DeactivateResourceUpdate for CRS-SP-44/48/49.
    /// </summary>
    public class ResourceUpdateAccessorFake : IResourceUpdateAccessor
    {
        private List<ResourceUpdate> _updates;
        private int _nextID = 99110;

        public ResourceUpdateAccessorFake()
        {
            _updates = new List<ResourceUpdate>
            {
                new ResourceUpdate { ResourceUpdateID=99100, ServiceListID=99100,
                    ServiceName="Cedar Rapids Legal Aid Society",
                    UpdateTitle="Legal Aid Update - September Availability",
                    UpdateBody="We regret to inform that our availability for September is closed.",
                    UpdateType="General Update", CreatedAt=DateTime.Now.AddDays(-2), Active=true,
                    WebsiteLink="www.legalaidcr.org", Email="info@legalaidcr.org", Phone="319-555-0101" },
                new ResourceUpdate { ResourceUpdateID=99101, ServiceListID=99100,
                    ServiceName="Cedar Rapids Legal Aid Society",
                    UpdateTitle="New Online Application Portal",
                    UpdateBody="Our new online application portal is now live.",
                    UpdateType="New Service", CreatedAt=DateTime.Now.AddDays(-10), Active=true,
                    WebsiteLink="www.legalaidcr.org", Email="info@legalaidcr.org", Phone="319-555-0101" },
                new ResourceUpdate { ResourceUpdateID=99102, ServiceListID=99101,
                    ServiceName="Mercy Medical Center",
                    UpdateTitle="Blood Drive - October 1st",
                    UpdateBody="On October 1st we will be running a blood drive.",
                    UpdateType="General Update", CreatedAt=DateTime.Now.AddDays(-5), Active=true,
                    WebsiteLink="www.mercymedical.org", Email=null, Phone="319-555-0202" },
                new ResourceUpdate { ResourceUpdateID=99103, ServiceListID=99101,
                    ServiceName="Mercy Medical Center",
                    UpdateTitle="Updated Eligibility Requirements",
                    UpdateBody="Effective November 1st, eligibility requirements will be updated.",
                    UpdateType="Program Change", CreatedAt=DateTime.Now.AddDays(-15), Active=true,
                    WebsiteLink="www.mercymedical.org", Email=null, Phone="319-555-0202" },
                new ResourceUpdate { ResourceUpdateID=99104, ServiceListID=99102,
                    ServiceName="Consumer Credit Counseling",
                    UpdateTitle="Open Interviews - October 9th",
                    UpdateBody="We will be hosting open interviews on October 9th.",
                    UpdateType="General Update", CreatedAt=DateTime.Now.AddDays(-3), Active=true,
                    WebsiteLink="www.cccs-iowa.org", Email="jobs@cccs-iowa.org", Phone=null },
                new ResourceUpdate { ResourceUpdateID=99105, ServiceListID=99102,
                    ServiceName="Consumer Credit Counseling",
                    UpdateTitle="Winter Schedule Change",
                    UpdateBody="Starting December 1st hours will change to Mon-Thu 8am-4pm.",
                    UpdateType="Schedule Change", CreatedAt=DateTime.Now.AddDays(-20), Active=true,
                    WebsiteLink="www.cccs-iowa.org", Email="jobs@cccs-iowa.org", Phone=null },
                new ResourceUpdate { ResourceUpdateID=99106, ServiceListID=99103,
                    ServiceName="Community Mental Health Center",
                    UpdateTitle="Mental Health Seminar - November 13th",
                    UpdateBody="Our center is hosting a mental health seminar November 13th.",
                    UpdateType="New Service", CreatedAt=DateTime.Now.AddDays(-1), Active=true,
                    WebsiteLink="www.cmhc-cr.org", Email="events@cmhc-cr.org", Phone="319-555-0303" },
                new ResourceUpdate { ResourceUpdateID=99107, ServiceListID=99103,
                    ServiceName="Community Mental Health Center",
                    UpdateTitle="Emergency Closure - System Maintenance",
                    UpdateBody="Our offices will be closed on October 15th for maintenance.",
                    UpdateType="Emergency Notice", CreatedAt=DateTime.Now.AddDays(-7), Active=true,
                    WebsiteLink="www.cmhc-cr.org", Email="events@cmhc-cr.org", Phone="319-555-0303" },
                new ResourceUpdate { ResourceUpdateID=99108, ServiceListID=99104,
                    ServiceName="Iowa Immigration Law Center",
                    UpdateTitle="Extra Openings - October and November",
                    UpdateBody="Additional openings available in October and November.",
                    UpdateType="General Update", CreatedAt=DateTime.Now.AddHours(-6), Active=true,
                    WebsiteLink="www.iilc.org", Email="contact@iilc.org", Phone="319-555-0404" },
                new ResourceUpdate { ResourceUpdateID=99109, ServiceListID=99104,
                    ServiceName="Iowa Immigration Law Center",
                    UpdateTitle="Cancellation - Group Sessions Suspended",
                    UpdateBody="Group sessions suspended until further notice.",
                    UpdateType="Cancellation", CreatedAt=DateTime.Now.AddDays(-12), Active=true,
                    WebsiteLink="www.iilc.org", Email="contact@iilc.org", Phone="319-555-0404" }
            };
        }

        // ── Read methods (unchanged from CRS-SP-45/46/47) ────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Returns all active updates ordered newest first.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<ResourceUpdate> SelectAllActiveResourceUpdates()
            => _updates.Where(u => u.Active)
                       .OrderByDescending(u => u.CreatedAt).ToList();

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Returns active updates filtered by type and/or date range.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<ResourceUpdate> SelectResourceUpdatesByFilter(
    string? updateType, DateTime? dateFrom, DateTime? dateTo,
    bool? active = true)
        {
            // null active = show all, true = active only, false = inactive only
            var q = active.HasValue
                ? _updates.Where(u => u.Active == active.Value)
                : _updates.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(updateType))
                q = q.Where(u => u.UpdateType.Equals(
                    updateType, StringComparison.OrdinalIgnoreCase));
            if (dateFrom.HasValue) q = q.Where(u => u.CreatedAt >= dateFrom.Value);
            if (dateTo.HasValue) q = q.Where(u => u.CreatedAt <= dateTo.Value);
            return q.OrderByDescending(u => u.CreatedAt).ToList();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Returns full detail for a single resource update by ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ResourceUpdate SelectResourceUpdateByID(int resourceUpdateID)
            => _updates.FirstOrDefault(u => u.ResourceUpdateID == resourceUpdateID);

        // ── Write methods (CRS-SP-44/48/49) ─────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Inserts a new ResourceUpdate and returns its new ID.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int InsertResourceUpdate(
            int serviceListID, string updateTitle,
            string updateBody, string updateType)
        {
            int newID = _nextID++;
            _updates.Add(new ResourceUpdate
            {
                ResourceUpdateID = newID,
                ServiceListID = serviceListID,
                ServiceName = $"ServiceList {serviceListID}",
                UpdateTitle = updateTitle,
                UpdateBody = updateBody,
                UpdateType = updateType,
                CreatedAt = DateTime.Now,
                Active = true
            });
            return newID;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Updates editable fields of an existing active ResourceUpdate.
        ///          Returns 0 if not found or already deactivated.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int UpdateResourceUpdate(
            int resourceUpdateID, string updateTitle,
            string updateBody, string updateType)
        {
            var update = _updates.FirstOrDefault(
                u => u.ResourceUpdateID == resourceUpdateID && u.Active);
            if (update == null) return 0;
            update.UpdateTitle = updateTitle;
            update.UpdateBody = updateBody;
            update.UpdateType = updateType;
            return 1;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Soft-deletes a ResourceUpdate (Active = false).
        ///          Returns 0 if not found or already deactivated.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int DeactivateResourceUpdate(int resourceUpdateID)
        {
            var update = _updates.FirstOrDefault(
                u => u.ResourceUpdateID == resourceUpdateID && u.Active);
            if (update == null) return 0;
            update.Active = false;
            return 1;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Reactivates a deactivated ResourceUpdate (Active = true).
        ///          Returns 0 if not found or already active.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int ReactivateResourceUpdate(int resourceUpdateID)
        {
            var update = _updates.FirstOrDefault(
                u => u.ResourceUpdateID == resourceUpdateID && !u.Active);
            if (update == null) return 0;
            update.Active = true;
            return 1;
        }
    }
}