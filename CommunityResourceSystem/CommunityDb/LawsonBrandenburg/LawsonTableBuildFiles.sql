
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print ' *** Beginning Lawson Brandenburg '
GO

/**********************************/

/*
<Summary>
Creator: Lawson Brandenburg

Created:
1/25/2026

Summary:
	The table for storing information on sponsors. THIS IS A DUMMY TABLE SO THE CODE WORKS, IT SHOULD FUNCTION AS NORMAL BUT JUST IN CASE.

Last Updated By: Lawson Brandenburg

Last Updated:
1/25/2026

<Summary>
 */

print '' print '*** Making the sponsor table'
GO
CREATE TABLE [dbo].[MeetingSponsor] (
	[MeetingSponsorID]			[int] IDENTITY(100000,1)		NOT NULL		UNIQUE,
	[GivenName]			[nvarchar](50)				NOT NULL,
	[FamilyName]		[nvarchar](50)				NOT NULL,
	[Email]				[nvarchar](100)				NOT NULL,
	[Phone]				[nvarchar](20)				NOT NULL,
	[Active]			[bit]			DEFAULT 1	NOT NULL,
	[Availability]		[nvarchar](255)				NOT NULL,
	[AssignedGroups]	[int]						NOT NULL		DEFAULT 0,
	[UpdatedAt]			[datetime]		DEFAULT GETDATE(),
	[Notes]				[nvarchar](255)				NOT NULL,
	CONSTRAINT [pk_meetingsponsorid] PRIMARY KEY ([MeetingSponsorID] ASC)
)
GO


/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/5/2026

Summary:
	A lookup table for meeting types

Last Updated By: Lawson Brandenburg

Last Updated:
2/5/2026

<Summary>
 */
 print '' print '*** Creating the MeetingType table'
 GO
 CREATE TABLE [dbo].[MeetingType](
 [MeetingType]		[nvarchar](50)		NOT NULL	UNIQUE,
 CONSTRAINT [pk_meetingtype] PRIMARY KEY ([MeetingType] ASC)
 )
 GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
1/25/2026

Summary:
	The table for storing information on meetings.

Last Updated By: Lawson Brandenburg

Last Updated:
2/5/2026

What Was Changed:
	Changed MeetingType to be a foreign key reference for a lookup table named MeetingType.

<Summary>
 */
 
 print '' print '*** Creating the Meeting table'
 GO
 CREATE TABLE [dbo].[Meeting] (
	[MeetingID]				[int] IDENTITY(100000, 1)			NOT NULL	UNIQUE,
	[MeetingName]			[nvarchar](50)						NOT NULL,
	[MeetingType]			[nvarchar](50)						NOT NULL,
	[MeetingDescription]	[nvarchar](255),
	[MeetingAddress]		[nvarchar](255)						NOT NULL,
	[MeetingFrequency]		[nvarchar](50),
	[StartTime]				[time]								NOT NULL,
	[EndTime]				[time]								NOT NULL,
	[MeetingDay]			[nvarchar](20)						NOT NULL,
	[MaxCapacity]			[int]			DEFAULT 15,
	[CreatedAt]				[datetime]		DEFAULT GETDATE()	NOT NULL,
	[UpdatedAt]				[datetime]		DEFAULT GETDATE(),
	[Limitation]			[nvarchar](50)						NOT NULL,
	[Active]				[bit]	DEFAULT 1					NOT NULL,
	[MeetingSponsorID]				[int]								NOT NULL,
	[Notes]					[nvarchar](255)						NOT NULL,
	CONSTRAINT [pk_meetingid] PRIMARY KEY ([MeetingID] ASC),
	CONSTRAINT [fk_meetingsponsorid] FOREIGN KEY ([MeetingSponsorID]) REFERENCES [MeetingSponsor]([MeetingSponsorID]),
	CONSTRAINT [fk_meetingtype] FOREIGN KEY ([MeetingType]) REFERENCES [MeetingType]([MeetingType])
 )
 GO
 
 
 /*
<Summary>
Creator: Lawson Brandenburg

Created:
2/19/2026

Summary:
	A lookup table for restriction types

Last Updated By: Lawson Brandenburg

Last Updated:
2/19/2026

<Summary>
 */
 print '' print '*** Creating the RestrictionType table'
 GO
 CREATE TABLE [dbo].[RestrictionType](
 [RestrictionType]		[nvarchar](50)		NOT NULL	UNIQUE		DEFAULT 'None',
 CONSTRAINT [pk_restrictiontype] PRIMARY KEY ([RestrictionType] ASC)
 )
 GO
 
  /*
<Summary>
Creator: Lawson Brandenburg

Created:
2/19/2026

Summary:
	The table for storing information relating to restriction placed on users for Walk-in and appointment services.

Last Updated By: Lawson Brandenburg

Last Updated:
2/19/2026

<Summary>
 */
 print '' print '*** Making the Restriction table'
 GO
 CREATE TABLE [dbo].[Restriction] (
	[RestrictionID]				[int] IDENTITY(10000, 1)			NOT NULL	UNIQUE,
	[ProviderID]				[nvarchar](50)						NOT NULL,
	[UserID]					[nvarchar](50)						NOT NULL,
	[RestrictionType]			[nvarchar](50)						NOT NULL,
	[RestrictionReason]			[text]								NOT NULL,
	[RestrictionDuration]		[datetime],
	[AdditionalNotes]			[text]								NOT NULL	DEFAULT 'None',
	[CreatedAt]					[datetime]										DEFAULT GETDATE(),
	[UpdatedAt]					[datetime]										DEFAULT GETDATE(),
	[Active]					[bit]								NOT NULL	DEFAULT 1,
	CONSTRAINT	[pk_restrictionid]	PRIMARY KEY ([RestrictionID] ASC),
	CONSTRAINT [fk_restriction_providerid] FOREIGN KEY ([ProviderID]) REFERENCES [ServiceProvider]([ProviderID]),
	CONSTRAINT [fk_restriction_userid] FOREIGN KEY ([UserID]) REFERENCES [User]([UserID]),
	CONSTRAINT [fk_restriction_restrictiontype] FOREIGN KEY ([RestrictionType]) REFERENCES [RestrictionType]([RestrictionType])
 )
 GO
 
 
 
 /* Sample Data */
 
 print '' print '*** inserting sample meeting types'
 GO
 INSERT INTO [dbo].[MeetingType]
 (
	[MeetingType]
 )
 VALUES 
 ('AA'),
 ('Al-Anon'),
 ('Widows'),
 ('Widower'),
 ('Addiction'),
 ('Mental Health'),
 ('Grief'),
 ('Abuse'),
 ('Other')
 GO
 
 print '' print '*** inserting sample sponsor records'
 GO
