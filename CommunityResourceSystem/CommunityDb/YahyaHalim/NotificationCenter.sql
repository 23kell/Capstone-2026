print 'YAHYA HALIM CODE BEGINS - NOTIFICATION CENTER'
GO
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Yahya Halims Notification Center scripts'
GO
/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	Simple notification table for notification center (UC-EPK-00, UC-EPK-01).

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated column definitions and added comprehensive CRUD operations following standard format.
<Summary>
*/
print '' print '*** Creating the Notification table'
GO
CREATE TABLE [dbo].[Notification] (
    [NotificationID]		[nvarchar](50)		NOT NULL,
    [UserID]				[nvarchar](50)		NOT NULL,
    [Title]					[nvarchar](200)		NOT NULL,
    [Message]				[text]				NOT NULL,
    [Type]					[nvarchar](50)		NOT NULL, -- 'Completion', 'Cancellation', 'DonationRequest', 'DonationApproval', 'DonationDecline'
    [DonationID]			[nvarchar](50)		NULL,
    [IsRead]				[bit]				NOT NULL DEFAULT 0,
    [CreatedAt]				[datetime]			NOT NULL DEFAULT GETDATE(),
    [UpdatedAt]				[datetime]			NULL DEFAULT GETDATE(),
    [Notes]					[text]				NULL,
    CONSTRAINT [pk_notificationid] PRIMARY KEY ([NotificationID] ASC),
    CONSTRAINT [fk_notification_userid] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_notification_donationid] FOREIGN KEY ([DonationID])
        REFERENCES [dbo].[Donation]([DonationID])
);
GO

print '' print '*** Inserting sample notification records'
GO
INSERT INTO [dbo].[Notification] 
(
    [NotificationID],
    [UserID],
    [Title],
    [Message],
    [Type],
    [DonationID],
    [IsRead],
    [Notes]
)
VALUES
(	-- Sample Notification 01 - Completion for Donation 1001
    'NOT-COMP-1001-001', 
    '11111111-1111-1111-1111-111111111111',
    'Donation Completed',
    'Your donation of "General Donation for Annual Fund" has been completed.',
    'Completion',
    '1001',
    1,
    'Completion notification for annual fund donation'
),
(	-- Sample Notification 02 - Completion for Donation 1002
    'NOT-COMP-1002-001',
    '11111111-1111-1111-1111-111111111111',
    'Donation Completed',
    'Your monthly recurring donation has been processed successfully.',
    'Completion',
    '1002',
    1,
    'Monthly donation completion'
),
(	-- Sample Notification 03 - Donation Request for Manager
    'NOT-REQ-1003-001',
    '55555555-5555-5555-5555-555555555555', -- Assuming this is a manager's UserID
    'New Donation Request Pending',
    'Emily Johnson has requested to donate: Scholarship Fund Donation',
    'DonationRequest',
    '1003',
    0,
    'Pending request notification for manager'
),
(	-- Sample Notification 04 - Donation Approval for Donor
    'NOT-APPR-1003-001',
    '22222222-2222-2222-2222-222222222222',
    'Your Donation Was Approved',
    'Your donation "Scholarship Fund Donation" has been approved.',
    'DonationApproval',
    '1003',
    0,
    'Approval notification sent to donor'
),
(	-- Sample Notification 05 - Donation Approval for Donor
    'NOT-APPR-1001-001',
    '11111111-1111-1111-1111-111111111111',
    'Your Donation Was Approved',
    'Your donation "General Donation for Annual Fund" has been approved.',
    'DonationApproval',
    '1001',
    1,
    'Approval notification for annual fund'
),
(	-- Sample Notification 06 - Donation Decline
    'NOT-DECL-1004-001',
    '33333333-3333-3333-3333-333333333333',
    'Donation Declined',
    'Your donation "Building Fund Contribution" has been declined due to capacity constraints.',
    'DonationDecline',
    '1004',
    0,
    'Decline notification for building fund'
),
(	-- Sample Notification 07 - Cancellation
    'NOT-CANC-1004-002',
    '33333333-3333-3333-3333-333333333333',
    'Donation Cancelled',
    'Your donation "Building Fund Contribution" has been cancelled.',
    'Cancellation',
    '1004',
    1,
    'Cancellation notification'
),
(	-- Sample Notification 08 - Unread Completion
    'NOT-COMP-1005-001',
    '44444444-4444-4444-4444-444444444444',
    'Donation Completed',
    'Your emergency relief donation has been completed and distributed.',
    'Completion',
    '1005',
    0,
    'New completion notification - unread'
),
(	-- Sample Notification 09 - Another unread for testing
    'NOT-APPR-1005-001',
    '44444444-4444-4444-4444-444444444444',
    'Donation Approved',
    'Your emergency relief donation has been approved for distribution.',
    'DonationApproval',
    '1005',
    0,
    'Approval notification - unread'
),
(	-- Sample Notification 10 - Request for another manager
    'NOT-REQ-1005-001',
    '55555555-5555-5555-5555-555555555555',
    'Emergency Relief Request',
    'Sarah Williams has requested to donate emergency relief supplies.',
    'DonationRequest',
    '1005',
    0,
    'Emergency donation request'
);
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	The general insert procedure for Notification table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** create procedure sp_insert_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_notification]
	(
		@NotificationID		[nvarchar](50),
		@UserID				[nvarchar](50),
		@Title				[nvarchar](200),
		@Message			[text],
		@Type				[nvarchar](50),
		@DonationID			[nvarchar](50),
		@IsRead				[bit],
		@Notes				[text]
	)
