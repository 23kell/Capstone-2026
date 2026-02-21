print '' print 'Starting Celestes create_account_db.sql'
GO
USE [communityDb]
GO

print '' print '*** Beginning Celeste Brammer ***'
GO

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

print '' print '*** Ending Celeste Brammer ***'
GO
