print '' print '*** using communityDb'
GO
USE [communityDb]
GO
print '' print ' Beginning Edward McKeown - CRS-SYS-103 User Settings '
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/28/2026
Summary:            Creates the UserSettings table for CRS-SYS-103.
                    Stores per-user application preferences keyed to UserID.
                    MVP columns: MessagesOptIn (mirrors User.MessagesStatus),
                    Theme (light/dark), and FontSize (small/medium/large).
                    The UserID foreign key references [User].[UserID].
Last Updated By:    Edward McKeown
Last Updated:       03/28/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================

print '' print '*** Creating table UserSettings'
GO
CREATE TABLE [dbo].[UserSettings]
(
    [SettingsID]     [int]           IDENTITY(1,1)   NOT NULL,
    [UserID]         [nvarchar](50)                  NOT NULL,
    [MessagesOptIn]  [bit]                           NOT NULL  DEFAULT 1,
    [Theme]          [nvarchar](20)                  NOT NULL  DEFAULT 'light',
    [FontSize]       [nvarchar](20)                  NOT NULL  DEFAULT 'medium',
    [LastUpdated]    [datetime]                      NOT NULL  DEFAULT GETDATE(),
    CONSTRAINT [PK_UserSettings]     PRIMARY KEY CLUSTERED ([SettingsID] ASC),
    CONSTRAINT [UQ_UserSettings_UserID] UNIQUE ([UserID]),
    CONSTRAINT [FK_UserSettings_User]
        FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
        ON DELETE CASCADE
)
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/28/2026
Summary:            Retrieves user settings for a given UserID.
                    Returns one row, or empty if settings have not yet been saved.
Last Updated By:    Edward McKeown
Last Updated:       03/28/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** create procedure sp_select_user_settings_by_userID'
GO
CREATE PROCEDURE [dbo].[sp_select_user_settings_by_userID]
(
    @UserID  [nvarchar](50)
)
AS
    BEGIN
        SELECT  [SettingsID]
               ,[UserID]
               ,[MessagesOptIn]
               ,[Theme]
               ,[FontSize]
               ,[LastUpdated]
        FROM    [dbo].[UserSettings]
        WHERE   [UserID] = @UserID
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/28/2026
Summary:            Inserts a new UserSettings row for the given UserID.
                    Called the first time a user saves their settings.
Last Updated By:    Edward McKeown
Last Updated:       03/28/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** create procedure sp_insert_user_settings'
GO
CREATE PROCEDURE [dbo].[sp_insert_user_settings]
(
    @UserID         [nvarchar](50)
   ,@MessagesOptIn  [bit]
   ,@Theme          [nvarchar](20)
   ,@FontSize       [nvarchar](20)
)
AS
    BEGIN
        INSERT INTO [dbo].[UserSettings]
               ([UserID], [MessagesOptIn], [Theme], [FontSize], [LastUpdated])
        VALUES (@UserID, @MessagesOptIn, @Theme, @FontSize, GETDATE())

        RETURN @@ROWCOUNT
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/28/2026
Summary:            Updates an existing UserSettings row identified by UserID.
                    Called when the user saves changed preferences.
Last Updated By:    Edward McKeown
Last Updated:       03/28/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** create procedure sp_update_user_settings'
GO
CREATE PROCEDURE [dbo].[sp_update_user_settings]
(
    @UserID         [nvarchar](50)
   ,@MessagesOptIn  [bit]
   ,@Theme          [nvarchar](20)
   ,@FontSize       [nvarchar](20)
)
AS
    BEGIN
        UPDATE  [dbo].[UserSettings]
        SET     [MessagesOptIn]  = @MessagesOptIn
               ,[Theme]          = @Theme
               ,[FontSize]       = @FontSize
               ,[LastUpdated]    = GETDATE()
        WHERE   [UserID] = @UserID

        RETURN @@ROWCOUNT
    END
GO

print '' print ' Ending Edward McKeown - CRS-SYS-103 User Settings '
GO