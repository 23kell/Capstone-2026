print '' print 'Starting Celestes create_account_db.sql'
GO
USE [communityDb]
GO
/*


<Summary>
Creator:			Celeste Brammer
Created:			1/23/2026
Summary:			Creation for the UserAccount table
Last Updated By:	Celeste Brammer
Last Updated:		1/23/2026
What Was Changed:	Initial creation
<Summary>

print '' print '*** creating UserAccount table'
GO
CREATE TABLE [UserAccount]
(
	[UserAccountId]		[nvarchar](50)	NOT NULL DEFAULT (newid()),
	[Email]				[nvarchar](255)	NOT NULL UNIQUE,
	[PasswordHash]		[nvarchar](100)	NOT NULL,
	[GivenName]			[nvarchar](100)	NOT NULL,
	[FamilyName]		[nvarchar](100)	NOT NULL,
	[PhoneNumber]		[nvarchar](20)	NULL,
	[ZipCode]			[nvarchar](15)	NOT NULL,
	[IsActive]			[bit]			NOT NULL DEFAULT 1,
	[DateTimeout]		[datetime]		NULL, Lacking proper documentation; most fields in the data dictionary are blank, so NULL is an assumption
	[CreatedAt]			[datetime]		NOT NULL DEFAULT GETDATE(),
	[MessagesStatus]	[bit]			NOT NULL DEFAULT 1,
	CONSTRAINT [pk_UserAccountId] PRIMARY KEY ([UserAccountId])
)
GO
*/

/*
<Summary>
Creator:			Celeste Brammer
Created:			1/24/2026
Summary:			Adds a user to the UserAccount table
Last Updated By:	Celeste Brammer
Last Updated:		1/24/2026
What Was Changed:	Initial creation
<Summary>
*/

print '' print '*** creating sp_insert_useraccount'
GO
CREATE PROCEDURE [sp_insert_useraccount]
	(
		@Email			[nvarchar](255),	
		@PasswordHash	[nvarchar](100),
		@GivenName		[nvarchar](100),
        @FamilyName		[nvarchar](100),
        @PhoneNumber	[nvarchar](20),
        @ZipCode		[nvarchar](15),
		@StreetAddress	[nvarchar](100)
	)
AS
		BEGIN
			INSERT INTO [User]
				([Email], [PasswordHash], [GivenName], [FamilyName], [PhoneNumber], [ZipCode], [StreetAddress])
				OUTPUT INSERTED.UserId
			VALUES
				(@Email, @PasswordHash, @GivenName, @FamilyName, @PhoneNumber, @ZipCode, @StreetAddress)
		END
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			2/2/2026
Summary:			Selects all emails currently in use
Last Updated By:	Celeste Brammer
Last Updated:		2/2/2026
What Was Changed:	Initial creation
<Summary>
*/
CREATE PROCEDURE [sp_select_useraccount_emails]
AS
	BEGIN
		SELECT [Email]
		FROM [dbo].[User]
	END
GO

print '' print 'End of Celestes create_account_db.sql '
GO
