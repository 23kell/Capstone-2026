/*
================================================================================
    Community Resource Support (CRS) System
    Featured Services Aggregation — Stored Procedure Build File
================================================================================

    <summary>
    Creator:         Edward McKeown
    Created:         04/06/2026
    Summary:         Creates sp_select_all_active_featured_items, which uses a
                     UNION ALL across four source tables to return a normalised
                     FeaturedItem result set for the Featured Services list and
                     detail pages (CRS-SYS-02).

                     Source tables and their active-row filter conditions:
                       ServiceList        — Active = 1
                       AppointmentService — Active = 1, Status = 'Open',
                                           SlotDate >= CAST(GETDATE() AS DATE)
                       WalkInPeriod       — Active = 1,
                                           ServiceDate >= CAST(GETDATE() AS DATE)
                       Event              — IsActive = 1,
                                           EventDateTime >= GETDATE()

                     Column contract returned (16 columns, ordinals match
                     FeaturedItemAccessor.SelectAllActiveFeaturedItems):
                       0   SourceID           nvarchar(50)
                       1   SourceType         nvarchar(20)
                       2   Title              nvarchar(250)
                       3   Description        nvarchar(500)   nullable
                       4   CategoryLabel      nvarchar(50)
                       5   Availability       nvarchar(250)   nullable
                       6   Requirements       nvarchar(500)   nullable
                       7   LocationSummary    nvarchar(200)   nullable
                       8   HasLocation        bit
                       9   Phone              nvarchar(20)    nullable
                      10   Email              nvarchar(250)   nullable
                      11   Website            nvarchar(250)   nullable
                      12   BeforeInstructions nvarchar(2000)  nullable
                      13   DuringInstructions nvarchar(2000)  nullable
                      14   AfterInstructions  nvarchar(2000)  nullable
                      15   SpecialNotes       nvarchar(2000)  nullable

    Last Updated By: Edward McKeown
    Last Updated:    04/06/2026
    What Was Changed: Initial Creation.
    </summary>

================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown — Featured Services Aggregation ***'
GO

-- ============================================================================
-- DROP AND RECREATE: sp_select_all_active_featured_items
-- ============================================================================

/*
    <summary>
    Creator:         Edward McKeown
    Created:         04/06/2026
    Summary:         Drops sp_select_all_active_featured_items if it already exists
                     so the CREATE below succeeds on a re-run.
    Last Updated By: Edward McKeown
    Last Updated:    04/06/2026
    What Was Changed: Initial Creation.
    </summary>
*/
print '' print '*** Dropping sp_select_all_active_featured_items if exists ***'
GO
IF OBJECT_ID('dbo.sp_select_all_active_featured_items', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_select_all_active_featured_items
GO

/*
    <summary>
    Creator:         Edward McKeown
    Created:         04/06/2026
    Summary:         Returns all active FeaturedItem rows from four source tables via
                     UNION ALL, normalised to a common 16-column projection.
                     Used by FeaturedItemAccessor.SelectAllActiveFeaturedItems().

                     Design decisions:
                     - LEFT(x, N) applied to Description and Requirements to cap
                       the nvarchar length returned; the C# ViewModel truncates for
                       display, but this avoids sending very large text over the wire
                       for list cards.  Detail fields (Before/During/After/Notes)
                       are returned full-length because they are only fetched when a
                       user navigates to the detail page.
                     - ServiceList has no Before/During/After columns; NULLs are
                       supplied for those ordinals so the column count stays at 16
                       for all four legs of the UNION ALL.
                     - AppointmentService.ProviderID is NVARCHAR(50); the cast to
                       NVARCHAR(50) for SourceID is explicit on the INT-keyed tables.
                     - Event.Location is a free-text nvarchar(150) field with no
                       separate City/State columns; it is used as LocationSummary
                       directly and HasLocation is 1 when it is non-empty.
    Last Updated By: Edward McKeown
    Last Updated:    04/06/2026
    What Was Changed: Initial Creation.
    </summary>
*/
print '' print '*** Creating sp_select_all_active_featured_items ***'
GO
CREATE PROCEDURE dbo.sp_select_all_active_featured_items
AS
BEGIN
    SET NOCOUNT ON;

    -- ── Leg 1: ServiceList ────────────────────────────────────────────────────
    SELECT
        CAST(sl.ServiceListID AS NVARCHAR(50))               AS SourceID,
        N'ServiceListing'                                    AS SourceType,
        LEFT(sl.ServiceName,        250)                     AS Title,
        LEFT(sl.ServiceDescription, 500)                     AS [Description],
        N'Non-Provider Service'                              AS CategoryLabel,
        LEFT(sl.GeneralAvailability, 250)                    AS Availability,
        LEFT(sl.ListingRequirements, 500)                    AS Requirements,

        -- Location summary: "City, ST" when address data exists, else NULL
        CASE
            WHEN sl.City IS NOT NULL AND sl.City <> ''
            THEN LEFT(sl.City, 60) + N', ' + ISNULL(sl.USState, N'')
            ELSE NULL
        END                                                  AS LocationSummary,

        -- HasLocation bit
        CAST(
            CASE WHEN sl.City IS NOT NULL AND sl.City <> '' THEN 1 ELSE 0 END
        AS BIT)                                              AS HasLocation,

        sl.Phone                                             AS Phone,
        sl.Email                                             AS Email,
        sl.WebsiteLink                                       AS Website,

        -- ServiceList has no instruction columns
        NULL                                                 AS BeforeInstructions,
        NULL                                                 AS DuringInstructions,
        NULL                                                 AS AfterInstructions,
        NULL                                                 AS SpecialNotes

    FROM dbo.ServiceList sl
    WHERE sl.Active = 1

    UNION ALL

    -- ── Leg 2: AppointmentService ────────────────────────────────────────────
    SELECT
        CAST(aps.AppointmentSlotID AS NVARCHAR(50))          AS SourceID,
        N'Appointment'                                       AS SourceType,
        LEFT(aps.ServiceName,        250)                    AS Title,
        LEFT(aps.ServiceDescription, 500)                    AS [Description],
        N'Appointment Service'                               AS CategoryLabel,

        -- Build a readable availability string from slot date, time, and duration
        CONVERT(NVARCHAR(20), aps.SlotDate, 107)
            + N' at '
            + CONVERT(NVARCHAR(8), CAST(aps.SlotTime AS DATETIME), 108)
            + N' (' + CAST(aps.DurationMinutes AS NVARCHAR(10)) + N' min)'
                                                             AS Availability,

        LEFT(aps.Requirements, 500)                          AS Requirements,

        -- Location: "City, State"
        CASE
            WHEN aps.City IS NOT NULL AND aps.City <> ''
            THEN LEFT(aps.City, 60) + N', ' + ISNULL(aps.State, N'')
            ELSE NULL
        END                                                  AS LocationSummary,

        CAST(
            CASE WHEN aps.City IS NOT NULL AND aps.City <> '' THEN 1 ELSE 0 END
        AS BIT)                                              AS HasLocation,

        aps.Phone                                            AS Phone,
        aps.Email                                            AS Email,
        aps.Website                                          AS Website,

        aps.BeforeInstructions                               AS BeforeInstructions,
        aps.DuringInstructions                               AS DuringInstructions,
        aps.AfterInstructions                                AS AfterInstructions,
        aps.SpecialRequirements                              AS SpecialNotes

    FROM dbo.AppointmentService aps
    WHERE aps.Active = 1
      AND aps.Status = N'Open'
      AND aps.SlotDate >= CAST(GETDATE() AS DATE)

    UNION ALL

    -- ── Leg 3: WalkInPeriod ──────────────────────────────────────────────────
    SELECT
        wip.PeriodID                                         AS SourceID,
        N'WalkIn'                                            AS SourceType,
        LEFT(wip.ServiceName, 250)                           AS Title,
        LEFT(wip.ServiceDescription, 500)                    AS [Description],
        N'Walk-In Service'                                   AS CategoryLabel,

        -- Availability: "Every Tuesday 10:00 AM – 2:00 PM" style
        ISNULL(wip.RecurringSchedule, CONVERT(NVARCHAR(20), wip.ServiceDate, 107))
            + N'  '
            + CONVERT(NVARCHAR(8), CAST(wip.StartTime AS DATETIME), 108)
            + N' – '
            + CONVERT(NVARCHAR(8), CAST(wip.EndTime   AS DATETIME), 108)
                                                             AS Availability,

        LEFT(wip.EligibilityRequirements, 500)               AS Requirements,

        -- Location: "City, State"
        CASE
            WHEN wip.City IS NOT NULL AND wip.City <> ''
            THEN LEFT(wip.City, 60) + N', ' + ISNULL(wip.State, N'')
            ELSE NULL
        END                                                  AS LocationSummary,

        CAST(
            CASE WHEN wip.City IS NOT NULL AND wip.City <> '' THEN 1 ELSE 0 END
        AS BIT)                                              AS HasLocation,

        wip.Phone                                            AS Phone,
        wip.Email                                            AS Email,
        wip.Website                                          AS Website,

        wip.BeforeInstructions                               AS BeforeInstructions,
        wip.DuringInstructions                               AS DuringInstructions,
        wip.AfterInstructions                                AS AfterInstructions,
        wip.SpecialRequirements                              AS SpecialNotes

    FROM dbo.WalkInPeriod wip
    WHERE wip.Active = 1
      AND wip.ServiceDate >= CAST(GETDATE() AS DATE)

    UNION ALL

    -- ── Leg 4: Event ─────────────────────────────────────────────────────────
    SELECT
        CAST(ev.EventID AS NVARCHAR(50))                     AS SourceID,
        N'Event'                                             AS SourceType,
        LEFT(ev.EventName, 250)                              AS Title,
        LEFT(ev.Description, 500)                            AS [Description],
        N'Community Event'                                   AS CategoryLabel,

        -- Availability: formatted EventDateTime
        CONVERT(NVARCHAR(30), ev.EventDateTime, 107)
            + N' at '
            + CONVERT(NVARCHAR(8), ev.EventDateTime, 108)   AS Availability,

        -- Event has no requirements column; use Notes as fallback
        LEFT(ev.Notes, 500)                                  AS Requirements,

        -- Event.Location is free text; use directly as LocationSummary
        CASE
            WHEN ev.Location IS NOT NULL AND ev.Location <> ''
            THEN LEFT(ev.Location, 200)
            ELSE NULL
        END                                                  AS LocationSummary,

        CAST(
            CASE WHEN ev.Location IS NOT NULL AND ev.Location <> '' THEN 1 ELSE 0 END
        AS BIT)                                              AS HasLocation,

        -- Event table has no Phone / Email / Website columns
        NULL                                                 AS Phone,
        NULL                                                 AS Email,
        NULL                                                 AS Website,

        -- Event has no instruction columns
        NULL                                                 AS BeforeInstructions,
        NULL                                                 AS DuringInstructions,
        NULL                                                 AS AfterInstructions,
        ev.Notes                                             AS SpecialNotes

    FROM dbo.Event ev
    WHERE ev.IsActive = 1
      AND ev.EventDateTime >= GETDATE()

    -- ── Final ordering: newest / soonest-upcoming items first within each type
    ORDER BY SourceType, SourceID;

END
GO

print '' print '*** sp_select_all_active_featured_items created successfully ***'
GO

print '' print '*** End Edward McKeown — Featured Services Aggregation ***'
GO