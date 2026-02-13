/*
<Summary>
Creator: Yahya Halim
Created: 02/12/2026
Summary: Create RestrictedUser table for ban functionality with Active column for soft deletes
Last Updated By: Yahya Halim
Last Updated: 02/12/2026
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** using communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** adding Banned role if it does not exist ***'
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[Role] WHERE [RoleID] = 'Banned')
BEGIN
    INSERT INTO [dbo].[Role] ([RoleID], [RoleDescription], [IsAdmin])
    VALUES ('Banned', 'Banned User', 0)
    PRINT 'Banned role added successfully'
END
ELSE
BEGIN
    PRINT 'Banned role already exists'
END
GO

print '' print '*** creating RestrictedUser table with Active column ***'
GO
CREATE TABLE [dbo].[RestrictedUser] (
	[RestrictedUserID]	[int] IDENTITY(100000, 1)	NOT NULL,
	[UserID]			[nvarchar](50)				NOT NULL,
	[RestrictedByUserID][nvarchar](50)				NOT NULL,
	[RestrictionType]	[nvarchar](50)				NOT NULL,
	[RestrictionReason]	[nvarchar](255)				NULL,
	[RestrictedAt]		[datetime]					NOT NULL DEFAULT GETDATE(),
	[ExpirationDate]	[datetime]					NULL,
	[RestrictionScope]	[nvarchar](100)				NULL,
	[Active]			[bit]						NOT NULL DEFAULT 1,
	CONSTRAINT [pk_restricteduserid] PRIMARY KEY([RestrictedUserID] ASC),
	CONSTRAINT [fk_restricteduser_userid] FOREIGN KEY([UserID])
		REFERENCES [User]([UserID]),
	CONSTRAINT [fk_restricteduser_restrictedbyuserid] FOREIGN KEY([RestrictedByUserID])
		REFERENCES [User]([UserID])
)
GO

print '' print '*** inserting sample RestrictedUser records ***'
GO
INSERT INTO [dbo].[RestrictedUser]
	([UserID], [RestrictedByUserID], [RestrictionType], [RestrictionReason], [ExpirationDate], [RestrictionScope], [Active])
VALUES
	('33333333-3333-3333-3333-333333333333', '11111111-1111-1111-1111-111111111111', 'Ban', 'Repeated violations of terms of service.', '2027-01-01', 'Full System', 1),
	('22222222-2222-2222-2222-222222222222', '11111111-1111-1111-1111-111111111111', 'Warning', 'Minor disturbance in community center.', '2024-06-01', 'Community Center', 1),
	('33333333-3333-3333-3333-333333333333', '11111111-1111-1111-1111-111111111111', 'Suspension', 'Investigation into fraudulent activity.', DATEADD(day, 30, GETDATE()), 'Financial Services', 1);
GO

/* ============================================
   PART 4: CREATE HELPER PROCEDURES
   ============================================ */

print '' print '*** creating sp_add_user_role helper procedure ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_add_user_role]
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
        SELECT 1 AS [RowsAffected];
    END
    ELSE
    BEGIN
        SELECT 0 AS [RowsAffected];
    END
END
GO

print '' print '*** creating sp_remove_user_role helper procedure ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_remove_user_role]
    (
        @UserID [nvarchar](50),
        @RoleID [nvarchar](50)
    )
AS
BEGIN
    DELETE FROM [dbo].[UserRole] 
    WHERE [UserID] = @UserID AND [RoleID] = @RoleID;
    SELECT @@ROWCOUNT AS [RowsAffected];
END
GO

/* ============================================
   PART 5: CREATE CORE BAN STORED PROCEDURES
   ============================================ */

print '' print '*** creating sp_insert_restricteduser ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_restricteduser]
    (
        @UserID             [nvarchar](50),
        @RestrictedByUserID [nvarchar](50),
        @RestrictionType    [nvarchar](50),
        @RestrictionReason  [nvarchar](255),
        @ExpirationDate     [datetime],
        @RestrictionScope   [nvarchar](100)
    )
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @NewID INT;
    
    INSERT INTO [dbo].[RestrictedUser]
        ([UserID], [RestrictedByUserID], [RestrictionType], [RestrictionReason], 
         [ExpirationDate], [RestrictionScope], [Active])
    VALUES
        (@UserID, @RestrictedByUserID, @RestrictionType, @RestrictionReason, 
         @ExpirationDate, @RestrictionScope, 1);
    
    SET @NewID = SCOPE_IDENTITY();
    
    EXEC [dbo].[sp_add_user_role] @UserID, 'Banned';
    
    SELECT @NewID AS [NewRestrictedUserID];
