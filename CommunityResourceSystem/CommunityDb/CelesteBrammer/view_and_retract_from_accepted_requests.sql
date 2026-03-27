print '' print '***Starting Celestes view_and_retract_from_accepted_requests.sql'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			3/13/2026
Summary:			Creates table representing a Volunteer
Last Updated By:	Celeste Brammer
Last Updated:		3/13/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** Creating Volunteer table'
GO
CREATE TABLE [dbo].[Volunteer](
	[VolunteerID]	[int]IDENTITY(100000,1)	NOT NULL,
	[UserID]					[nvarchar](50)		NOT NULL,
	[GroupID]	[int]	NOT NULL,
	[Description]	[nvarchar](500)	NOT NULL DEFAULT '',
	[Active]	[bit]	NOT NULL DEFAULT 0,
	[StatusID]	[nvarchar](50)	NOT NULL DEFAULT "InProgress",
	[Website]	[nvarchar](400)	NOT NULL DEFAULT "",
	[WillingnessDescription]	[nvarchar](500)	NOT NULL DEFAULT "",
	[RequestsCompleted]	[int]	NOT NULL DEFAULT 0,
	[RequestsInProgress]	[int]	NOT NULL DEFAULT 0,
	[AvgRequestTime]	[nvarchar](50)	NOT NULL DEFAULT "",
	[SignedUp]	[datetime]	NOT NULL DEFAULT GETDATE(),	
	[ReviewAvg]	[nvarchar](100)	NOT NULL DEFAULT "",
	[VolunteerHourTrack]	[bit]	NOT NULL DEFAULT 0,
	[VolunteerHours]	[int]	NOT NULL DEFAULT 0,
	CONSTRAINT [pk_volunteerId] PRIMARY KEY ([VolunteerID]),
	CONSTRAINT [fk_volunteer_userId] FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User](UserID),
	CONSTRAINT [fk_volunteer_groupId] FOREIGN KEY ([GroupID])
		REFERENCES [dbo].[Group](GroupID),
	CONSTRAINT [fk_volunteer_statusId] FOREIGN KEY ([StatusID])
		REFERENCES [dbo].[Status](StatusID)
)
GO

print '' print '*** Inserting test Volunteer record'
GO

INSERT INTO [dbo].[Volunteer]
	(
		[UserID],
		[GroupID]
	)
	VALUES
	(
		'11111111-1111-1111-1111-111111111111',
		100000
	)
GO

print '' print '*** Inserting test Request records that are accepted by the test Volunteer'
GO

INSERT INTO [dbo].[Request]
	(
		[UserID],
		[VolunteerID],
		[RequestTypeID],
		[RequestDescription],
		[StartDateTime],
		[StartAddress],
		[EndDateTime],
		[EndAddress],
		[CreatedBy]
	)
	VALUES
	(
		'11111111-1111-1111-1111-111111111111',
		100000,
		'Test',
		'Test request number 1',
		GETDATE(),
		'Address',
		GETDATE(),
		'Address',
		0
	),
	(
		'11111111-1111-1111-1111-111111111111',
		100000,
		'Test',
		'Test request number 2',
		GETDATE(),
		'Address',
		GETDATE(),
		'Address',
		0
	),
	(
		'11111111-1111-1111-1111-111111111111',
		100000,
		'Test',
		'Test request number 3',
		GETDATE(),
		'Address',
		GETDATE(),
		'Address',
		0
	)
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			3/13/2026
Summary:			Selects all request accepted by the supplied volunteer id
Last Updated By:	Celeste Brammer
Last Updated:		3/13/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** Creating sp_select_requests_by_volunteer_id'
GO
CREATE PROCEDURE [sp_select_requests_by_volunteer_id]
	(
		@VolunteerID	[int]
	)
AS
	BEGIN
		SELECT
			[RequestID],
			[UserID],
			[VolunteerID],
			[RequestTypeID],
			[RequestDescription],
			[StartDateTime],
			[StartAddress],
			[EndDateTime],
			[EndAddress],
			[Active],
			[DateCreated],
			[DateModified],
			[DateCancelled],
			[CreatedBy],
			[ModifiedBy],
			[CancellationReason]
		FROM [Request]
		WHERE @VolunteerID = [VolunteerID]
				AND [Active] = 1
	END
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			3/13/2026
Summary:			Retracts a volunteer's signup to a request by changing the
					VolunteerID field to 0 (it should be a nullable field, but whatever, this still works)
Last Updated By:	Celeste Brammer
Last Updated:		3/13/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** Creating sp_retract_volunteer_request_signup'
GO

CREATE PROCEDURE [sp_retract_volunteer_request_signup]
	(
		@RequestID	[int]
	)
AS
	BEGIN
		UPDATE [Request]
		SET [VolunteerID] = 0
		WHERE [RequestID] = @RequestID
		RETURN @@ROWCOUNT
	END
GO
/*
<Summary>
Creator:			Celeste Brammer
Created:			3/25/2026
Summary:			Gets volunteer data associated with the provided UserID
Last Updated By:	Celeste Brammer
Last Updated:		3/25/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** Creating sp_select_volunteer_by_userid'
GO

CREATE PROCEDURE [sp_select_volunteer_by_userid]
	(
		@UserID	[nvarchar](50)
	)
AS
	BEGIN
		SELECT 	[VolunteerID], [UserID], [GroupID], [Description], [Active], [StatusID],
				[Website], [WillingnessDescription], [RequestsCompleted], [RequestsInProgress],
				[AvgRequestTime], [SignedUp], [ReviewAvg], [VolunteerHourTrack], [VolunteerHours]
		FROM [Volunteer]
		WHERE [UserID] = @UserID
	END
GO

print '' print '***End of Celestes view_and_retract_from_accepted_requests.sql'
GO