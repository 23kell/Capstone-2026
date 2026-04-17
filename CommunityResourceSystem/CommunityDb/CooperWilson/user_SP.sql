print '' print '*** using communityDb'
GO
USE [communityDb]
GO
print '' print ' Beginning Cooper Wilson '
GO

/*
<Summary>
Creator: 			Cooper Wilson
Created:			02/03/2026
Summary:			Stored procedure for a user to change their password
Last Updated By:
Last Updated:
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_user_password'
GO
CREATE PROCEDURE [dbo].[sp_update_user_password]
(
	@UserID					[nvarchar](50)
	, @OldPasswordHash		[nvarchar](100)
	, @NewPasswordHash		[nvarchar](100)
)
AS
	BEGIN
		UPDATE [User]
		SET 
			[PasswordHash] = @NewPasswordHash
		WHERE [UserID] = @UserID
		AND [PasswordHash] = @OldPasswordHash
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: 			Cooper Wilson
Created:			02/03/2026
Summary:			Stored procedure for deactivating a user
Last Updated By:
Last Updated:
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_deactivate_user_by_email'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_user_by_email]
(
	@Email		[NVARCHAR](255)
)
AS
	BEGIN
		UPDATE [User]
		SET 
			[IsActive] = 0
		WHERE [Email] = @Email
		RETURN @@ROWCOUNT
	END
GO


print '' print ' Ending Cooper Wilson '
GO