END
GO

print '' print '*** creating sp_delete_restricteduser ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_restricteduser]
    (
        @RestrictedUserID   [int]
    )
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @UserID [nvarchar](50);
    
    SELECT @UserID = [UserID] 
    FROM [dbo].[RestrictedUser] 
    WHERE [RestrictedUserID] = @RestrictedUserID;
    
    UPDATE [dbo].[RestrictedUser]
    SET [Active] = 0
    WHERE [RestrictedUserID] = @RestrictedUserID;
    
    IF NOT EXISTS (
        SELECT 1 
        FROM [dbo].[RestrictedUser] 
        WHERE [UserID] = @UserID 
          AND [Active] = 1 
          AND ([ExpirationDate] IS NULL OR [ExpirationDate] > GETDATE())
    )
    BEGIN
        EXEC [dbo].[sp_remove_user_role] @UserID, 'Banned';
    END
    
    SELECT @@ROWCOUNT AS [RowsAffected];
END
GO

print '' print '*** creating sp_select_restricteduser_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_restricteduser_by_id]
    (
        @RestrictedUserID   [int]
    )
AS
BEGIN
    SELECT  R.[RestrictedUserID], 
            R.[UserID], 
            R.[RestrictedByUserID], 
            R.[RestrictionType], 
            R.[RestrictionReason], 
            R.[RestrictedAt], 
            R.[ExpirationDate], 
            R.[RestrictionScope],
            R.[Active],
            U.[Email],
            U.[GivenName],
            U.[FamilyName],
            U.[PhoneNumber]
    FROM    [dbo].[RestrictedUser] R
    JOIN    [dbo].[User] U ON R.[UserID] = U.[UserID]
    WHERE   R.[RestrictedUserID] = @RestrictedUserID;
END
GO

print '' print '*** creating sp_select_restricteduser_by_userid ***'
GO
CREATE PROCEDURE [dbo].[sp_select_restricteduser_by_userid]
    (
        @UserID [nvarchar](50)
    )
AS
BEGIN
    SELECT  R.[RestrictedUserID], 
            R.[UserID], 
            R.[RestrictedByUserID], 
            R.[RestrictionType], 
            R.[RestrictionReason], 
            R.[RestrictedAt], 
            R.[ExpirationDate], 
            R.[RestrictionScope],
            R.[Active],
            U.[Email],
            U.[GivenName],
            U.[FamilyName],
            U.[PhoneNumber]
    FROM    [dbo].[RestrictedUser] R
    JOIN    [dbo].[User] U ON R.[UserID] = U.[UserID]
    WHERE   R.[UserID] = @UserID
    ORDER BY R.[RestrictedAt] DESC;
END
GO

print '' print '*** creating sp_update_restricteduser ***'
GO
CREATE PROCEDURE [dbo].[sp_update_restricteduser]
    (
        @RestrictedUserID   [int],
        @RestrictionType    [nvarchar](50),
        @RestrictionReason  [nvarchar](255),
        @ExpirationDate     [datetime],
        @RestrictionScope   [nvarchar](100),
        @OldRestrictionType [nvarchar](50),
        @OldRestrictionReason [nvarchar](255),
        @OldExpirationDate  [datetime],
        @OldRestrictionScope [nvarchar](100)
    )
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE  [dbo].[RestrictedUser]
    SET     [RestrictionType] = @RestrictionType,
            [RestrictionReason] = @RestrictionReason,
            [ExpirationDate] = @ExpirationDate,
            [RestrictionScope] = @RestrictionScope
    WHERE   [RestrictedUserID] = @RestrictedUserID
      AND   [RestrictionType] = @OldRestrictionType
      AND   ([RestrictionReason] = @OldRestrictionReason OR ([RestrictionReason] IS NULL AND @OldRestrictionReason IS NULL))
      AND   ([ExpirationDate] = @OldExpirationDate OR ([ExpirationDate] IS NULL AND @OldExpirationDate IS NULL))
      AND   ([RestrictionScope] = @OldRestrictionScope OR ([RestrictionScope] IS NULL AND @OldRestrictionScope IS NULL));
    
    SELECT @@ROWCOUNT AS [RowsAffected];
END
GO

print '' print '*** creating sp_select_active_restrictions ***'
GO
CREATE PROCEDURE [dbo].[sp_select_active_restrictions]
    (
        @UserID [nvarchar](50)
    )
