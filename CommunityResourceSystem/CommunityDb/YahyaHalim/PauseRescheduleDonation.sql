print 'YAHYA HALIM CODE BEGINS - PAUSE/RESCHEDULE DONATION FEATURE'
GO
USE [communityDb]
GO


/*
<Summary>
Creator: Yahya Halim

Created:
03/02/2026

Summary:
	Stored procedure for pausing and rescheduling planned donations.
	This implements UC-PRD-01: Reschedule A Planned Donation.

Last Updated By: Yahya Halim

Last Updated:
03/02/2026

What Was Changed:
	Initial creation - Added reschedule donation functionality.
<Summary>
*/
print '' print '*** create procedure sp_pause_reschedule_donation'
GO
CREATE PROCEDURE [dbo].[sp_pause_reschedule_donation]
	(
		-- Record Search Key
		@DonationID				[nvarchar](50),
		
		-- Existing Value(s)
		@CurrentDonationDate	[date],
		@CurrentStatus			[nvarchar](50),
		@CurrentNotes			[text],
		
		-- New Value(s)
		@NewDonationDate		[date],
		@NewStatus				[nvarchar](50),
		@NewNotes				[nvarchar](100)
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		
		SET [DonationDate] = @NewDonationDate,
			[Status] = @NewStatus,
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
			
		WHERE [DonationID] = @DonationID
		  AND [Status] = @CurrentStatus
		  AND [DonationDate] = @CurrentDonationDate
		  AND (CAST([Notes] AS NVARCHAR(MAX)) = CAST(@CurrentNotes AS NVARCHAR(MAX)) 
		   OR ([Notes] IS NULL AND @CurrentNotes IS NULL))
		  AND [Active] = 1
		   
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO


print '' print '*** Inserting sample donation records for pause/reschedule testing'
GO
INSERT INTO [dbo].[Donation] 
(
    [DonationID],
    [UserID],
    [Email],
    [DonationDescription],
    [DonationDate],
    [ProviderID],
    [Status],
    [HandoffType],
    [Notes]
)
VALUES
(	
    '3001', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'Food Bank Donation - Canned Goods',
    DATEADD(day, 7, GETDATE()),
    '47474747-4747-4747-4747-474747474747', 
    'Pending',
    'Drop-off',
    'Initial donation record'
),
(	
    '3002', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'Winter Clothing Drive',
    DATEADD(day, 14, GETDATE()),
    '47474747-4747-4747-4747-474747474747', 
    'Approved',
    'Pick-up',
    'Scheduled for pickup'
),
(	
    '3003', 
    '22222222-2222-2222-2222-222222222222', 
    'emily.j@communityresource.com',
    'School Supplies Donation',
    DATEADD(day, 21, GETDATE()),
    '56565656-5656-5656-5656-565656565656', 
    'Pending',
    'Drop-off',
    'Backpacks and notebooks'
),
(	
    '3004', 
    '33333333-3333-3333-3333-333333333333', 
    'michael.b@communityresource.com',
    'Pet Food Donation',
    DATEADD(day, 5, GETDATE()),
    '35353535-3535-3535-3535-353535353535', 
    'Approved',
    'Drop-off',
    'Dog and cat food'
),
(	
    '3005', 
    '44444444-4444-4444-4444-444444444444', 
    'sarah.w@communityresource.com',
    'Baby Supplies Donation',
    DATEADD(day, 10, GETDATE()),
    '47474747-4747-4747-4747-474747474747', 
    'Pending',
    'Pick-up',
    'Diapers and formula'
),
(	
    '3006', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'Furniture Donation',
    DATEADD(day, -5, GETDATE()), -- Past date - should not be reschedulable
    '47474747-4747-4747-4747-474747474747', 
    'Completed',
    'Pick-up',
    'Already completed'
),
(	
    '3007', 
    '22222222-2222-2222-2222-222222222222', 
    'emily.j@communityresource.com',
    'Book Donation',
    DATEADD(day, 30, GETDATE()),
    '56565656-5656-5656-5656-565656565656', 
    'Paused',
    'Drop-off',
    'Currently paused by user'
);
GO

print '' print '*** Sample data inserted successfully'
GO

/*
<summary>
Creator: Yahya Halim
Created: 03/02/2026
Summary: Stored procedure for rescheduling a donation to a new date. Implements part of UC-PRD-01: Reschedule A Planned Donation.
Last Updated By: Edward McKeown
Last Updated: 04/26/2026
What Was Changed: Fixed @Reason parameter declared as [nvarchar] with no length, which was silently truncating reasons to 1 character. Set length to nvarchar(500) to match other Reason parameters in this file.
</summary>
*/
print '' print '*** create procedure sp_reschedule_donation'
GO
CREATE PROCEDURE [dbo].[sp_reschedule_donation]
	(
		@DonationID				[nvarchar](50),
		@UserID					[nvarchar](50),
		@NewDonationDate		[date],
		@Reason					[nvarchar](500) = NULL
	)
AS
	BEGIN
		DECLARE @CurrentStatus [nvarchar](50)
		DECLARE @CurrentDonationDate [date]
		DECLARE @CurrentNotes [nvarchar](max)
		DECLARE @NewNotes [nvarchar](max)
		
		-- Get current donation details
		SELECT @CurrentStatus = [Status],
			   @CurrentDonationDate = [DonationDate],
			   @CurrentNotes = [Notes]
		FROM [dbo].[Donation]
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND [Active] = 1
		
		IF @CurrentStatus IS NULL
		BEGIN
			SELECT 0 AS RowsAffected
			RETURN
		END
		
		-- Validate that donation can be rescheduled (only Pending or Approved)
		IF @CurrentStatus NOT IN ('Pending', 'Approved')
		BEGIN
			SELECT 0 AS RowsAffected
			RETURN
		END
		
		-- Build new notes with reschedule information
		IF @Reason IS NOT NULL AND LEN(@Reason) > 0
		BEGIN
			SET @NewNotes = ISNULL(@CurrentNotes, '') + CHAR(13) + CHAR(10) + 
							'Rescheduled on ' + CONVERT(nvarchar(20), GETDATE(), 120) + 
							' to ' + CONVERT(nvarchar(20), @NewDonationDate, 120) + 
							'. Reason: ' + @Reason
		END
		ELSE
		BEGIN
			SET @NewNotes = ISNULL(@CurrentNotes, '') + CHAR(13) + CHAR(10) + 
							'Rescheduled on ' + CONVERT(nvarchar(20), GETDATE(), 120) + 
							' to ' + CONVERT(nvarchar(20), @NewDonationDate, 120) + '.'
		END
		
		-- Update the donation
		UPDATE [dbo].[Donation]
		SET [DonationDate] = @NewDonationDate,
			[Status] = 'Pending', -- Reset to Pending for re-approval
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND [Active] = 1
		  
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/02/2026

Summary:
	Stored procedure for pausing a donation by changing status to 'Paused'.
	Implements part of UC-PRD-01: Reschedule A Planned Donation.

Last Updated By: Yahya Halim

Last Updated:
03/02/2026

What Was Changed:
	Initial creation - Added pause donation functionality.
<Summary>
*/
print '' print '*** create procedure sp_pause_donation'
GO
CREATE PROCEDURE [dbo].[sp_pause_donation]
	(
		@DonationID				[nvarchar](50),
		@UserID					[nvarchar](50),
		@Reason					[nvarchar](100) = NULL
	)
AS
	BEGIN
		DECLARE @CurrentStatus [nvarchar](50)
		DECLARE @CurrentNotes [nvarchar](max)
		DECLARE @NewNotes [nvarchar](max)
		
		-- Get current donation details
		SELECT @CurrentStatus = [Status],
			   @CurrentNotes = [Notes]
		FROM [dbo].[Donation]
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND [Active] = 1
		
		IF @CurrentStatus IS NULL
		BEGIN
			SELECT 0 AS RowsAffected
			RETURN
		END
		
		-- Validate that donation can be paused (only Pending or Approved)
		IF @CurrentStatus NOT IN ('Pending', 'Approved')
		BEGIN
			SELECT 0 AS RowsAffected
			RETURN
		END
		
		-- Build new notes with pause information
		IF @Reason IS NOT NULL AND LEN(@Reason) > 0
		BEGIN
			SET @NewNotes = ISNULL(@CurrentNotes, '') + CHAR(13) + CHAR(10) + 
							'Paused on ' + CONVERT(nvarchar(20), GETDATE(), 120) + 
							'. Reason: ' + @Reason
		END
		ELSE
		BEGIN
			SET @NewNotes = ISNULL(@CurrentNotes, '') + CHAR(13) + CHAR(10) + 
							'Paused on ' + CONVERT(nvarchar(20), GETDATE(), 120) + '.'
		END
		
		-- Update the donation
		UPDATE [dbo].[Donation]
		SET [Status] = 'Paused',
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND [Active] = 1
		  
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/02/2026

Summary:
	Stored procedure for resuming a paused donation.
	Implements part of UC-PRD-01: Reschedule A Planned Donation.

Last Updated By: Yahya Halim

Last Updated:
03/02/2026

What Was Changed:
	Initial creation - Added resume donation functionality.
<Summary>
*/
print '' print '*** create procedure sp_resume_donation'
GO
CREATE PROCEDURE [dbo].[sp_resume_donation]
	(
		@DonationID				[nvarchar](50),
		@UserID					[nvarchar](50),
		@Reason					[nvarchar](100) = NULL
	)
AS
	BEGIN
		DECLARE @CurrentStatus [nvarchar](50)
		DECLARE @CurrentNotes [nvarchar](max)
		DECLARE @NewNotes [nvarchar](max)
		
		-- Get current donation details
		SELECT @CurrentStatus = [Status],
			   @CurrentNotes = [Notes]
		FROM [dbo].[Donation]
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND [Active] = 1
		
		IF @CurrentStatus IS NULL
		BEGIN
			SELECT 0 AS RowsAffected
			RETURN
		END
		
		-- Validate that donation is paused
		IF @CurrentStatus != 'Paused'
		BEGIN
			SELECT 0 AS RowsAffected
			RETURN
		END
		
		-- Build new notes with resume information
		IF @Reason IS NOT NULL AND LEN(@Reason) > 0
		BEGIN
			SET @NewNotes = ISNULL(@CurrentNotes, '') + CHAR(13) + CHAR(10) + 
							'Resumed on ' + CONVERT(nvarchar(20), GETDATE(), 120) + 
							'. Reason: ' + @Reason
		END
		ELSE
		BEGIN
			SET @NewNotes = ISNULL(@CurrentNotes, '') + CHAR(13) + CHAR(10) + 
							'Resumed on ' + CONVERT(nvarchar(20), GETDATE(), 120) + '.'
		END
		
		-- Update the donation
		UPDATE [dbo].[Donation]
		SET [Status] = 'Pending', -- Set back to Pending for re-approval
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND [Active] = 1
		  
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/02/2026

Summary:
	Stored procedure for getting reschedulable donations for a user.
	Only returns donations with Pending or Approved status and future dates.

Last Updated By: Yahya Halim

Last Updated:
03/02/2026

What Was Changed:
	Initial creation - Added select reschedulable donations functionality.
<Summary>
*/
print '' print '*** create procedure sp_select_reschedulable_donations_by_user'
GO
CREATE PROCEDURE [dbo].[sp_select_reschedulable_donations_by_user]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [dbo].[Donation].[DonationID],
			   [dbo].[Donation].[UserID],
			   ISNULL([dbo].[Donation].[Email], [dbo].[User].[Email]) AS Email,
			   [dbo].[User].[GivenName],
			   [dbo].[User].[FamilyName],
			   [dbo].[Donation].[DonationDescription],
			   [dbo].[Donation].[DonationDate],
			   [dbo].[Donation].[Active],
			   [dbo].[Donation].[ProviderID],
			   [dbo].[Donation].[Status],
			   [dbo].[Donation].[HandoffType],
			   [dbo].[Donation].[Notes]
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[UserID] = @UserID
		  AND [dbo].[Donation].[Active] = 1
		  AND [dbo].[Donation].[Status] IN ('Pending', 'Approved')
		  AND [dbo].[Donation].[DonationDate] >= CAST(GETDATE() AS DATE)
		ORDER BY [dbo].[Donation].[DonationDate] ASC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/02/2026

Summary:
	Stored procedure for getting paused donations for a user.

Last Updated By: Yahya Halim

Last Updated:
03/02/2026

What Was Changed:
	Initial creation - Added select paused donations functionality.
<Summary>
*/
print '' print '*** create procedure sp_select_paused_donations_by_user'
GO
CREATE PROCEDURE [dbo].[sp_select_paused_donations_by_user]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [dbo].[Donation].[DonationID],
			   [dbo].[Donation].[UserID],
			   ISNULL([dbo].[Donation].[Email], [dbo].[User].[Email]) AS Email,
			   [dbo].[User].[GivenName],
			   [dbo].[User].[FamilyName],
			   [dbo].[Donation].[DonationDescription],
			   [dbo].[Donation].[DonationDate],
			   [dbo].[Donation].[Active],
			   [dbo].[Donation].[ProviderID],
			   [dbo].[Donation].[Status],
			   [dbo].[Donation].[HandoffType],
			   [dbo].[Donation].[Notes]
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[UserID] = @UserID
		  AND [dbo].[Donation].[Active] = 1
		  AND [dbo].[Donation].[Status] = 'Paused'
		ORDER BY [dbo].[Donation].[DonationDate] DESC
	END
GO

print '' print '*** Pause/Reschedule Donation Feature Completed Successfully'
GO