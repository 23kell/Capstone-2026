print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Robert Biggarts scripts'
GO
/*
<Summary>
Creator: Robert Biggart

Created:
01/26/2026

Summary:
	The Announcement Table for CRS app.

Last Updated By: Edward McKeown
Last Updated: 04/19/2026
What Was Changed: Changed GroupsName to GroupsName, which is more descriptive, Added more detailed announcements for starting data.
<Summary>
*/
print '' print '*** Creating the Announcement table'
GO
CREATE TABLE [dbo].[Announcement] (
	[AnnouncementID]		[nvarchar](50)	NOT NULL			DEFAULT LOWER(CONVERT(nvarchar(50), NEWID())), 		-- Example: 6f9619ff-8b86-d011-b42d-00c04fc964ff
	[AnnouncementTitle]		[nvarchar](100)	NOT NULL,																-- Increased to 100 (NYT Style guide for titles, plus AP Styles)
	[AnnouncementDetails]	[text]			NOT NULL			DEFAULT '',
	[AnnouncementType]		[nvarchar](50)	NOT NULL,																-- Example: 'Cancellation', 'Reschedule', 'Location Change', etc. Empt
	[Importance]			[nvarchar](20)	NOT NULL,
	[Location]				[nvarchar](100)	NOT NULL,
	[BeginDisplayAt]		[datetime]							DEFAULT GETDATE(), 							-- Added Column
	[EndDisplayAt]			[datetime],																		-- Added Column
	[ImportantDateTime]		[datetime], 																	-- Added Column
	[GroupsName]				[nvarchar](50),																		-- Added Column  6f9619ff-8b86-d011-b42d-00c04fc964ff
	[CreatedAt]				[datetime],					
	[UpdatedAt]				[datetime]							DEFAULT GETDATE(),
	[Notes]					[text],
	CONSTRAINT [pk_announcementid] PRIMARY KEY([AnnouncementID] ASC)
);
GO


/*
<Summary>
Creator:            Robert Biggart
Created:            01/26/2026
Summary:            Initial Creation
Last Updated By:    Edward McKeown
Last Updated:       04/19/2026
What Was Changed:   CRS-themed sample announcements for industry demo.
</Summary>
*/
print '' print '*** Inserting sample announcement records (15 rows)'
GO
INSERT INTO [dbo].[Announcement]
(
    [AnnouncementID],
    [AnnouncementTitle],
    [AnnouncementDetails],
    [AnnouncementType],
    [Importance],
    [Location],
    [BeginDisplayAt],
    [EndDisplayAt],
    [ImportantDateTime],
    [GroupsName],
    [Notes]
)
VALUES
 
-- ─────────────────────────────────────────────────────────────────────────────
-- ACTIVE ROWS (7) — currently within display window
-- Ordered so the 3 most recent BeginDisplayAt are the strongest titles
-- (they are what the home page + sidebar will surface first).
-- ─────────────────────────────────────────────────────────────────────────────
 
