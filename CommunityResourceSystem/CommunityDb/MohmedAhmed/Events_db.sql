/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/04/2026
Summary:			Create Update Activate Deactivate Calendar Events
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   Added [IsActive] BIT NOT NULL DEFAULT 1 column to the
                    [Group] table to support CRS-VT-76 (Deactivate a Coordinator
                    Group). All sample data and SPs updated to include [IsActive].
</summary>
================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Mohmed Ahmed Events ***'
GO

/* ############################ CREATING TABLES ############################# */

print '' print '*** creating Group Table ***'
GO
CREATE TABLE [dbo].[Group](
    [GroupID]   [int]           IDENTITY(100000,1)  NOT NULL,
    [UserID]    [nvarchar](50)                      NOT NULL,
    [GroupName] [nvarchar](50)                      NOT NULL,
    [IsActive]  [bit]                               NOT NULL    DEFAULT 1,
    CONSTRAINT [pk_groupid] PRIMARY KEY ([GroupID] ASC),
    CONSTRAINT [fk_group_userid] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID])
)
GO


print '' print '*** creating Event Table ***'
GO
CREATE TABLE [dbo].[Event](
	[EventID]				[int]				IDENTITY(1000000,1)	NOT NULL,
	[UserID]				[nvarchar]	(50)	NOT NULL,
	[GroupID]				[int]				NOT NULL,
	[Location]				[nvarchar]	(150)	NOT NULL,
	[EventDateTime]			[datetime]			NOT NULL,
	[VolunteersRequested]	[int]				NOT NULL,
	[VolunteersNeeded]		[int]				NOT NULL,
	[EventName]				[nvarchar]	(50)	NOT NULL,
	[Description]			[nvarchar]	(500)   NOT NULL,
	[IsActive]				[bit]			    DEFAULT 1,
	[Notes]					[nvarchar]	(500),
	[Image]					[varbinary](max),
	CONSTRAINT [pk_eventid] PRIMARY KEY ([EventID] ASC),
	CONSTRAINT [fk_event_userid] FOREIGN KEY ([UserID]) 
		REFERENCES [dbo].[User]([UserID]),
	CONSTRAINT [fk_event_groupid] FOREIGN KEY ([GroupID]) 
		REFERENCES [dbo].[Group]([GroupID])
)
GO

/* ############################# INSERTING DATA ############################# */

print '' print '*** inserting sample Group records ***'
GO
INSERT INTO [dbo].[Group] ([UserID], [GroupName], [IsActive])
VALUES
    ('11111111-1111-1111-1111-111111111111', 'Downtown Volunteers',   1),
    ('22222222-2222-2222-2222-222222222222', 'Riverside Cleanup Crew', 1),
    ('33333333-3333-3333-3333-333333333333', 'School Supply Helpers',  1),
    ('44444444-4444-4444-4444-444444444444', 'Senior Care Team',       1),
    ('55555555-5555-5555-5555-555555555555', 'Library Tutors',         1),
    ('66666666-6666-6666-6666-666666666666', 'Health Fair Assistants', 1)
GO


print '' print '*** inserting sample Event records ***'
GO
INSERT INTO [dbo].[Event]
    ([UserID], [GroupID], [Location], [EventDateTime],
     [VolunteersRequested], [VolunteersNeeded],[EventName],
	 [Description], [IsActive], [Notes], [Image])
VALUES
    ('11111111-1111-1111-1111-111111111111', 100000, 
     'Downtown Community Center', '2026-03-15 09:00:00',
     20, 15,'Food Pantry Distribution',
     'Distributing food packages to local families in need.',
     1,'Arrive 15 minutes early for setup.', NULL),

    ('22222222-2222-2222-2222-222222222222', 100001,
     'Riverside Park', '2026-04-10 10:30:00',
     30, 22,'Park Cleanup Day', 
	 'Community-wide effort to clean up Riverside Park.',
     1,'Gloves and trash bags will be provided.', NULL),

    ('33333333-3333-3333-3333-333333333333', 100002,
     'Westside Elementary School', '2026-05-05 13:00:00',
     10, 8, 'School Supply Drive',
     'Sorting and distributing donated school supplies.',
     1, 'Indoor event, casual attire.', NULL),

    ('44444444-4444-4444-4444-444444444444', 100003,
     'Senior Living Center', '2026-06-01 14:00:00',
     12, 10,'Senior Bingo Night',
     'Hosting bingo games and social activities for seniors.',
     0, 'Background check required.',NULL),

    ('55555555-5555-5555-5555-555555555555', 100004,
     'City Library', '2026-06-20 17:30:00',
     8, 6,'Adult Literacy Tutoring',
     'One-on-one tutoring for adult learners.',
     1,'Bring a notebook and pen.',NULL),

    ('66666666-6666-6666-6666-666666666666', 100005,
     'Community Health Clinic', '2026-07-12 08:00:00',
     25, 20,'Health Fair Assistance',
     'Assisting with registration and guiding attendees.',
     1,'Wear closed-toe shoes.',NULL);
GO

/* ####################### CREATING STORED PROCEDURES ####################### */