AS
BEGIN
    SELECT  R.[RestrictedUserID], 
            R.[UserID], 
            R.[RestrictedByUserID], 
            R.[RestrictionType], 
            R.[RestrictionReason], 
            R.[RestrictedAt], 
            R.[ExpirationDate], 
            R.[RestrictionScope],
            R.[Active],
            U.[Email],
            U.[GivenName],
            U.[FamilyName],
            U.[PhoneNumber]
    FROM    [dbo].[RestrictedUser] R
    JOIN    [dbo].[User] U ON R.[UserID] = U.[UserID]
    WHERE   (R.[UserID] = @UserID OR @UserID IS NULL)
      AND   R.[Active] = 1
      AND   (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
    ORDER BY R.[RestrictedAt] DESC;
END
GO

print '' print '*** creating sp_check_user_restricted ***'
GO
CREATE PROCEDURE [dbo].[sp_check_user_restricted]
    (
        @UserID [nvarchar](50)
    )
AS
BEGIN
    SELECT  COUNT([RestrictedUserID])
    FROM    [dbo].[RestrictedUser]
    WHERE   [UserID] = @UserID
      AND   [Active] = 1
      AND   ([ExpirationDate] IS NULL OR [ExpirationDate] > GETDATE());
END
GO

print '' print '*** creating sp_select_all_restrictions ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_restrictions]
AS
BEGIN
    SELECT  R.[RestrictedUserID], 
            R.[UserID], 
            R.[RestrictedByUserID], 
            R.[RestrictionType], 
            R.[RestrictionReason], 
            R.[RestrictedAt], 
            R.[ExpirationDate], 
            R.[RestrictionScope],
            R.[Active],
            U.[Email],
            U.[GivenName],
            U.[FamilyName],
            U.[PhoneNumber]
    FROM    [dbo].[RestrictedUser] R
    JOIN    [dbo].[User] U ON R.[UserID] = U.[UserID]
    ORDER BY R.[RestrictedAt] DESC;
END
GO

/* ============================================
   PART 6: CREATE BAN MANAGEMENT UTILITY PROCEDURES
   ============================================ */

print '' print '*** creating sp_select_users_for_ban ***'
GO
CREATE PROCEDURE [dbo].[sp_select_users_for_ban]
AS
BEGIN
    SELECT  U.[UserID], 
            U.[Email], 
            U.[GivenName], 
            U.[FamilyName], 
            U.[PhoneNumber], 
            U.[ZipCode], 
            U.[StreetAddress], 
            U.[IsActive], 
            U.[DateTimeout], 
            U.[CreatedAt], 
            U.[MessagesStatus]
    FROM [dbo].[User] U
    WHERE U.[IsActive] = 1
    ORDER BY U.[FamilyName], U.[GivenName];
END
GO

print '' print '*** creating sp_select_banned_users ***'
GO
CREATE PROCEDURE [dbo].[sp_select_banned_users]
AS
BEGIN
    SELECT DISTINCT
        U.[UserID],
        U.[Email],
        U.[GivenName],
        U.[FamilyName],
        U.[PhoneNumber],
        U.[ZipCode],
        U.[StreetAddress],
        U.[IsActive],
        (SELECT TOP 1 [RestrictionReason] 
         FROM [dbo].[RestrictedUser] R 
         WHERE R.[UserID] = U.[UserID] 
           AND R.[Active] = 1 
           AND (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
         ORDER BY R.[RestrictedAt] DESC) AS [CurrentBanReason],
        (SELECT TOP 1 [RestrictedAt] 
         FROM [dbo].[RestrictedUser] R 
         WHERE R.[UserID] = U.[UserID] 
           AND R.[Active] = 1 
           AND (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
         ORDER BY R.[RestrictedAt] DESC) AS [BannedAt],
        (SELECT TOP 1 [ExpirationDate] 
         FROM [dbo].[RestrictedUser] R 
         WHERE R.[UserID] = U.[UserID] 
           AND R.[Active] = 1 
           AND (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
         ORDER BY R.[RestrictedAt] DESC) AS [BanExpirationDate]
    FROM [dbo].[User] U
    WHERE EXISTS (
        SELECT 1 
        FROM [dbo].[RestrictedUser] R 
        WHERE R.[UserID] = U.[UserID] 
          AND R.[Active] = 1 
          AND (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
    )
    ORDER BY [BannedAt] DESC;
END
GO

print '' print '*** creating sp_select_user_by_id_for_ban ***'
GO
CREATE PROCEDURE [dbo].[sp_select_user_by_id_for_ban]
    (
        @UserID [nvarchar](50)
    )
AS
BEGIN
    SELECT  U.[UserID], 
            U.[Email], 
            U.[GivenName], 
            U.[FamilyName], 
            U.[PhoneNumber], 
            U.[ZipCode], 
            U.[StreetAddress], 
            U.[IsActive], 
            U.[DateTimeout], 
            U.[CreatedAt], 
            U.[MessagesStatus],
            (SELECT COUNT(*) FROM [dbo].[RestrictedUser] R WHERE R.[UserID] = U.[UserID]) AS [TotalBanCount],
            (SELECT COUNT(*) FROM [dbo].[RestrictedUser] R WHERE R.[UserID] = U.[UserID] AND R.[Active] = 1) AS [ActiveBanCount],
            CASE 
                WHEN EXISTS (
                    SELECT 1 
                    FROM [dbo].[RestrictedUser] R 
                    WHERE R.[UserID] = U.[UserID] 
                      AND R.[Active] = 1 
                      AND (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
                ) THEN 1 
                ELSE 0 
            END AS [IsCurrentlyBanned]
    FROM [dbo].[User] U
    WHERE U.[UserID] = @UserID;
END
GO

print '' print '*** creating sp_verify_admin_for_ban ***'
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
            FROM [dbo].[UserRole] UR
            JOIN [dbo].[Role] R ON UR.[RoleID] = R.[RoleID]
            WHERE UR.[UserID] = @UserID 
              AND R.[IsAdmin] = 1
        ) THEN 1 
        ELSE 0 
    END AS [IsAdmin];
END
GO

print '' print '*** creating sp_select_admin_users ***'
GO
CREATE PROCEDURE [dbo].[sp_select_admin_users]
AS
BEGIN
    SELECT DISTINCT
        U.[UserID],
        U.[Email],
        U.[GivenName],
        U.[FamilyName]
    FROM [dbo].[User] U
    JOIN [dbo].[UserRole] UR ON U.[UserID] = UR.[UserID]
    JOIN [dbo].[Role] R ON UR.[RoleID] = R.[RoleID]
    WHERE U.[IsActive] = 1 
      AND R.[IsAdmin] = 1
    ORDER BY U.[FamilyName], U.[GivenName];
END
GO

/* ============================================
   PART 7: UPDATE LOGIN PROCEDURE FOR BANNED USERS
   ============================================ */

print '' print '*** updating sp_validate_user_login to allow banned users to authenticate ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_validate_user_login]
    (
        @Email          [nvarchar](255),
        @PasswordHash   [nvarchar](100)
    )
AS
BEGIN
    SELECT COUNT([UserID])
    FROM    [User]
    WHERE   [Email] = @Email
        AND [PasswordHash] = @PasswordHash
        AND [IsActive] = 1;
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

print '' print '*** creating sp_select_users ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_users]
AS
BEGIN
    SELECT  U.[UserID], 
            U.[Email], 
            U.[GivenName], 
            U.[FamilyName], 
            U.[PhoneNumber], 
            U.[ZipCode], 
            U.[StreetAddress], 
            U.[IsActive], 
            U.[DateTimeout], 
            U.[CreatedAt], 
            U.[MessagesStatus],
            CASE 
                WHEN EXISTS (
                    SELECT 1 
                    FROM [dbo].[RestrictedUser] R 
                    WHERE R.[UserID] = U.[UserID] 
                      AND R.[Active] = 1 
                      AND (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
                ) THEN 1 
                ELSE 0 
            END AS [IsBanned],
            (SELECT TOP 1 [RestrictionReason] 
             FROM [dbo].[RestrictedUser] R 
             WHERE R.[UserID] = U.[UserID] 
               AND R.[Active] = 1 
               AND (R.[ExpirationDate] IS NULL OR R.[ExpirationDate] > GETDATE())
             ORDER BY R.[RestrictedAt] DESC) AS [BanReason]
    FROM [dbo].[User] U
    WHERE U.[IsActive] = 1
    ORDER BY U.[FamilyName], U.[GivenName];
END
GO

print '' print '*** creating sp_select_user ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_user]
    (
        @UserID [nvarchar](50)
    )
AS
BEGIN
    SELECT [UserID], [Email], [GivenName], [FamilyName], 
           [PhoneNumber], [ZipCode], [StreetAddress], 
           [IsActive], [DateTimeout], [CreatedAt], [MessagesStatus]
    FROM [dbo].[User]
    WHERE [UserID] = @UserID;
END
GO