AS
	BEGIN
		INSERT INTO [dbo].[Notification] 
		(
			[NotificationID],
			[UserID],
			[Title],
			[Message],
			[Type],
			[DonationID],
			[IsRead],
			[CreatedAt],
			[UpdatedAt],
			[Notes]
		)
		VALUES 
		(
			@NotificationID,
			@UserID,
			@Title,
			@Message,
			@Type,
			@DonationID,
			@IsRead,
			GETDATE(), -- CreatedAt
			GETDATE(), -- UpdatedAt
			@Notes
		)
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	The general update procedure for Notification table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** create procedure sp_update_notification'
GO
CREATE PROCEDURE [dbo].[sp_update_notification]
	(
		-- Record Search Key
		@NotificationID		[nvarchar](50),
		
		-- Existing Value(s)
		@UserID				[nvarchar](50),
		@Title				[nvarchar](200),
		@Message			[text],
		@Type				[nvarchar](50),
		@DonationID			[nvarchar](50),
		@IsRead				[bit],
		@Notes				[text],
		
		-- New Value(s)
		@NewUserID			[nvarchar](50),
		@NewTitle			[nvarchar](200),
		@NewMessage			[text],
		@NewType			[nvarchar](50),
		@NewDonationID		[nvarchar](50),
		@NewIsRead			[bit],
		@NewNotes			[text]
	)
