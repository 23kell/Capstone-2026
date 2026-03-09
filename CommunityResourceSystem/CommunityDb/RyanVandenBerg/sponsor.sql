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

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			03/03/2026
Summary:			Selects one item from the Sponsor table by id
Last Updated By:	Ryan VandenBerg
Last Updated:		03/03/2026
What Was Changed:	Initial Creation
<Summary>
*/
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

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			03/03/2026
Summary:			Inserts a record into the Sponsor table
Last Updated By:	Ryan VandenBerg
Last Updated:		03/03/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_insert_sponsor ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_sponsor]
(
    @UserID			[nvarchar](50),
	@Name			[nvarchar](150),
    @ContactPerson	[nvarchar](50),
    @ContactEmail	[nvarchar](50),
    @ContactPhone	[nvarchar](11),
    @Description	[nvarchar](500),
    @Notes			[nvarchar](500),
    @Image			[VARBINARY](MAX) = NULL,
	@NewSponsorID	[nvarchar](50)	OUTPUT
)
AS
BEGIN
	INSERT INTO [dbo].[Sponsor]
		([UserID], [Name], [ContactPerson], [ContactEmail], 
		[ContactPhone], [Description], [Notes], [Image])
	VALUES
		(@UserID, @Name, @ContactPerson, @ContactEmail,
			@ContactPhone, @Description, @Notes, @Image)
			
	SET @NewSponsorID = (SELECT TOP 1 SponsorID 
                         FROM [dbo].[Sponsor] 
                         WHERE UserID = @UserID 
                           AND ContactEmail = @ContactEmail)
	RETURN 0
END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			03/03/2026
Summary:			Updates a record in the Sponsor table
Last Updated By:	Ryan VandenBerg
Last Updated:		03/03/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_update_sponsor ***'
GO
CREATE PROCEDURE [dbo].[sp_update_sponsor]
(
	@SponsorID				nvarchar(50),
	@OldName				nvarchar(150),
    @OldContactPerson		nvarchar(50),
    @OldContactEmail		nvarchar(50),
    @OldContactPhone		nvarchar(11),
    @OldDescription			nvarchar(500),
    @OldNotes				nvarchar(500),
    @OldImage				VARBINARY(MAX) = NULL,
	@NewName				nvarchar(150),
    @NewContactPerson		nvarchar(50),
    @NewContactEmail		nvarchar(50),
    @NewContactPhone		nvarchar(11),
    @NewDescription			nvarchar(500),
    @NewNotes				nvarchar(500),
    @NewImage				VARBINARY(MAX) = NULL
)
AS
BEGIN
	UPDATE [dbo].[Sponsor]
	SET
		[Name] = @NewName,
        [ContactPerson] = @NewContactPerson,
        [ContactEmail] = @NewContactEmail,
        [ContactPhone] = @NewContactPhone,
        [Description] = @NewDescription,
        [Notes] = @NewNotes,
        [Image] = @NewImage
	WHERE
		[SponsorID] = @SponsorID
        AND [Name] = @OldName
        AND [ContactPerson] = @OldContactPerson
        AND [ContactEmail] = @OldContactEmail
        AND [ContactPhone] = @OldContactPhone
        AND ([Description] = @OldDescription OR ([Description] IS NULL AND @OldDescription IS NULL))
        AND ([Notes] = @OldNotes OR ([Notes] IS NULL AND @OldNotes IS NULL))
		
	RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			03/03/2026
Summary:			Deactivates a record from the Sponsor table based on id
Last Updated By:	Ryan VandenBerg
Last Updated:		03/03/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_deactivate_sponsor ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_sponsor]
(
	@SponsorID		nvarchar(50)
)
AS
BEGIN
	UPDATE [dbo].[Sponsor]
	SET [Active] = 0
	WHERE [SponsorID] = @SponsorID
	
	RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			03/03/2026
Summary:			Activates a record from the Sponsor table based on id
Last Updated By:	Ryan VandenBerg
Last Updated:		03/03/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_activate_sponsor ***'
GO
CREATE PROCEDURE [dbo].[sp_activate_sponsor]
(
	@SponsorID		nvarchar(50)
)
AS
BEGIN
	UPDATE [dbo].[Sponsor]
	SET [Active] = 1
	WHERE [SponsorID] = @SponsorID
	
	RETURN @@ROWCOUNT
END
GO

print '' print 'Ending Ryan VandenBerg'