(
    -- Active #1 — most recent; High importance; System type
    'a1000000-0001-4a00-b001-000000000001',
    'Spring Community Food Drive -- Volunteers Needed',
    'CRS is organizing a region-wide food drive running May 3-10 at collection points in Cedar Rapids, Iowa City, and Marion. We need volunteers for check-in, sorting, and distribution shifts. Sign up through the Volunteer menu or contact your local coordinator for more information.',
    'General',
    'High',
    'Cedar Rapids, IA',
    '2026-04-22 08:00:00.000',
    '2026-05-10 23:59:00.000',
    '2026-05-03 09:00:00.000',
    'Volunteers',
    'Featured on home page'
),
(
    -- Active #2 — Medium; Location Change type
    'a1000000-0002-4a00-b002-000000000002',
    'Iowa City Walk-In Clinic -- New Location Effective May 1',
    'The Iowa City walk-in intake clinic is moving to 2150 Broadway Street, Iowa City, IA 52240, effective Friday, May 1. Hours and services remain unchanged. Signage at the old Highway 6 location will direct walk-in visitors to the new address for two weeks following the move.',
    'Location Change',
    'Medium',
    'Iowa City, IA',
    '2026-04-20 09:00:00.000',
    '2026-05-15 23:59:00.000',
    '2026-05-01 08:00:00.000',
    'Iowa City Community',
    'Address confirmed with Service Provider office'
),
(
    -- Active #3 — Normal; General type
    'a1000000-0003-4a00-b003-000000000003',
    'New Service Provider: Eastern Iowa Mental Health Coalition',
    'The Eastern Iowa Mental Health Coalition has joined the CRS network as an approved service provider. They offer crisis support, counseling referrals, and group sessions in Cedar Rapids and Marion. Browse their offerings under Featured Services.',
    'General',
    'Normal',
    'Cedar Rapids, IA',
    '2026-04-18 14:30:00.000',
    '2026-05-30 23:59:00.000',
    NULL,
    'All Users',
    NULL
),
(
    -- Active #4 — High; Cancellation type (announces the urgency well)
    'a1000000-0004-4a00-b004-000000000004',
    'April 26 Volunteer Training Session -- CANCELLED',
    'The volunteer orientation scheduled for Saturday, April 26 at the Kirkwood Community Room has been cancelled due to low RSVP numbers. A rescheduled session will be announced within the week. Volunteers already registered have been notified by email.',
    'Cancellation',
    'High',
    'Cedar Rapids, IA',
    '2026-04-17 16:00:00.000',
    '2026-04-27 23:59:00.000',
    '2026-04-26 10:00:00.000',
    'Volunteers',
    'Rescheduled date pending'
),
(
    -- Active #5 — Medium; Reschedule type
    'a1000000-0005-4a00-b005-000000000005',
    'Monthly Sponsor Meeting Moved to May 14',
    'The May sponsor coordination meeting has been rescheduled from May 7 to Thursday, May 14 at 6:00 PM. Same location (Community Resource Hub, Conference Room B). The agenda will be circulated 48 hours in advance.',
    'Reschedule',
    'Medium',
    'Cedar Rapids, IA',
    '2026-04-15 10:00:00.000',
    '2026-05-14 23:59:00.000',
    '2026-05-14 18:00:00.000',
    'Sponsors',
    NULL
),
(
    -- Active #6 — Low; General type
    'a1000000-0006-4a00-b006-000000000006',
    'Reminder: Submit Donation Offers Before Month End',
    'A friendly reminder to service providers and sponsors: donation offers for the April reporting period should be submitted through the Donation Offers page by Wednesday, April 30. Late submissions will be rolled into the May report.',
    'General',
    'Low',
    'Cedar Rapids, IA',
    '2026-04-12 08:00:00.000',
    '2026-04-30 23:59:00.000',
    '2026-04-30 17:00:00.000',
    'Service Providers',
    NULL
),
(
    -- Active #7 — Normal; General type (oldest of the active rows)
    'a1000000-0007-4a00-b007-000000000007',
    'CRS Resource Update Workflow Now Live',
    'Service providers can now submit resource updates directly through the Resource Updates page. Updates are reviewed by managers within 48 hours and published to the community upon approval. See the Staff menu for the submission form.',
    'General',
    'Normal',
    'System-wide',
    '2026-04-10 09:00:00.000',
    '2026-05-10 23:59:00.000',
    NULL,
    'Service Providers',
    'Feature rollout announcement'
),
 
-- ─────────────────────────────────────────────────────────────────────────────
-- ARCHIVED ROWS (5) — past their EndDisplayAt, visible only when the
-- active-only toggle is turned off on the list page.
-- ─────────────────────────────────────────────────────────────────────────────
 
