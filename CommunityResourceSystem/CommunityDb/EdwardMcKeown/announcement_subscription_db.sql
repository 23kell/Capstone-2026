/*
================================================================================
    Community Resource Support (CRS) System
    Announcement Subscription Module - Complete Database Script
================================================================================

    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Creates AnnouncementSubscription table and stored procedures
             for managing recipient announcement subscriptions.
             A subscription links a UserID to an announcement GroupsName,
             allowing recipients to indicate which provider groups they
             want announcements from.
             Simplified implementation: stores preferences only.
             Delivery mechanism is a future enhancement.

    User Stories Covered:
        CRS-SR-42: Subscribe for Announcements

    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>

================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown: Announcement Subscription ***'
GO

-- ============================================================================
-- TABLE CREATION
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: AnnouncementSubscription table stores a recipient's subscription
             preferences. Each row represents one UserID subscribing to one
             GroupsName. GroupsName matches the Announcement.GroupsName column
             so the system can filter announcements for the subscriber.
             Active = 1 means currently subscribed; 0 means unsubscribed.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating AnnouncementSubscription Table ***'
GO
CREATE TABLE [dbo].[AnnouncementSubscription]
(
    [SubscriptionID]    [int]           IDENTITY(1,1)   NOT NULL,
    [UserID]            [nvarchar](50)                  NOT NULL,
    [GroupsName]         [nvarchar](50)                  NOT NULL,
    [SubscribedAt]      [datetime]      DEFAULT GETDATE() NOT NULL,
    [Active]            [bit]           DEFAULT 1        NOT NULL,

    CONSTRAINT [pk_announcementsubscription] PRIMARY KEY ([SubscriptionID] ASC),
    CONSTRAINT [fk_announcementsub_userid]
        FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [uq_announcementsub_user_group]
        UNIQUE ([UserID], [GroupsName])
)
GO

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Inserts a new subscription record for a user/group pair.
             If the user already has an inactive subscription to this group,
             it reactivates it rather than inserting a duplicate.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_announcement_subscription ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_announcement_subscription]
(
    @UserID     [nvarchar](50),
    @GroupsName  [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM [dbo].[AnnouncementSubscription]
        WHERE [UserID] = @UserID AND [GroupsName] = @GroupsName
    )
    BEGIN
        -- Reactivate if previously unsubscribed
        UPDATE [dbo].[AnnouncementSubscription]
        SET    [Active] = 1
        WHERE  [UserID] = @UserID AND [GroupsName] = @GroupsName;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[AnnouncementSubscription]
            ([UserID], [GroupsName])
        VALUES
            (@UserID, @GroupsName);
    END

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Soft-deletes a subscription by setting Active = 0.
             Preserves the subscription record for audit purposes.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_deactivate_announcement_subscription ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_announcement_subscription]
(
    @UserID     [nvarchar](50),
    @GroupsName  [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[AnnouncementSubscription]
    SET    [Active] = 0
    WHERE  [UserID] = @UserID
      AND  [GroupsName] = @GroupsName
      AND  [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves all active subscriptions for a given user.
             Used to populate the subscription management page.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_subscriptions_by_user ***'
GO
CREATE PROCEDURE [dbo].[sp_select_subscriptions_by_user]
(
    @UserID [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [SubscriptionID],
            [UserID],
            [GroupsName],
            [SubscribedAt],
            [Active]
    FROM    [dbo].[AnnouncementSubscription]
    WHERE   [UserID]  = @UserID
      AND   [Active]  = 1
    ORDER BY [GroupsName] ASC;
END
GO

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves all distinct GroupsName values from the Announcement
             table. Used to populate the available groups dropdown so
             recipients can choose which groups to subscribe to.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_announcement_groups ***'
GO
CREATE PROCEDURE [dbo].[sp_select_announcement_groups]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT [GroupsName]
    FROM   [dbo].[Announcement]
    WHERE  [GroupsName] IS NOT NULL
      AND  [GroupsName] != ''
    ORDER BY [GroupsName] ASC;
END
GO

print '' print '*** End of Edward McKeown: Announcement Subscription ***'
GO