AS
	BEGIN
		UPDATE [dbo].[Notification]
		
		SET [UserID] = @NewUserID,
			[Title] = @NewTitle,
			[Message] = @NewMessage,
			[Type] = @NewType,
			[DonationID] = @NewDonationID,
			[IsRead] = @NewIsRead,
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
			
		WHERE [NotificationID] = @NotificationID
		  AND [UserID] = @UserID
		  AND [Title] = @Title
		  AND (CAST([Message] AS NVARCHAR(MAX)) = CAST(@Message AS NVARCHAR(MAX)))
		  AND [Type] = @Type
		  AND (([DonationID] = @DonationID) OR ([DonationID] IS NULL AND @DonationID IS NULL))
		  AND [IsRead] = @IsRead
		  AND (CAST([Notes] AS NVARCHAR(MAX)) = CAST(@Notes AS NVARCHAR(MAX)) 
		   OR ([Notes] IS NULL AND @Notes IS NULL))
		   
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting one Notification table record by its ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_notification_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_notification_by_id]
	(
		@NotificationID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [NotificationID],
			   [UserID],
			   [Title],
			   [Message],
			   [Type],
			   [DonationID],
			   [IsRead],
			   [CreatedAt],
			   [UpdatedAt],
			   [Notes]
		FROM [dbo].[Notification]
		WHERE [NotificationID] = @NotificationID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting Notification table records by User ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_notifications_by_user'
GO
CREATE PROCEDURE [dbo].[sp_select_notifications_by_user]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [NotificationID],
			   [UserID],
			   [Title],
			   [Message],
			   [Type],
			   [DonationID],
			   [IsRead],
			   [CreatedAt],
			   [UpdatedAt],
			   [Notes]
		FROM [dbo].[Notification]
		WHERE [UserID] = @UserID
		ORDER BY [CreatedAt] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting unread Notification table records by User ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_unread_notifications_by_user'
GO
CREATE PROCEDURE [dbo].[sp_select_unread_notifications_by_user]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [NotificationID],
			   [UserID],
			   [Title],
			   [Message],
			   [Type],
			   [DonationID],
			   [IsRead],
			   [CreatedAt],
			   [UpdatedAt],
			   [Notes]
		FROM [dbo].[Notification]
		WHERE [UserID] = @UserID
		  AND [IsRead] = 0
		ORDER BY [CreatedAt] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to update notification read status.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_notification_read_status'
GO
CREATE PROCEDURE [dbo].[sp_update_notification_read_status]
	(
		@NotificationID		[nvarchar](50),
		@IsRead				[bit]
	)
AS
	BEGIN
		UPDATE [dbo].[Notification]
		SET [IsRead] = @IsRead,
			[UpdatedAt] = GETDATE()
		WHERE [NotificationID] = @NotificationID
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to mark all notifications as read for a user.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_mark_all_notifications_read'
GO
CREATE PROCEDURE [dbo].[sp_mark_all_notifications_read]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[Notification]
		SET [IsRead] = 1,
			[UpdatedAt] = GETDATE()
		WHERE [UserID] = @UserID
		  AND [IsRead] = 0
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to get notification count for a user.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_get_notification_count_by_user'
GO
CREATE PROCEDURE [dbo].[sp_get_notification_count_by_user]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT COUNT(*) AS TotalCount,
			   SUM(CASE WHEN [IsRead] = 0 THEN 1 ELSE 0 END) AS UnreadCount
		FROM [dbo].[Notification]
		WHERE [UserID] = @UserID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The delete procedure for Notification table records by ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_notification_by_id'
GO
CREATE PROCEDURE [dbo].[sp_delete_notification_by_id]
	(
		@NotificationID [nvarchar](50)
	)
AS
	BEGIN
		DELETE FROM [dbo].[Notification]
		WHERE [NotificationID] = @NotificationID
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to delete old notifications (older than specified days).

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_old_notifications'
GO
CREATE PROCEDURE [dbo].[sp_delete_old_notifications]
	(
		@DaysOld [int] = 30
	)
AS
	BEGIN
		DELETE FROM [dbo].[Notification]
		WHERE [CreatedAt] < DATEADD(day, -@DaysOld, GETDATE())
		  AND [IsRead] = 1
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	The procedure to insert a completion notification.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated to match standard format.
<Summary>
*/
print '' print '*** create procedure sp_insert_completion_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_completion_notification]
	(
		@DonationID NVARCHAR(50)
	)
AS
	BEGIN
		DECLARE @NotificationID NVARCHAR(50)
		DECLARE @UserID NVARCHAR(50)
		DECLARE @DonationDescription NVARCHAR(500)
		
		-- Get user and donation information
		SELECT 
			@UserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		IF @UserID IS NOT NULL
		BEGIN
			-- Generate notification ID
			SET @NotificationID = 'NOT-COMP-' + CAST(NEWID() AS NVARCHAR(36))
			
			-- Insert notification record
			INSERT INTO [dbo].[Notification] (
				[NotificationID],
				[UserID],
				[Title],
				[Message],
				[Type],
				[DonationID],
				[CreatedAt],
				[UpdatedAt]
			)
			VALUES (
				@NotificationID,
				@UserID,
				'Donation Completed',
				'Your donation of ' + ISNULL(@DonationDescription, 'items') + ' has been completed.',
				'Completion',
				@DonationID,
				GETDATE(),
				GETDATE()
			)
			
			SELECT @NotificationID AS NotificationID
		END
		ELSE
		BEGIN
			SELECT NULL AS NotificationID
		END
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	The procedure to insert a cancellation notification.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated to match standard format.
<Summary>
*/
print '' print '*** create procedure sp_insert_cancellation_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_cancellation_notification]
	(
		@DonationID NVARCHAR(50)
	)
AS
	BEGIN
		DECLARE @NotificationID NVARCHAR(50)
		DECLARE @UserID NVARCHAR(50)
		DECLARE @DonationDescription NVARCHAR(500)
		
		-- Get user and donation information
		SELECT 
			@UserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		IF @UserID IS NOT NULL
		BEGIN
			-- Generate notification ID
			SET @NotificationID = 'NOT-CANC-' + CAST(NEWID() AS NVARCHAR(36))
			
			-- Insert notification record
			INSERT INTO [dbo].[Notification] (
				[NotificationID],
				[UserID],
				[Title],
				[Message],
				[Type],
				[DonationID],
				[CreatedAt],
				[UpdatedAt]
			)
			VALUES (
				@NotificationID,
				@UserID,
				'Donation Cancelled',
				'Your donation of ' + ISNULL(@DonationDescription, 'items') + ' has been cancelled.',
				'Cancellation',
				@DonationID,
				GETDATE(),
				GETDATE()
			)
			
			SELECT @NotificationID AS NotificationID
		END
		ELSE
		BEGIN
			SELECT NULL AS NotificationID
		END
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	The procedure to insert a donation request notification.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated to match standard format.
<Summary>
*/
print '' print '*** create procedure sp_insert_donation_request_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_request_notification]
	(
		@DonationID NVARCHAR(50),
		@ManagerUserID NVARCHAR(50) -- The manager to notify
	)
AS
	BEGIN
		DECLARE @NotificationID NVARCHAR(50)
		DECLARE @DonationDescription NVARCHAR(500)
		DECLARE @DonorName NVARCHAR(200)
		DECLARE @DonorUserID NVARCHAR(50)

		-- Get donor and donation information
		SELECT 
			@DonorUserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		-- Get donor name
		SELECT @DonorName = [GivenName] + ' ' + [FamilyName]
		FROM [dbo].[User]
		WHERE [UserID] = @DonorUserID
		
		-- Generate notification ID
		SET @NotificationID = 'NOT-REQ-' + CAST(NEWID() AS NVARCHAR(36))
		
		-- Insert notification record for the manager
		INSERT INTO [dbo].[Notification] (
			[NotificationID],
			[UserID],
			[Title],
			[Message],
			[Type],
			[DonationID],
			[CreatedAt],
			[UpdatedAt]
		)
		VALUES (
			@NotificationID,
			@ManagerUserID,
			'New Donation Request Pending',
			@DonorName + ' has requested to donate: ' + ISNULL(@DonationDescription, 'items'),
			'DonationRequest',
			@DonationID,
			GETDATE(),
			GETDATE()
		)
		
		SELECT @NotificationID AS NotificationID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	The procedure to insert a donation approval notification.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated to match standard format.
<Summary>
*/
print '' print '*** create procedure sp_insert_donation_approval_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_approval_notification]
	(
		@DonationID NVARCHAR(50)
	)
AS
	BEGIN
		DECLARE @NotificationID NVARCHAR(50)
		DECLARE @UserID NVARCHAR(50)
		DECLARE @DonationDescription NVARCHAR(500)
		
		-- Get user and donation information
		SELECT 
			@UserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		IF @UserID IS NOT NULL
		BEGIN
			SET @NotificationID = 'NOT-APPR-' + CAST(NEWID() AS NVARCHAR(36))
			
			INSERT INTO [dbo].[Notification] (
				[NotificationID],
				[UserID],
				[Title],
				[Message],
				[Type],
				[DonationID],
				[CreatedAt],
				[UpdatedAt]
			)
			VALUES (
				@NotificationID,
				@UserID,
				'Donation Approved',
				'Your donation "' + ISNULL(@DonationDescription, 'items') + '" has been approved.',
				'DonationApproval',
				@DonationID,
				GETDATE(),
				GETDATE()
			)
			
			SELECT @NotificationID AS NotificationID
		END
		ELSE
		BEGIN
			SELECT NULL AS NotificationID
		END
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/15/2026

Summary:
	The procedure to insert a donation decline notification.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated to match standard format.
<Summary>
*/
print '' print '*** create procedure sp_insert_donation_decline_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_decline_notification]
	(
		@DonationID NVARCHAR(50)
	)
AS
	BEGIN
		DECLARE @NotificationID NVARCHAR(50)
		DECLARE @UserID NVARCHAR(50)
		DECLARE @DonationDescription NVARCHAR(500)
		
		-- Get user and donation information
		SELECT 
			@UserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		IF @UserID IS NOT NULL
		BEGIN
			SET @NotificationID = 'NOT-DECL-' + CAST(NEWID() AS NVARCHAR(36))
			
			INSERT INTO [dbo].[Notification] (
				[NotificationID],
				[UserID],
				[Title],
				[Message],
				[Type],
				[DonationID],
				[CreatedAt],
				[UpdatedAt]
			)
			VALUES (
				@NotificationID,
				@UserID,
				'Donation Declined',
				'Your donation "' + ISNULL(@DonationDescription, 'items') + '" has been declined.',
				'DonationDecline',
				@DonationID,
				GETDATE(),
				GETDATE()
			)
			
			SELECT @NotificationID AS NotificationID
		END
		ELSE
		BEGIN
			SELECT NULL AS NotificationID
		END
	END
GO

print '' print '*** Ending Yahya Halim Notification Center scripts'
GO