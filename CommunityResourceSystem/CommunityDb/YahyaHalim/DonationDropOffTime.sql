print 'YAHYA HALIM CODE BEGINS - DONATION DROP-OFF TIME'
GO
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Yahya Halims Donation Drop-Off Time scripts'
GO
/*
<summary>
Creator: Yahya Halim
Created: 02/14/2026
Summary: Creation for DonationDropOffTime table and related stored procedures for UC-CCW-05.
Last Updated By: Edward McKeown
Last Updated: 04/26/2026
What Was Changed: Sample Drop-Off Time 03 referenced DonationID '6f9612fc-8b86-d011-b42d-00c04fc964fd' which does not exist in the Donation table, 
causing FK violation at script run. Replaced with '1003' which is owned by UserID '22222222-...' in Donation.sql sample data.
</summary>
*/
print '' print '*** Creating the DonationDropOffTime table'
GO
CREATE TABLE [dbo].[DonationDropOffTime] (
    [DropOffTimeID]		[nvarchar](50)		NOT NULL,
    [UserID]			[nvarchar](50)		NOT NULL,
    [DonationID]		[nvarchar](50)		NULL,
    [DropOffDate]		[date]				NOT NULL,
    [DropOffStartTime]	[time](7)			NOT NULL,
    [DropOffEndTime]	[time](7)			NOT NULL,
    [Status]			[nvarchar](20)		NOT NULL DEFAULT 'Available', -- Available, Booked, Completed, Cancelled
    [Notes]				[text]				NULL,
    [CreatedAt]			[datetime]			NOT NULL DEFAULT GETDATE(),
    [UpdatedAt]			[datetime]			NOT NULL DEFAULT GETDATE(),
    [Active]			[bit]				NOT NULL DEFAULT 1,
    CONSTRAINT [pk_dropofftimeid] PRIMARY KEY ([DropOffTimeID] ASC),
    CONSTRAINT [fk_dropofftime_userid] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_dropofftime_donationid] FOREIGN KEY ([DonationID])
        REFERENCES [dbo].[Donation]([DonationID]),
    CONSTRAINT [ck_dropofftime_status] CHECK ([Status] IN ('Available', 'Booked', 'Completed', 'Cancelled')),
    CONSTRAINT [ck_dropofftime_times] CHECK ([DropOffEndTime] > [DropOffStartTime])
);
GO

print '' print '*** Inserting sample donation drop-off time records'
GO
INSERT INTO [dbo].[DonationDropOffTime] 
(
    [DropOffTimeID],
    [UserID],
    [DonationID],
    [DropOffDate],
    [DropOffStartTime],
    [DropOffEndTime],
    [Status],
    [Notes]
)
VALUES
(	-- Sample Drop-Off Time 01
    'DOT-001', -- DropOffTimeID
    '11111111-1111-1111-1111-111111111111', -- UserID
    NULL, -- DonationID
    '2026-02-15', -- DropOffDate
    '09:00:00', -- DropOffStartTime
    '11:00:00', -- DropOffEndTime
    'Available',
    'Morning drop-off slot - System Drop-Off Note 1'
),
(	-- Sample Drop-Off Time 02
    'DOT-002', -- DropOffTimeID
    '11111111-1111-1111-1111-111111111111', -- UserID
    NULL, -- DonationID
    '2026-02-15', -- DropOffDate
    '13:00:00', -- DropOffStartTime
    '15:00:00', -- DropOffEndTime
    'Available',
    'Afternoon drop-off slot - System Drop-Off Note 2'
),
(	-- Sample Drop-Off Time 03
    'DOT-003', -- DropOffTimeID
    '22222222-2222-2222-2222-222222222222', -- UserID
    '1003', -- DonationID (matches sample row in Donation.sql owned by this UserID)
    '2026-02-16', -- DropOffDate
    '10:00:00', -- DropOffStartTime
    '12:00:00', -- DropOffEndTime
    'Booked',
    'Booked for general donation - System Drop-Off Note 3'
);
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/14/2026

Summary:
	The general insert procedure for DonationDropOffTime table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** create procedure sp_insert_dropoff_time'
GO
CREATE PROCEDURE [dbo].[sp_insert_dropoff_time]
	(
		@DropOffTimeID		[nvarchar](50),
		@UserID				[nvarchar](50),
		@DonationID			[nvarchar](50),
		@DropOffDate		[date],
		@DropOffStartTime	[time](7),
		@DropOffEndTime		[time](7),
		@Status				[nvarchar](20),
		@Notes				[text]
	)