(
    -- Archived #1 — February event (long past)
    'b2000000-0001-4a00-b001-000000000001',
    'February Winter Coat Drive -- Thank You!',
    'The February coat drive collected over 450 winter coats for distribution across three counties. Thank you to all the volunteers, sponsors, and community members who made this possible. Distribution wrapped up the first week of March.',
    'General',
    'Normal',
    'Cedar Rapids, IA',
    '2026-02-01 08:00:00.000',
    '2026-02-28 23:59:00.000',
    '2026-02-15 10:00:00.000',
    'All Users',
    'Completed event -- archived'
),
(
    -- Archived #2 — March location change, now old news
    'b2000000-0002-4a00-b002-000000000002',
    'Admin Panel Maintenance -- March 18 Downtime',
    'The CRS admin panel was unavailable from 9:00 PM to 11:00 PM on March 18 for routine database maintenance. All services have since been restored and no user action is required.',
    'System',
    'Low',
    'System-wide',
    '2026-03-15 10:00:00.000',
    '2026-03-19 23:59:00.000',
    '2026-03-18 21:00:00.000',
    'Admin Staff',
    'Completed -- archived'
),
(
    -- Archived #3 — March reschedule
    'b2000000-0003-4a00-b003-000000000003',
    'March Volunteer Appreciation Dinner Rescheduled',
    'The March 22 volunteer appreciation dinner was postponed to March 29 due to weather. The rescheduled event was well-attended and photos are available in the Community Posts feed.',
    'Reschedule',
    'Medium',
    'Cedar Rapids, IA',
    '2026-03-20 08:00:00.000',
    '2026-03-30 23:59:00.000',
    '2026-03-29 18:00:00.000',
    'Volunteers',
    NULL
),
(
    -- Archived #4 — Early April, now archived
    'b2000000-0004-4a00-b004-000000000004',
    'Q1 Sponsor Report Available for Download',
    'The Q1 2026 sponsor activity report is now available in the Sponsor portal. Thank you to all contributing organizations for another strong quarter of community support.',
    'General',
    'Low',
    'Cedar Rapids, IA',
    '2026-04-01 08:00:00.000',
    '2026-04-15 23:59:00.000',
    NULL,
    'Sponsors',
    NULL
),
(
    -- Archived #5 — March cancellation
    'b2000000-0005-4a00-b005-000000000005',
    'March 10 Walk-In Hours -- Cancelled Due to Snow',
    'All CRS walk-in clinic locations were closed Monday, March 10 due to severe winter weather. Regular hours resumed Tuesday, March 11. Affected appointments have been rescheduled.',
    'Cancellation',
    'High',
    'Cedar Rapids, IA',
    '2026-03-09 15:00:00.000',
    '2026-03-11 23:59:00.000',
    '2026-03-10 08:00:00.000',
    'All Users',
    'Weather closure -- archived'
),
 
-- ─────────────────────────────────────────────────────────────────────────────
-- FUTURE ROWS (3) — BeginDisplayAt is in the future, so they do not appear
-- in active-only results yet. Visible on the list page when the toggle is
-- off; demonstrates the BeginDisplayAt <= GETDATE() filter.
-- ─────────────────────────────────────────────────────────────────────────────
 
(
    -- Future #1 — May event announced ahead of time
    'c3000000-0001-4a00-b001-000000000001',
    'May 20 Community Resource Fair -- Save the Date',
    'Mark your calendars: the CRS Spring Community Resource Fair will be held Saturday, May 20 at the Cedar Rapids Public Library from 10 AM to 2 PM. Over 30 service providers will have booths. Free and open to the public. Announcement details will be expanded closer to the date.',
    'General',
    'Medium',
    'Cedar Rapids, IA',
    '2026-05-05 08:00:00.000',
    '2026-05-20 23:59:00.000',
    '2026-05-20 10:00:00.000',
    'All Users',
    'Scheduled to go active May 5'
),
(
    -- Future #2 — June training session
    'c3000000-0002-4a00-b002-000000000002',
    'June New-Provider Onboarding Session',
    'Service providers who joined the CRS network in April or May are invited to a welcome and onboarding session on Saturday, June 6 at the Iowa City Community Center. RSVP required. More details will be posted in mid-May.',
    'General',
    'Normal',
    'Iowa City, IA',
    '2026-05-15 09:00:00.000',
    '2026-06-06 23:59:00.000',
    '2026-06-06 10:00:00.000',
    'Service Providers',
    'Scheduled to go active May 15'
),
(
    -- Future #3 — System upgrade notice
    'c3000000-0003-4a00-b003-000000000003',
    'Planned System Maintenance: May 25 Evening',
    'CRS will undergo planned system maintenance on the evening of Sunday, May 25 from 10:00 PM to 1:00 AM. The system may be briefly unavailable during this window. No user action is required.',
    'System',
    'Medium',
    'System-wide',
    '2026-05-18 08:00:00.000',
    '2026-05-26 06:00:00.000',
    '2026-05-25 22:00:00.000',
    'All Users',
    'Scheduled to go active May 18'
);
GO

