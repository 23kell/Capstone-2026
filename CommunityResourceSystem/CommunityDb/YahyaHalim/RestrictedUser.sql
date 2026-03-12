print 'YAHYA HALIM CODE BEGINS - RESTRICTED USER (BAN FUNCTIONALITY)'
GO
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Yahya Halims Restricted User scripts'
GO
/*
<Summary>
Creator: Yahya Halim

Created:
02/12/2026

Summary:
	Create RestrictedUser table for ban functionality with Active column for soft deletes.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated column definitions and added comprehensive CRUD operations following standard format.
<Summary>
*/

print '' print '*** Inserting Banned role if it does not exist'
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[Role] WHERE [RoleID] = 'Banned')
BEGIN
    INSERT INTO [dbo].[Role] ([RoleID], [RoleDescription], [IsAdmin])
    VALUES ('Banned', 'Banned User', 0)
END
GO

print '' print '*** Creating the RestrictedUser table'
GO
CREATE TABLE [dbo].[RestrictedUser] (
	[RestrictedUserID]	[int] IDENTITY(100000, 1)	NOT NULL,
	[UserID]			[nvarchar](50)				NOT NULL,
	[RestrictedByUserID][nvarchar](50)				NOT NULL,
	[RestrictionType]	[nvarchar](50)				NOT NULL, -- 'Ban', 'Warning', 'Suspension'
	[RestrictionReason]	[text]						NULL,
	[RestrictedAt]		[datetime]					NOT NULL DEFAULT GETDATE(),
	[ExpirationDate]	[datetime]					NULL,
	[RestrictionScope]	[nvarchar](100)				NULL, -- 'Full System', 'Community Center', 'Financial Services', etc.
	[Active]			[bit]						NOT NULL DEFAULT 1,
	[CreatedAt]			[datetime]					NOT NULL DEFAULT GETDATE(),
	[UpdatedAt]			[datetime]					NOT NULL DEFAULT GETDATE(),
	[Notes]				[text]						NULL,
	CONSTRAINT [pk_restricteduserid] PRIMARY KEY([RestrictedUserID] ASC),
	CONSTRAINT [fk_restricteduser_userid] FOREIGN KEY([UserID])
		REFERENCES [dbo].[User]([UserID]),
	CONSTRAINT [fk_restricteduser_restrictedbyuserid] FOREIGN KEY([RestrictedByUserID])
		REFERENCES [dbo].[User]([UserID])
);
GO

print '' print '*** Inserting sample RestrictedUser records'
GO
INSERT INTO [dbo].[RestrictedUser]
(
	[UserID],
	[RestrictedByUserID],
	[RestrictionType],
	[RestrictionReason],
	[ExpirationDate],
	[RestrictionScope],
	[Active],
	[Notes]
)
VALUES
(	-- Sample Restricted User 01 - Ban
	'33333333-3333-3333-3333-333333333333', -- UserID
	'11111111-1111-1111-1111-111111111111', -- RestrictedByUserID (Admin)
	'Ban',
	'Repeated violations of terms of service.',
	'2027-01-01', -- ExpirationDate
	'Full System',
	1,
	'System Restriction Note 1'
),
(	-- Sample Restricted User 02 - Warning
	'22222222-2222-2222-2222-222222222222', -- UserID
	'11111111-1111-1111-1111-111111111111', -- RestrictedByUserID (Admin)
	'Warning',
	'Minor disturbance in community center.',
	'2024-06-01', -- ExpirationDate
	'Community Center',
	1,
	'System Restriction Note 2'
),
(	-- Sample Restricted User 03 - Suspension
	'33333333-3333-3333-3333-333333333333', -- UserID
	'11111111-1111-1111-1111-111111111111', -- RestrictedByUserID (Admin)
	'Suspension',
	'Investigation into fraudulent activity.',
	DATEADD(day, 30, GETDATE()), -- ExpirationDate (30 days from now)
	'Financial Services',
	1,
	'System Restriction Note 3'
);
GO

print '' print '*** Assigning Banned role to sample restricted users'
GO
INSERT INTO [dbo].[UserRole] ([UserID], [RoleID])
VALUES
    ('33333333-3333-3333-3333-333333333333', 'Banned'),
    ('22222222-2222-2222-2222-222222222222', 'Banned')
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/12/2026