AS
	BEGIN
		INSERT INTO [dbo].[DonationDropOffTime] 
		(
			[DropOffTimeID],
			[UserID],
			[DonationID],
			[DropOffDate],
			[DropOffStartTime],
			[DropOffEndTime],
			[Status],
			[Notes],
			[CreatedAt]
		)
		VALUES 
		(
			@DropOffTimeID,
			@UserID,
			@DonationID,
			@DropOffDate,
			@DropOffStartTime,
			@DropOffEndTime,
			@Status,
			@Notes,
			GETDATE() -- CreatedAt
		)
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/14/2026

Summary:
	The general update procedure for DonationDropOffTime table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** create procedure sp_update_dropoff_time'
GO
CREATE PROCEDURE [dbo].[sp_update_dropoff_time]
	(
		-- Record Search Key
		@DropOffTimeID			[nvarchar](50),
		
		-- Existing Value(s)
		@UserID					[nvarchar](50),
		@DonationID				[nvarchar](50),
		@DropOffDate			[date],
		@DropOffStartTime		[time](7),
		@DropOffEndTime			[time](7),
		@Status					[nvarchar](20),
		@Notes					[text],
		@Active					[bit],
		
		-- New Value(s)
		@NewUserID				[nvarchar](50),
		@NewDonationID			[nvarchar](50),
		@NewDropOffDate			[date],
		@NewDropOffStartTime	[time](7),
		@NewDropOffEndTime		[time](7),
		@NewStatus				[nvarchar](20),
		@NewNotes				[text],
		@NewActive				[bit]
	)