/*
<Summary>
Creator: Robert Biggart

Created:
01/26/2026

Summary:
	The general insert procedure for Announcement table records.

Last Updated By:    Edward McKeown
Last Updated:       04/19/2026
What Was Changed:   Changed @AnnouncementTitle to nvarchar 100.
</Summary>
*/
print '' print '*** create procedure sp_insert_announcement'
GO
CREATE PROCEDURE [dbo].[sp_insert_announcement]
	(
		@AnnouncementTitle		[nvarchar](100),
		@AnnouncementDetails	[text],
		@AnnouncementType		[nvarchar](50),
		@Importance				[nvarchar](20),
		@Location				[nvarchar](100),
		@BeginDisplayAt			[datetime],
		@EndDisplayAt			[datetime],
		@ImportantDateTime		[datetime],
		@GroupsName				[nvarchar](50)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Announcement]
			(
				[AnnouncementTitle],
				[AnnouncementDetails],
				[AnnouncementType],
				[Importance],
				[Location],
				[BeginDisplayAt],
				[EndDisplayAt],
				[ImportantDateTime],
				[GroupsName],
				[CreatedAt]
			)
		VALUES
			(
				@AnnouncementTitle,
				@AnnouncementDetails,
				@AnnouncementType,
				@Importance,
				@Location,
				@BeginDisplayAt,
				@EndDisplayAt,
				@ImportantDateTime,
				@GroupsName,
				GETDATE() -- CreatedAt
			)
		RETURN SCOPE_IDENTITY()
	END
GO


