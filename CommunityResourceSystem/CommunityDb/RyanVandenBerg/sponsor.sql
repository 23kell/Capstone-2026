/*
<Summary>
Creator:			Ryan VandenBerg
Created:			02/01/2026
Summary:			Creation of Sponsor table
Last Updated By:	Ryan VandenBerg
Last Updated:		02/13/2026
What Was Changed:	Changed SponsorID to have a default of NEWID()
<Summary>
*/

use [communityDb]

print '' print 'Beginning Ryan VandenBerg'
print '' print '*** creating Sponsor table ***'
GO
CREATE TABLE [dbo].[Sponsor]
(
	[SponsorID]			[nvarchar](50)		DEFAULT (NEWID())	NOT NULL,
	[UserID]			[nvarchar](50)		NOT NULL,
	[Name]				[nvarchar](150)		NOT NULL,
	[Active]			[bit]				NOT NULL DEFAULT 1,
	[ContactPerson]		[nvarchar](50)		NOT NULL,
	[ContactEmail]		[nvarchar](50)		NOT NULL,
	[ContactPhone]		[nvarchar](11)		NOT NULL,
	[Description]		[nvarchar](500)		NULL,
	[Notes]				[nvarchar](500)		NULL,
	[Image]				[VARBINARY](MAX)	NULL,
	CONSTRAINT [pk_sponsorid] PRIMARY KEY ([SponsorID] ASC),
	CONSTRAINT [fk_userid] FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User]([UserID])
)
GO

print '' print '*** inserting Sponsor sample data ***'
GO
INSERT INTO [dbo].[Sponsor] (
	[SponsorID],
	[UserID],
	[Name],
	[ContactPerson],
	[ContactEmail],
	[ContactPhone]
) VALUES
	('67676767-6767-6767-6767-676767676767', '11111111-1111-1111-1111-111111111111', 'Google', 'John Google', 'joogle@gmail.com', '1111111111'),
	('69696969-6969-6969-6969-696969696969', '11111111-1111-1111-1111-111111111111', 'Taco Bell', 'Bella Taco', 'btaco@tbell.com', '1111111112')
GO	

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			02/02/2026
Summary:			Selects everything from the Sponsors table
Last Updated By:	Ryan VandenBerg
Last Updated:		02/02/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_select_all_sponsors ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_sponsors]
AS	
	BEGIN
		SELECT	[SponsorID], [UserID], [Name], [Active], [ContactPerson], [ContactEmail], 
				[ContactPhone], [Description], [Notes], [Image]
		FROM	[Sponsor]
	END
GO

print '' print '*** creating procedure sp_select_sponsor_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_sponsor_by_id]
(
	@SponsorID	nvarchar(50)
)
AS
	BEGIN
		SELECT	[SponsorID], [UserID], [Name], [Active], [ContactPerson], [ContactEmail], 
				[ContactPhone], [Description], [Notes], [Image]
		FROM	[Sponsor]
		WHERE	[SponsorID] = @SponsorID
	END
GO

print '' print 'Ending Ryan VandenBerg'