AS
	BEGIN
		UPDATE [dbo].[DonationDropOffTime]
		
		SET [UserID] = @NewUserID,
			[DonationID] = @NewDonationID,
			[DropOffDate] = @NewDropOffDate,
			[DropOffStartTime] = @NewDropOffStartTime,
			[DropOffEndTime] = @NewDropOffEndTime,
			[Status] = @NewStatus,
			[Notes] = @NewNotes,
			[Active] = @NewActive,
			[UpdatedAt] = GETDATE()
			
		WHERE [DropOffTimeID] = @DropOffTimeID
		  AND [UserID] = @UserID
		  AND (([DonationID] = @DonationID) OR ([DonationID] IS NULL AND @DonationID IS NULL))
		  AND [DropOffDate] = @DropOffDate
		  AND [DropOffStartTime] = @DropOffStartTime
		  AND [DropOffEndTime] = @DropOffEndTime
		  AND [Status] = @Status
		  AND (CAST([Notes] AS NVARCHAR(MAX)) = CAST(@Notes AS NVARCHAR(MAX)) 
		   OR ([Notes] IS NULL AND @Notes IS NULL))
		  AND [Active] = @Active
		   
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting one DonationDropOffTime table record by its ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_dropoff_time_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_dropoff_time_by_id]
	(
		@DropOffTimeID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [DropOffTimeID],
			   [UserID],
			   [DonationID],
			   [DropOffDate],
			   [DropOffStartTime],
			   [DropOffEndTime],
			   [Status],
			   [Notes],
			   [CreatedAt],
			   [UpdatedAt],
			   [Active]
		FROM [dbo].[DonationDropOffTime]
		WHERE [DropOffTimeID] = @DropOffTimeID
		  AND [Active] = 1
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting DonationDropOffTime table records by User ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_dropoff_times_by_user'
GO
CREATE PROCEDURE [dbo].[sp_select_dropoff_times_by_user]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [DropOffTimeID],
			   [UserID],
			   [DonationID],
			   [DropOffDate],
			   [DropOffStartTime],
			   [DropOffEndTime],
			   [Status],
			   [Notes],
			   [CreatedAt],
			   [UpdatedAt],
			   [Active]
		FROM [dbo].[DonationDropOffTime]
		WHERE [UserID] = @UserID
		  AND [Active] = 1
		ORDER BY [DropOffDate] ASC, [DropOffStartTime] ASC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting DonationDropOffTime table records by Donation ID.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_dropoff_time_by_donation_id'
GO
CREATE PROCEDURE [dbo].[sp_select_dropoff_time_by_donation_id]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [DropOffTimeID],
			   [UserID],
			   [DonationID],
			   [DropOffDate],
			   [DropOffStartTime],
			   [DropOffEndTime],
			   [Status],
			   [Notes],
			   [CreatedAt],
			   [UpdatedAt],
			   [Active]
		FROM [dbo].[DonationDropOffTime]
		WHERE [DonationID] = @DonationID
		  AND [Active] = 1
		ORDER BY [DropOffDate] ASC, [DropOffStartTime] ASC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The select procedure for getting available DonationDropOffTime table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_available_dropoff_times'
GO
CREATE PROCEDURE [dbo].[sp_select_available_dropoff_times]
	(
		@UserID [nvarchar](50) = NULL
	)
AS
	BEGIN
		SELECT [DropOffTimeID],
			   [UserID],
			   [DonationID],
			   [DropOffDate],
			   [DropOffStartTime],
			   [DropOffEndTime],
			   [Status],
			   [Notes],
			   [CreatedAt],
			   [UpdatedAt],
			   [Active]
		FROM [dbo].[DonationDropOffTime]
		WHERE [Status] = 'Available'
		  AND [Active] = 1
		  AND (@UserID IS NULL OR [UserID] = @UserID)
		ORDER BY [DropOffDate] ASC, [DropOffStartTime] ASC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to update drop-off time status.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_dropoff_time_status'
GO
CREATE PROCEDURE [dbo].[sp_update_dropoff_time_status]
	(
		@DropOffTimeID		[nvarchar](50),
		@Status				[nvarchar](20)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationDropOffTime]
		SET [Status] = @Status,
			[UpdatedAt] = GETDATE()
		WHERE [DropOffTimeID] = @DropOffTimeID
		  AND [Active] = 1
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to book a drop-off time with a donation.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_book_dropoff_time'
GO
CREATE PROCEDURE [dbo].[sp_book_dropoff_time]
	(
		@DropOffTimeID		[nvarchar](50),
		@DonationID			[nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationDropOffTime]
		SET [DonationID] = @DonationID,
			[Status] = 'Booked',
			[UpdatedAt] = GETDATE()
		WHERE [DropOffTimeID] = @DropOffTimeID
		  AND [Status] = 'Available'
		  AND [Active] = 1
		  AND ([DonationID] IS NULL)
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The soft delete procedure for DonationDropOffTime table records (marks as inactive).

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_soft_delete_dropoff_time_by_id'
GO
CREATE PROCEDURE [dbo].[sp_soft_delete_dropoff_time_by_id]
	(
		@DropOffTimeID [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationDropOffTime]
		SET [Active] = 0,
			[Status] = 'Cancelled',
			[UpdatedAt] = GETDATE()
		WHERE [DropOffTimeID] = @DropOffTimeID
		  AND [Active] = 1
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The hard delete procedure for DonationDropOffTime table records.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_dropoff_time_by_id'
GO
CREATE PROCEDURE [dbo].[sp_delete_dropoff_time_by_id]
	(
		@DropOffTimeID [nvarchar](50)
	)
AS
	BEGIN
		DELETE FROM [dbo].[DonationDropOffTime]
		WHERE [DropOffTimeID] = @DropOffTimeID
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/20/2026

Summary:
	The procedure to check for time slot conflicts.

Last Updated By: Yahya Halim

Last Updated:
02/20/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_check_dropoff_time_conflict'
GO
CREATE PROCEDURE [dbo].[sp_check_dropoff_time_conflict]
	(
		@UserID				[nvarchar](50),
		@DropOffDate		[date],
		@DropOffStartTime	[time](7),
		@DropOffEndTime		[time](7)
	)
AS
	BEGIN
		SELECT COUNT(*) AS ConflictCount
		FROM [dbo].[DonationDropOffTime]
		WHERE [UserID] = @UserID
		  AND [DropOffDate] = @DropOffDate
		  AND [Active] = 1
		  AND (
				(@DropOffStartTime BETWEEN [DropOffStartTime] AND [DropOffEndTime])
				OR (@DropOffEndTime BETWEEN [DropOffStartTime] AND [DropOffEndTime])
				OR ([DropOffStartTime] BETWEEN @DropOffStartTime AND @DropOffEndTime)
			  )
	END
GO

print '' print '*** Ending Yahya Halim Donation Drop-Off Time scripts'
GO