/*
<Summary>
Creator: Robert Biggart

Created:
01/26/2026

Summary:
	The general update procedure for Announcement table records.

Last Updated By:    Edward McKeown
Last Updated:       04/19/2026
What Was Changed:   Changed @AnnouncementTitle to nvarchar 100.
</Summary>
*/
print '' print '*** create procedure sp_update_announcement'
GO
CREATE PROCEDURE [dbo].[sp_update_announcement]
	(
		-- Record Search Key
		@AnnouncementID				[nvarchar](50), 
		
		-- Existing Value(s)
		@AnnouncementTitle			[nvarchar](100),
		@AnnouncementDetails		[text],
		@AnnouncementType			[nvarchar](50),
		@Importance					[nvarchar](20),
		@Location					[nvarchar](100),
		@BeginDisplayAt				[datetime],
		@EndDisplayAt				[datetime],
		@ImportantDateTime			[datetime],
		@GroupsName					[nvarchar](50),
		
		
		-- New Value(s)
		@NewAnnouncementTitle		[nvarchar](100),
		@NewAnnouncementDetails		[text],
		@NewAnnouncementType		[nvarchar](50),
		@NewImportance				[nvarchar](20),
		@NewLocation				[nvarchar](100),
		@NewBeginDisplayAt			[datetime],
		@NewEndDisplayAt			[datetime],
		@NewImportantDateTime		[datetime],
		@NewGroupsName				[nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[Announcement]
		
		SET 	[AnnouncementTitle]	 = @NewAnnouncementTitle,
				[AnnouncementDetails] = @NewAnnouncementDetails,
				[AnnouncementType] = @NewAnnouncementType,
				[Importance] = @NewImportance,
				[Location] = @NewLocation,
				[BeginDisplayAt] = @NewBeginDisplayAt,
				[EndDisplayAt] = @NewEndDisplayAt,
				[ImportantDateTime] = @NewImportantDateTime,
				[GroupsName] = @NewGroupsName,
				[UpdatedAt] = GETDATE()

		WHERE 	[AnnouncementID] = @AnnouncementID
		  AND 	[AnnouncementTitle] = @AnnouncementTitle
		  AND   CAST([AnnouncementDetails] AS NVARCHAR(MAX)) = CAST(@AnnouncementDetails AS NVARCHAR(MAX))
		  AND	[AnnouncementType] = @AnnouncementType
		  AND	[Importance] = @Importance
		  AND	[Location] = @Location
		  AND (([BeginDisplayAt] = @BeginDisplayAt) 
		   OR ([BeginDisplayAt] IS NULL AND @BeginDisplayAt IS NULL))
		  AND (([EndDisplayAt] = @EndDisplayAt) 
		   OR ([EndDisplayAt] IS NULL AND @EndDisplayAt IS NULL))
		  AND (([ImportantDateTime] = @ImportantDateTime) 
		   OR ([ImportantDateTime] IS NULL AND @ImportantDateTime IS NULL))
		  AND (([GroupsName] = @GroupsName) 
		   OR ([GroupsName] IS NULL AND @GroupsName IS NULL))
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Robert Biggart

Created:
02/09/2026

Summary:
	The select procedure for gettng on Announcement table record by its ID.

Last Updated By: Robert Biggart


Last Updated:
02/09/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_announcement_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_announcement_by_id]
	(
		@AnnouncementID			[nvarchar](50)
	)
AS
	BEGIN
		SELECT 	[AnnouncementID],
				[AnnouncementTitle],
				[AnnouncementDetails],
				[AnnouncementType],
				[Importance],
				[Location],
				[BeginDisplayAt],
				[EndDisplayAt],
				[ImportantDateTime],
				[GroupsName]
		
		FROM 	[Announcement]
		WHERE	[AnnouncementID] = @AnnouncementID
	END
GO

print '' print '*** Ending Robert Biggart scripts'
GO

/*
<Summary>
Creator:            Edward McKeown
Created:            04/19/2026
Summary:            Selects announcements ordered most recent first
                    (BeginDisplayAt DESC). Optional @ActiveOnly filter:
                    when 1, returns only rows currently within their
                    display window (BeginDisplayAt <= GETDATE() and
                    EndDisplayAt >= GETDATE() OR EndDisplayAt IS NULL).
                    When 0, returns every row.

                    Column order matches sp_select_announcement_by_id so
                    the positional reader mapping in AnnouncementAccessor
                    can be reused verbatim.

                    CRS-SP-63 — View announcement list
                    CRS-SP-64 — Sidebar recent announcements
Last Updated By:    Edward McKeown
Last Updated:       04/19/2026
What Was Changed:   Initial Creation.
</Summary>
*/
-- ----------------------------------------------------------------------------
print '' print '*** create procedure sp_select_announcements ***'
GO
CREATE PROCEDURE [dbo].[sp_select_announcements]
    (
        @ActiveOnly     [bit] = 0
    )
AS
    BEGIN
        SELECT  [AnnouncementID],
                [AnnouncementTitle],
                [AnnouncementDetails],
                [AnnouncementType],
                [Importance],
                [Location],
                [BeginDisplayAt],
                [EndDisplayAt],
                [ImportantDateTime],
                [GroupsName]
        FROM    [dbo].[Announcement]
        WHERE   (
                    @ActiveOnly = 0
                    OR
                    (
                        ([BeginDisplayAt] IS NULL OR [BeginDisplayAt] <= GETDATE())
                        AND
                        ([EndDisplayAt]   IS NULL OR [EndDisplayAt]   >= GETDATE())
                    )
                )
        ORDER BY [BeginDisplayAt] DESC
    END
GO
