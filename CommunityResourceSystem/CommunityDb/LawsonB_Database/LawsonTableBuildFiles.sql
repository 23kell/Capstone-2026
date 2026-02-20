
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print ' Beginning Lawson Brandenburg '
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

print '' print '*** Making dummy sponsor table'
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
 print '' print '*** Creating MeetingType table'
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
 
 print '' print '*** Creating Meeting table'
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
	('Example Name','AA', 'Example Description','Example address', 'Once', '12:00:00', '13:00:00', '06/15/2026', 5, 'Veteran only', 100000, 'Example Note'),
	('Example Name','AA', 'Example Description','Example address', 'Once', '15:00:00', '16:00:00', '10/29/2027', 10, 'None', 100001, 'Example Note')
GO

print '' print ' Ending Lawson Brandenburg '
GO