Summary:
	The general insert procedure for RestrictedUser table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** create procedure sp_insert_restricteduser'
GO
CREATE PROCEDURE [dbo].[sp_insert_restricteduser]
	(
		@UserID				[nvarchar](50),
		@RestrictedByUserID	[nvarchar](50),
		@RestrictionType	[nvarchar](50),
		@RestrictionReason	[text],
		@ExpirationDate		[datetime],
		@RestrictionScope	[nvarchar](100),
		@Notes				[text]
	)
AS
	BEGIN
		DECLARE @NewID INT;
		
		INSERT INTO [dbo].[RestrictedUser] 
		(
			[UserID],
			[RestrictedByUserID],
			[RestrictionType],
			[RestrictionReason],
			[RestrictedAt],
			[ExpirationDate],
			[RestrictionScope],
			[Active],
			[CreatedAt],
			[UpdatedAt],
			[Notes]
		)
		VALUES 
		(
			@UserID,
			@RestrictedByUserID,
			@RestrictionType,
			@RestrictionReason,
			GETDATE(), -- RestrictedAt
			@ExpirationDate,
			@RestrictionScope,
			1, -- Active
			GETDATE(), -- CreatedAt
			GETDATE(), -- UpdatedAt
			@Notes
		);
		
		SET @NewID = SCOPE_IDENTITY();
		
		-- Assign "Banned" role if restriction type is 'Ban' or 'Suspended' and not already assigned
		IF @RestrictionType = 'Ban' OR @RestrictionType = 'Suspended'
		BEGIN
			IF NOT EXISTS (
				SELECT 1 FROM [dbo].[UserRole] 
				WHERE [UserID] = @UserID AND [RoleID] = 'Banned'
			)
			BEGIN
				INSERT INTO [dbo].[UserRole] ([UserID], [RoleID])
				VALUES (@UserID, 'Banned');
			END
		END
		
		SELECT @NewID AS NewRestrictedUserID;
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/12/2026

Summary:
	The general update procedure for RestrictedUser table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** creating sp_update_restricteduser ***'
GO
CREATE PROCEDURE [dbo].[sp_update_restricteduser]
    (
        @RestrictedUserID   [int],
        @RestrictionType    [nvarchar](50),
        @RestrictionReason  [nvarchar](255),
        @ExpirationDate     [datetime],
        @RestrictionScope   [nvarchar](100),
        @Notes              [text],
        @OldRestrictionType [nvarchar](50),
        @OldRestrictionReason [nvarchar](255),
        @OldExpirationDate  [datetime],
        @OldRestrictionScope [nvarchar](100),
        @OldNotes           [text]
    )
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE  [dbo].[RestrictedUser]
    SET     [RestrictionType] = @RestrictionType,
            [RestrictionReason] = @RestrictionReason,
            [ExpirationDate] = @ExpirationDate,
            [RestrictionScope] = @RestrictionScope,
            [Notes] = @Notes,
            [UpdatedAt] = GETDATE()
    WHERE   [RestrictedUserID] = @RestrictedUserID
      AND   [RestrictionType] = @OldRestrictionType
      AND   (CAST([RestrictionReason] AS NVARCHAR(MAX)) = CAST(@OldRestrictionReason AS NVARCHAR(MAX)) 
             OR ([RestrictionReason] IS NULL AND @OldRestrictionReason IS NULL))
      AND   ([ExpirationDate] = @OldExpirationDate OR ([ExpirationDate] IS NULL AND @OldExpirationDate IS NULL))
      AND   ([RestrictionScope] = @OldRestrictionScope OR ([RestrictionScope] IS NULL AND @OldRestrictionScope IS NULL))
      AND   (CAST([Notes] AS NVARCHAR(MAX)) = CAST(@OldNotes AS NVARCHAR(MAX))
             OR ([Notes] IS NULL AND @OldNotes IS NULL));
    
    -- Update the Banned role based on the new restriction type
    IF @RestrictionType = 'Ban' OR @RestrictionType = 'Suspended'
    BEGIN
        DECLARE @UserID [nvarchar](50);
        SELECT @UserID = [UserID] FROM [dbo].[RestrictedUser] WHERE [RestrictedUserID] = @RestrictedUserID;
        
        IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [UserID] = @UserID AND [RoleID] = 'Banned')
        BEGIN
            INSERT INTO [dbo].[UserRole] ([UserID], [RoleID]) VALUES (@UserID, 'Banned');
        END
    END
    ELSE IF @RestrictionType = 'Warning'
    BEGIN
        DECLARE @UserID2 [nvarchar](50);
        SELECT @UserID2 = [UserID] FROM [dbo].[RestrictedUser] WHERE [RestrictedUserID] = @RestrictedUserID;
        
        -- Only remove if there are no other active bans/suspensions
        IF NOT EXISTS (
            SELECT 1 FROM [dbo].[RestrictedUser] 
            WHERE [UserID] = @UserID2 AND [Active] = 1 AND [RestrictedUserID] <> @RestrictedUserID
            AND ([RestrictionType] = 'Ban' OR [RestrictionType] = 'Suspended')
            AND ([ExpirationDate] IS NULL OR [ExpirationDate] > GETDATE())
        )
        BEGIN
            DELETE FROM [dbo].[UserRole] WHERE [UserID] = @UserID2 AND [RoleID] = 'Banned';
        END
    END
    
    SELECT @@ROWCOUNT;
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting one RestrictedUser table record by its ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_restricteduser_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_restricteduser_by_id]
	(
		@RestrictedUserID [int]
	)
