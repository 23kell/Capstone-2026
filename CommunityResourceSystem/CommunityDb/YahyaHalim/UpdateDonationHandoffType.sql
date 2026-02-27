print 'YAHYA HALIM CODE BEGINS - HANDOFF NOTIFICATIONS'
GO
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Yahya Halims Handoff Notification scripts'
GO
/*
<Summary>
Creator: Yahya Halim

Created:
02/17/2026

Summary:
	Add HandoffType notification procedures for Donation table handoff functionality.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated stored procedures to follow standard format with proper error handling and documentation.
<Summary>
*/

/*
<Summary>
Creator: Yahya Halim

Created:
02/17/2026

Summary:
	The procedure to insert a delivery reminder notification for donations with HandoffType = 'Drop-off'.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Added NULL handling and proper documentation following standard format.
<Summary>
*/
print '' print '*** create procedure sp_insert_delivery_reminder_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_delivery_reminder_notification]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		DECLARE @NotificationID [nvarchar](50)
		DECLARE @UserID [nvarchar](50)
		DECLARE @DonationDescription [nvarchar](500)
		DECLARE @HandoffType [nvarchar](50)
		
		-- Get user, donation information and verify handoff type
		SELECT 
			@UserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription],
			@HandoffType = [dbo].[Donation].[HandoffType]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		-- Only send delivery reminder for Drop-off donations
		IF @UserID IS NOT NULL AND @HandoffType = 'Drop-off'
		BEGIN
			-- Generate notification ID
			SET @NotificationID = 'NOT-REM-' + CAST(NEWID() AS [nvarchar](36))
			
			-- Insert notification record
			INSERT INTO [dbo].[Notification] 
			(
				[NotificationID],
				[UserID],
				[Title],
				[Message],
				[Type],
				[DonationID],
				[CreatedAt],
				[UpdatedAt]
			)
			VALUES 
			(
				@NotificationID,
				@UserID,
				'Delivery Reminder',
				'Please remember to deliver your donation: ' + ISNULL(@DonationDescription, 'items'),
				'DeliveryReminder',
				@DonationID,
				GETDATE(), -- CreatedAt
				GETDATE() -- UpdatedAt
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
02/17/2026

Summary:
	The procedure to insert a pick-up confirmation notification for donations with HandoffType = 'Pick-up'.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Added NULL handling and proper documentation following standard format.
<Summary>
*/
print '' print '*** create procedure sp_insert_pickup_confirmation_notification'
GO
CREATE PROCEDURE [dbo].[sp_insert_pickup_confirmation_notification]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		DECLARE @NotificationID [nvarchar](50)
		DECLARE @UserID [nvarchar](50)
		DECLARE @DonationDescription [nvarchar](500)
		DECLARE @HandoffType [nvarchar](50)
		
		-- Get user, donation information and verify handoff type
		SELECT 
			@UserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription],
			@HandoffType = [dbo].[Donation].[HandoffType]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		-- Only send pick-up confirmation for Pick-up donations
		IF @UserID IS NOT NULL AND @HandoffType = 'Pick-up'
		BEGIN
			-- Generate notification ID
			SET @NotificationID = 'NOT-PUC-' + CAST(NEWID() AS [nvarchar](36))
			
			-- Insert notification record
			INSERT INTO [dbo].[Notification] 
			(
				[NotificationID],
				[UserID],
				[Title],
				[Message],
				[Type],
				[DonationID],
				[CreatedAt],
				[UpdatedAt]
			)
			VALUES 
			(
				@NotificationID,
				@UserID,
				'Pick-up Confirmation',
				'Did someone from the organization pick up your donation: ' + ISNULL(@DonationDescription, 'items') + '?',
				'PickUpConfirmation',
				@DonationID,
				GETDATE(), -- CreatedAt
				GETDATE() -- UpdatedAt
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
02/20/2026

Summary:
	The procedure to insert a handoff schedule reminder notification.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation - Additional utility procedure for handoff scheduling.
<Summary>
*/
print '' print '*** create procedure sp_insert_handoff_schedule_reminder'
GO
CREATE PROCEDURE [dbo].[sp_insert_handoff_schedule_reminder]
	(
		@DonationID [nvarchar](50),
		@DropOffDate [date],
		@DropOffTime [time](7)
	)
AS
	BEGIN
		DECLARE @NotificationID [nvarchar](50)
		DECLARE @UserID [nvarchar](50)
		DECLARE @DonationDescription [nvarchar](500)
		DECLARE @HandoffType [nvarchar](50)
		DECLARE @FormattedDateTime [nvarchar](100)
		
		-- Format the date and time for the message
		SET @FormattedDateTime = CONVERT([nvarchar](10), @DropOffDate, 101) + ' at ' + 
								  LEFT(CONVERT([nvarchar](8), @DropOffTime), 5)
		
		-- Get user and donation information
		SELECT 
			@UserID = [dbo].[Donation].[UserID],
			@DonationDescription = [dbo].[Donation].[DonationDescription],
			@HandoffType = [dbo].[Donation].[HandoffType]
		FROM [dbo].[Donation]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
		
		IF @UserID IS NOT NULL
		BEGIN
			-- Generate notification ID
			SET @NotificationID = 'NOT-SCH-' + CAST(NEWID() AS [nvarchar](36))
			
			-- Insert notification record with handoff-specific message
			INSERT INTO [dbo].[Notification] 
			(
				[NotificationID],
				[UserID],
				[Title],
				[Message],
				[Type],
				[DonationID],
				[CreatedAt],
				[UpdatedAt]
			)
			VALUES 
			(
				@NotificationID,
				@UserID,
				@HandoffType + ' Scheduled',
				'Your ' + @HandoffType + ' for ' + ISNULL(@DonationDescription, 'items') + 
				' is scheduled for ' + @FormattedDateTime,
				'HandoffSchedule',
				@DonationID,
				GETDATE(), -- CreatedAt
				GETDATE() -- UpdatedAt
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
02/20/2026

Summary:
	The procedure to select pending handoff notifications for a user.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation - Utility procedure for checking handoff status.
<Summary>
*/
print '' print '*** create procedure sp_select_pending_handoff_notifications'
GO
CREATE PROCEDURE [dbo].[sp_select_pending_handoff_notifications]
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
		  AND [Type] IN ('DeliveryReminder', 'PickUpConfirmation', 'HandoffSchedule')
		  AND [IsRead] = 0
		ORDER BY [CreatedAt] DESC
	END
GO

print '' print '*** Inserting sample handoff notification records'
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
(	-- Sample Delivery Reminder for Donation 1001 (Drop-off)
	'NOT-REM-1001-001',
	'11111111-1111-1111-1111-111111111111',
	'Delivery Reminder',
	'Please remember to deliver your donation: General Donation for Annual Fund',
	'DeliveryReminder',
	'1001',
	0,
	'Reminder for drop-off donation'
),
(	-- Sample Delivery Reminder for Donation 1002 (Drop-off)
	'NOT-REM-1002-001',
	'11111111-1111-1111-1111-111111111111',
	'Delivery Reminder',
	'Please remember to deliver your monthly recurring donation',
	'DeliveryReminder',
	'1002',
	1,
	'Read reminder for monthly donation'
),
(	-- Sample Delivery Reminder for Donation 1004 (Drop-off)
	'NOT-REM-1004-001',
	'33333333-3333-3333-3333-333333333333',
	'Delivery Reminder',
	'Please remember to deliver your building materials',
	'DeliveryReminder',
	'1004',
	0,
	'Reminder for building fund materials'
),
(	-- Sample Pick-up Confirmation for Donation 1003 (Pick-up)
	'NOT-PUC-1003-001',
	'22222222-2222-2222-2222-222222222222',
	'Pick-up Confirmation',
	'Did someone from the organization pick up your donation: Scholarship Fund Donation?',
	'PickUpConfirmation',
	'1003',
	1,
	'Confirmation for scholarship donation pick-up'
),
(	-- Sample Pick-up Confirmation for Donation 1005 (Pick-up)
	'NOT-PUC-1005-001',
	'44444444-4444-4444-4444-444444444444',
	'Pick-up Confirmation',
	'Did someone from the organization pick up your emergency relief supplies?',
	'PickUpConfirmation',
	'1005',
	0,
	'Pending confirmation for emergency supplies'
),
(	-- Sample Handoff Schedule for Drop-off
	'NOT-SCH-1001-002',
	'11111111-1111-1111-1111-111111111111',
	'Drop-off Scheduled',
	'Your Drop-off for General Donation for Annual Fund is scheduled for 02/25/2026 at 14:00',
	'HandoffSchedule',
	'1001',
	0,
	'Scheduled drop-off for annual fund'
),
(	-- Sample Handoff Schedule for Pick-up
	'NOT-SCH-1003-002',
	'22222222-2222-2222-2222-222222222222',
	'Pick-up Scheduled',
	'Your Pick-up for Scholarship Fund Donation is scheduled for 02/26/2026 at 10:30',
	'HandoffSchedule',
	'1003',
	0,
	'Scheduled pick-up for scholarship items'
),
(	-- Another Handoff Schedule
	'NOT-SCH-1005-002',
	'44444444-4444-4444-4444-444444444444',
	'Pick-up Scheduled',
	'Your Pick-up for Emergency Relief Donation is scheduled for 02/27/2026 at 09:00',
	'HandoffSchedule',
	'1005',
	0,
	'Scheduled pick-up for emergency supplies'
);
GO

print '' print '*** Ending Yahya Halim Handoff Notification scripts'
GO