print '' print '*** create procedure sp_insert_event ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_event]
	(
	@UserID                 [nvarchar](50),
    @GroupID                [int],
    @Location               [nvarchar](150),
    @EventDateTime          [datetime],
    @VolunteersRequested    [int],
    @VolunteersNeeded       [int],
    @EventName              [nvarchar](50),
    @Description            [nvarchar](500),
    @IsActive               [bit] = 0,
    @Notes                  [nvarchar](500),
    @Image                  [varbinary](max)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Event]
		(
			[UserID],
            [GroupID],
            [Location],
            [EventDateTime],
            [VolunteersRequested],
            [VolunteersNeeded],
            [EventName],
            [Description],
            [IsActive],
            [Notes],
            [Image]
        )

		VALUES
		(
			@UserID,
            @GroupID,
            @Location,
            @EventDateTime,
            @VolunteersRequested,
            @VolunteersNeeded,
            @EventName,
            @Description,
            @IsActive,
            @Notes,
            @Image
        )

		SELECT SCOPE_IDENTITY()
	END
GO

print '' print '*** create procedure sp_update_event***'
GO
CREATE PROCEDURE [dbo].[sp_update_event]
(
	@GroupID				[int],
	@Location				[nvarchar]	(150),
	@EventDateTime			[datetime],
	@VolunteersRequested	[int],
	@VolunteersNeeded		[int],
	@EventName				[nvarchar]	(50),
	@Description			[nvarchar]	(500),
	@IsActive				[bit],
	@Notes					[nvarchar]	(500),
	@Image					[varbinary](max),

	@OldGroupID				[int],
	@OldLocation			[nvarchar]	(150),
	@OldEventDateTime		[datetime],
	@OldVolunteersRequested	[int],
	@OldVolunteersNeeded	[int],
	@OldEventName			[nvarchar]	(50),
	@OldDescription			[nvarchar]	(500),
	@OldIsActive			[bit],
	@OldNotes				[nvarchar]	(500),
	@OldImage				[varbinary](max)
)
AS
BEGIN
	UPDATE	[dbo].[Event]
	SET		[GroupID] = @GroupID,
			[Location] = @Location,
			[EventDateTime] = @EventDateTime,
			[VolunteersRequested] = @VolunteersRequested,
			[VolunteersNeeded] = @VolunteersNeeded,
			[EventName] = @EventName,
			[Description] = @Description,
			[IsActive] = @IsActive,
			[Notes] = @Notes,
			[Image] = @Image
	WHERE	[GroupID] = @OldGroupID
	AND		[Location] = @OldLocation
	AND		[EventDateTime] = @OldEventDateTime
	AND		[VolunteersRequested] = @OldVolunteersRequested
	AND		[VolunteersNeeded] = @OldVolunteersNeeded
	AND		[EventName] = @OldEventName
	AND 	[Description] = @OldDescription
	AND		[IsActive] = @OldIsActive
	AND		(([Notes] IS NULL AND @OldNotes IS NULL)
			OR ([Notes] = @OldNotes))
	AND		(([Image] IS NULL AND @OldImage IS NULL)
			OR ([Image] = @OldImage))

	RETURN @@ROWCOUNT
END
GO

print '' print '*** create procedure sp_select_all_event ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_event]
AS
BEGIN
	SELECT
		[Event].[EventID],
		[Event].[UserID],
		[Event].[GroupID],
		[Group].[GroupName],
		[Event].[Location],
		[Event].[EventDateTime],
		[Event].[VolunteersRequested],
		[Event].[VolunteersNeeded],
		[Event].[EventName],
		[Event].[Description],
		[Event].[IsActive],
		[Event].[Notes],
		[Event].[Image]
	FROM [dbo].[Event]
	INNER JOIN [dbo].[Group]
		ON [Event].[GroupID] = [Group].[GroupID]
	ORDER BY [Event].[EventDateTime]
	END
GO

print '' print '*** create procedure sp_select_active_event ***'
GO
CREATE PROCEDURE [dbo].[sp_select_active_event]
	(
		@IsActive		[bit]
	)
AS
BEGIN
	SELECT
		[Event].[EventID],
		[Event].[UserID],
		[Event].[GroupID],
		[Group].[GroupName],
		[Event].[Location],
		[Event].[EventDateTime],
		[Event].[VolunteersRequested],
		[Event].[VolunteersNeeded],
		[Event].[EventName],
		[Event].[Description],
		[Event].[IsActive],
		[Event].[Notes],
		[Event].[Image]
	FROM [dbo].[Event]
	INNER JOIN [dbo].[Group]
		ON [Event].[GroupID] = [Group].[GroupID]
	WHERE [Event].[IsActive] = @IsActive
	ORDER BY [Event].[EventDateTime]
	END
GO

print '' print '*** create procedure sp_deactivate_event ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_event]
	(
		@EventID [int]
	)
AS
	BEGIN
		UPDATE	[dbo].[Event]
		SET		[IsActive] = 0
		WHERE	[EventID] = @EventID

		RETURN @@ROWCOUNT
	END
GO

print '' print '*** create proceduere sp_activate_event ***'
GO
CREATE PROCEDURE [dbo].[sp_activate_event]
	(
		@EventID [int]
	)
AS
	BEGIN
		UPDATE	[dbo].[Event]
		SET		[IsActive] = 1
		WHERE	[EventID] = @EventID

		RETURN @@ROWCOUNT
	END
GO

print '' print '*** Ending Mohmed Ahmed Events ***'
GO