AS
	BEGIN
		SELECT [RestrictedUserID],
			   [dbo].[RestrictedUser].[UserID],
			   [RestrictedByUserID],
			   [RestrictionType],
			   [RestrictionReason],
			   [RestrictedAt],
			   [ExpirationDate],
			   [RestrictionScope],
			   [Active],
			   [dbo].[RestrictedUser].[CreatedAt],
			   [dbo].[RestrictedUser].[UpdatedAt],
			   [dbo].[RestrictedUser].[Notes],
			   [Email],
			   [GivenName],
			   [FamilyName],
			   [PhoneNumber]
		FROM [dbo].[RestrictedUser]
		JOIN [dbo].[User] ON [dbo].[RestrictedUser].[UserID] = [dbo].[User].[UserID]
		WHERE [RestrictedUserID] = @RestrictedUserID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting RestrictedUser table records by User ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_restricteduser_by_userid'
GO
CREATE PROCEDURE [dbo].[sp_select_restricteduser_by_userid]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [RestrictedUserID],
			   [dbo].[RestrictedUser].[UserID],
			   [RestrictedByUserID],
			   [RestrictionType],
			   [RestrictionReason],
			   [RestrictedAt],
			   [ExpirationDate],
			   [RestrictionScope],
			   [Active],
			   [dbo].[RestrictedUser].[CreatedAt],
			   [dbo].[RestrictedUser].[UpdatedAt],
			   [dbo].[RestrictedUser].[Notes],
			   [Email],
			   [GivenName],
			   [FamilyName],
			   [PhoneNumber]
		FROM [dbo].[RestrictedUser]
		JOIN [dbo].[User] ON [dbo].[RestrictedUser].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[RestrictedUser].[UserID] = @UserID
		ORDER BY [RestrictedAt] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting all active RestrictedUser records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_active_restrictions'
GO
CREATE PROCEDURE [dbo].[sp_select_active_restrictions]
	(
		@UserID [nvarchar](50) = NULL
	)
AS
	BEGIN
		SELECT [RestrictedUserID],
			   [dbo].[RestrictedUser].[UserID],
			   [RestrictedByUserID],
			   [RestrictionType],
			   [RestrictionReason],
			   [RestrictedAt],
			   [ExpirationDate],
			   [RestrictionScope],
			   [Active],
			   [dbo].[RestrictedUser].[CreatedAt],
			   [dbo].[RestrictedUser].[UpdatedAt],
			   [dbo].[RestrictedUser].[Notes],
			   [Email],
			   [GivenName],
			   [FamilyName],
			   [PhoneNumber]
		FROM [dbo].[RestrictedUser]
		JOIN [dbo].[User] ON [dbo].[RestrictedUser].[UserID] = [dbo].[User].[UserID]
		WHERE [Active] = 1
		  AND ([ExpirationDate] IS NULL OR [ExpirationDate] > GETDATE())
		  AND (@UserID IS NULL OR [dbo].[RestrictedUser].[UserID] = @UserID)
		ORDER BY [RestrictedAt] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting all RestrictedUser records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_all_restrictions'