INSERT INTO [dbo].[MeetingSponsor]
(
		[GivenName],
		[FamilyName],
		[Email],
		[Phone],
		[Availability],
		[AssignedGroups],
		[Notes]
)
VALUES
	('John', 'Doe', 'JohnDoe@sponsor.com', '1111111111', 'Always', 5,'None'),
	('Jane', 'Doe', 'JaneDoe@sponsor.com', '1111111112', 'Always', 3,'None')
GO

print '' print '*** inserting sample meeting records'
GO
INSERT INTO [dbo].[Meeting]
(
	[MeetingName],
	[MeetingType],
	[MeetingDescription],
	[MeetingAddress],
	[MeetingFrequency],
	[StartTime],
	[EndTime],
	[MeetingDay],
	[MaxCapacity],
	[Limitation],
	[MeetingSponsorID],
	[Notes]
)
VALUES
	('Example Name','AA', 'Example Description','Example address', 'Once', '12:00:00', '13:00:00', '2026/12/08', 1, 'Veteran only', 100000, 'Example Note'),
	('Example Name','AA', 'Example Description','Example address', 'Once', '15:00:00', '16:00:00', '2026/08/15', 1, 'None', 100001, 'Example Note')
GO

print '' print '*** inserting sample RestrictionType records'
GO
INSERT INTO [dbo].[RestrictionType]
(
	[RestrictionType]
)
VALUES
	('Complete'),
	('Appointment Restricted'),
	('Walk-In Restricted')
GO

print '' print '*** inserting sample Restriction records'
GO
INSERT INTO [dbo].[Restriction]
(
	[ProviderID],
	[UserID],
	[RestrictionType],
	[RestrictionReason],
	[RestrictionDuration],
	[AdditionalNotes]
)
VALUES
	('47474747-4747-4747-4747-474747474747', '11111111-1111-1111-1111-111111111111', 'Walk-In Restricted', 'None Provided', '2026-12-30 23:59:59', 'None'),
	('47474747-4747-4747-4747-474747474747', '11111111-1111-1111-1111-111111111111', 'Walk-In Restricted', 'None Provided', '2025-12-30 23:59:59', 'None'),
	('56565656-5656-5656-5656-565656565656', '22222222-2222-2222-2222-222222222222', 'Appointment Restricted', 'None Provided', '2027-01-01 00:00:01', 'None'),
	('56565656-5656-5656-5656-565656565656', '11111111-1111-1111-1111-111111111111', 'Appointment Restricted', 'None Provided', '2027-01-01 00:00:01', 'None')
GO

