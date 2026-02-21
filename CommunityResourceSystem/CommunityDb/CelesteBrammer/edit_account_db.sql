print '' print 'Starting Celestes edit_account_db.sql'
GO
USE [communityDb]
GO

print '' print '*** Beginning Celeste Brammer ***'
GO


/*
<Summary>
Creator:			Celeste Brammer
Created:			1/24/2026
Summary:			Updates a user in the UserAccount table
Last Updated By:	Celeste Brammer
Last Updated:		2/11/2026
What Was Changed:	Added NewStreetAddress parameter
<Summary>
*/
print '' print '*** creating sp_update_useraccount'
GO
CREATE PROCEDURE [sp_update_useraccount]
	(
		@UserAccountId		[nvarchar](50),
		@NewEmail			[nvarchar](255),
		@NewGivenName		[nvarchar](100),
        @NewFamilyName		[nvarchar](100),
        @NewPhoneNumber		[nvarchar](20),
        @NewZipCode			[nvarchar](15),
		@NewStreetAddress	[nvarchar](100)
	)
AS
		BEGIN
			UPDATE [User]
			SET	[Email] = @NewEmail,
				[GivenName] = @NewGivenName, 
				[FamilyName] = @NewFamilyName, 
				[PhoneNumber] = @NewPhoneNumber, 
				[ZipCode] = @NewZipCode,
				[StreetAddress] = @NewStreetAddress
				
			WHERE [UserId] = @UserAccountId
			
			RETURN @@ROWCOUNT
		END
GO

print '' print '*** Ending of Celeste Brammer ***'
GO