GO
CREATE PROCEDURE [dbo].[sp_select_all_restrictions]
AS
	BEGIN
		SELECT [RestrictedUserID],
			   [dbo].[RestrictedUser].[UserID],
			   [RestrictedByUserID],
			   [RestrictionType],
			   [RestrictionReason],
			   [RestrictedAt],
			   [ExpirationDate],
			   [RestrictionScope],
			   [Active],
			   [dbo].[RestrictedUser].[CreatedAt],
			   [dbo].[RestrictedUser].[UpdatedAt],
			   [dbo].[RestrictedUser].[Notes],
			   [Email],
			   [GivenName],
			   [FamilyName],
			   [PhoneNumber]
		FROM [dbo].[RestrictedUser]
		JOIN [dbo].[User] ON [dbo].[RestrictedUser].[UserID] = [dbo].[User].[UserID]
		ORDER BY [RestrictedAt] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to check if a user is currently restricted.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_check_user_restricted'
GO
CREATE PROCEDURE [dbo].[sp_check_user_restricted]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT COUNT(*) AS RestrictionCount
		FROM [dbo].[RestrictedUser]
		WHERE [UserID] = @UserID
		  AND [Active] = 1
		  AND ([ExpirationDate] IS NULL OR [ExpirationDate] > GETDATE())
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The soft delete procedure for RestrictedUser table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_soft_delete_restricteduser'
GO
CREATE PROCEDURE [dbo].[sp_soft_delete_restricteduser]
	(
		@RestrictedUserID [int]
	)
AS
	BEGIN
		DECLARE @UserID [nvarchar](50);
		
		SELECT @UserID = [UserID] 
		FROM [dbo].[RestrictedUser] 
		WHERE [RestrictedUserID] = @RestrictedUserID;
		
		UPDATE [dbo].[RestrictedUser]
		SET [Active] = 0,
			[UpdatedAt] = GETDATE()
		WHERE [RestrictedUserID] = @RestrictedUserID;
		
		-- Check if there are no other active bans or suspensions for this user
		IF NOT EXISTS (
			SELECT 1 
			FROM [dbo].[RestrictedUser] 
			WHERE [UserID] = @UserID 
			  AND ([RestrictionType] = 'Ban' OR [RestrictionType] = 'Suspended')
			  AND [Active] = 1 
			  AND ([ExpirationDate] IS NULL OR [ExpirationDate] > GETDATE())
		)
		BEGIN
			DELETE FROM [dbo].[UserRole] 
			WHERE [UserID] = @UserID AND [RoleID] = 'Banned';
		END
		
		SELECT @@ROWCOUNT AS RowsAffected;
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The hard delete procedure for RestrictedUser table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_restricteduser'
GO
CREATE PROCEDURE [dbo].[sp_delete_restricteduser]
	(
		@RestrictedUserID [int]
	)
AS
	BEGIN
		DECLARE @UserID [nvarchar](50);
		
		SELECT @UserID = [UserID] 
		FROM [dbo].[RestrictedUser] 
		WHERE [RestrictedUserID] = @RestrictedUserID;
		
		DELETE FROM [dbo].[RestrictedUser]
		WHERE [RestrictedUserID] = @RestrictedUserID;
		
		-- Check if there are no other active bans or suspensions for this user
		IF NOT EXISTS (
			SELECT 1 
			FROM [dbo].[RestrictedUser] 
			WHERE [UserID] = @UserID 
			  AND ([RestrictionType] = 'Ban' OR [RestrictionType] = 'Suspended')
			  AND [Active] = 1 
			  AND ([ExpirationDate] IS NULL OR [ExpirationDate] > GETDATE())
		)
		BEGIN
			DELETE FROM [dbo].[UserRole] 
			WHERE [UserID] = @UserID AND [RoleID] = 'Banned';
		END
		
		SELECT @@ROWCOUNT AS RowsAffected;
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The helper procedure to add a user role.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_add_user_role'
GO
CREATE PROCEDURE [dbo].[sp_add_user_role]
	(
		@UserID [nvarchar](50),
		@RoleID [nvarchar](50)
	)
AS
BEGIN
	IF NOT EXISTS (
		SELECT 1 FROM [dbo].[UserRole] 
		WHERE [UserID] = @UserID AND [RoleID] = @RoleID
	)
	BEGIN
		INSERT INTO [dbo].[UserRole] ([UserID], [RoleID])
		VALUES (@UserID, @RoleID);
		
		SELECT 1 AS RowsAffected;
	END
	ELSE
	BEGIN
		SELECT 0 AS RowsAffected;
	END
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The helper procedure to remove a user role.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_remove_user_role'
GO
CREATE PROCEDURE [dbo].[sp_remove_user_role]
	(
		@UserID [nvarchar](50),
		@RoleID [nvarchar](50)
	)
AS
BEGIN
	DELETE FROM [dbo].[UserRole] 
	WHERE [UserID] = @UserID AND [RoleID] = @RoleID;
	
	SELECT @@ROWCOUNT AS RowsAffected;
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to verify if a user is an admin for ban operations.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_verify_admin_for_ban'
GO
CREATE PROCEDURE [dbo].[sp_verify_admin_for_ban]
	(
		@UserID [nvarchar](50)
	)
AS
BEGIN
	SELECT CASE 
		WHEN EXISTS (
			SELECT 1 
			FROM [dbo].[UserRole]
			JOIN [dbo].[Role] ON [dbo].[UserRole].[RoleID] = [dbo].[Role].[RoleID]
			WHERE [dbo].[UserRole].[UserID] = @UserID 
			  AND [dbo].[Role].[IsAdmin] = 1
		) THEN 1 
		ELSE 0 
	END AS IsAdmin;
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to select admin users for ban operations.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_admin_users'
GO
CREATE PROCEDURE [dbo].[sp_select_admin_users]
AS
BEGIN
	SELECT DISTINCT
		[dbo].[User].[UserID],
		[dbo].[User].[Email],
		[dbo].[User].[GivenName],
		[dbo].[User].[FamilyName]
	FROM [dbo].[User]
	JOIN [dbo].[UserRole] ON [dbo].[User].[UserID] = [dbo].[UserRole].[UserID]
	JOIN [dbo].[Role] ON [dbo].[UserRole].[RoleID] = [dbo].[Role].[RoleID]
	WHERE [dbo].[User].[IsActive] = 1 
	  AND [dbo].[Role].[IsAdmin] = 1
	ORDER BY [dbo].[User].[FamilyName], [dbo].[User].[GivenName];
END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 02/12/2026
Summary: Selects all users available for ban management.
Last Updated By: Yahya Halim
Last Updated: 02/20/2026
What Was Changed: Initial Creation
</Summary>
*/
print '' print '*** create procedure sp_select_users_for_ban'
GO
CREATE PROCEDURE [dbo].[sp_select_users_for_ban]
AS
BEGIN
	SELECT [UserID], [Email], [GivenName], [FamilyName], [PhoneNumber], 
	       [ZipCode], [StreetAddress], [IsActive], [DateTimeout], [CreatedAt], [MessagesStatus]
	FROM [dbo].[User]
	ORDER BY [FamilyName], [GivenName]
END
GO



print '' print '*** creating sp_select_user_by_email ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_user_by_email]
    (
        @Email [nvarchar](255)
    )
AS
BEGIN
    SELECT  [UserID], [Email], [GivenName], [FamilyName], 
            [PhoneNumber], [ZipCode], [StreetAddress], 
            [IsActive], [DateTimeout], [CreatedAt], [MessagesStatus]
    FROM [dbo].[User]
    WHERE [Email] = @Email;
END
GO

print '' print '*** creating sp_select_roles_by_email ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_roles_by_email]
    (
        @Email [nvarchar](255)
    )
AS
BEGIN
    SELECT R.[RoleID]
    FROM [dbo].[Role] R
    JOIN [dbo].[UserRole] UR ON R.[RoleID] = UR.[RoleID]
    JOIN [dbo].[User] U ON UR.[UserID] = U.[UserID]
    WHERE U.[Email] = @Email;
END
GO

