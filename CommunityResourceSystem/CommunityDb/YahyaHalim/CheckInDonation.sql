print 'YAHYA HALIM CODE BEGINS - CHECK IN DONATION'
GO
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Check in Donation scripts'
GO

/*
<Summary>
Creator: Yahya Halim

Created:
04/10/2026

Summary:
	Stored procedures for Check in Donation feature (UC-GRP-64).
	Allows Receiving Clerk to check in a donation to inventory, log temperature,
	update status to "in storage", and add to inventory.

Last Updated By: Yahya Halim

Last Updated:
04/10/2026

What Was Changed:
	Initial Creation - Check in Donation feature with temperature logging and inventory integration.
<Summary>
*/

print '' print '*** Creating the DonationCheckIn table'
GO
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DonationCheckIn' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[DonationCheckIn] (
        [DonationCheckInID]		[nvarchar](50)		NOT NULL,
        [DonationID]				[nvarchar](50)		NOT NULL,
        [ReceivingUserID]			[nvarchar](50)		NOT NULL,
        [ItemID]					[nvarchar](100)		NULL,
        [ItemQuantity]				[int]				NOT NULL DEFAULT 1,
        [Classification]			[nvarchar](50)		NULL,
        [Temperature]				[decimal](9,2)		NULL,
        [StorageStatus]			[nvarchar](50)		NOT NULL DEFAULT 'Pending',
        [StorageLocation]			[nvarchar](100)		NULL,
        [CheckInDate]				[datetime]			NOT NULL DEFAULT GETDATE(),
        [Notes]					[nvarchar](500)		NULL,
        [Active]					[bit]				NOT NULL DEFAULT 1,
        [CreatedAt]				[datetime]			NOT NULL DEFAULT GETDATE(),
        [UpdatedAt]				[datetime]			NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [pk_donationcheckinid] PRIMARY KEY ([DonationCheckInID] ASC),
        CONSTRAINT [fk_donationcheckin_donationid] FOREIGN KEY ([DonationID])
            REFERENCES [dbo].[Donation]([DonationID]),
        CONSTRAINT [fk_donationcheckin_receivinguserid] FOREIGN KEY ([ReceivingUserID])
            REFERENCES [dbo].[User]([UserID])
    );
END
ELSE
BEGIN
    print '' print '*** Table exists, adding missing columns if needed'
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'Active')
    BEGIN
        ALTER TABLE [dbo].[DonationCheckIn] ADD [Active] [bit] NULL;
        UPDATE [dbo].[DonationCheckIn] SET [Active] = 1 WHERE [Active] IS NULL;
        ALTER TABLE [dbo].[DonationCheckIn] ALTER COLUMN [Active] [bit] NOT NULL;
    END
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'CreatedAt')
    BEGIN
        ALTER TABLE [dbo].[DonationCheckIn] ADD [CreatedAt] [datetime] NULL;
        UPDATE [dbo].[DonationCheckIn] SET [CreatedAt] = GETDATE() WHERE [CreatedAt] IS NULL;
        ALTER TABLE [dbo].[DonationCheckIn] ALTER COLUMN [CreatedAt] [datetime] NOT NULL;
    END
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'UpdatedAt')
    BEGIN
        ALTER TABLE [dbo].[DonationCheckIn] ADD [UpdatedAt] [datetime] NULL;
        UPDATE [dbo].[DonationCheckIn] SET [UpdatedAt] = GETDATE() WHERE [UpdatedAt] IS NULL;
        ALTER TABLE [dbo].[DonationCheckIn] ALTER COLUMN [UpdatedAt] [datetime] NOT NULL;
    END
END
GO

print '' print '*** Making PerishableLocationID nullable in TempLog (if TempLog exists)'
GO
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'TempLog' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[TempLog]') AND name = 'PerishableLocationID')
    BEGIN
        -- Add column if it doesn't exist
        ALTER TABLE [dbo].[TempLog] ADD [PerishableLocationID] [int] NULL;
    END
    ELSE
    BEGIN
        -- Check if it's NOT NULL and make it nullable
        IF EXISTS (
            SELECT 1 FROM sys.columns 
            WHERE object_id = OBJECT_ID('[dbo].[TempLog]') 
            AND name = 'PerishableLocationID'
            AND is_nullable = 0
        )
        BEGIN
            ALTER TABLE [dbo].[TempLog] ALTER COLUMN [PerishableLocationID] [int] NULL;
        END
    END
END
GO

print '' print '*** Adding DonationCheckInID column to TempLog table (if TempLog exists)'
GO
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'TempLog' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[TempLog]') AND name = 'DonationCheckInID')
    BEGIN
        ALTER TABLE [dbo].[TempLog] ADD [DonationCheckInID] [nvarchar](50) NULL;
    END
END
GO

print '' print '*** Inserting sample DonationCheckIn records (if table is empty)'
GO
IF NOT EXISTS (SELECT TOP 1 FROM [dbo].[DonationCheckIn])
BEGIN
    INSERT INTO [dbo].[DonationCheckIn] 
    (
        [DonationCheckInID],
        [DonationID],
        [ReceivingUserID],
        [ItemID],
        [ItemQuantity],
        [Classification],
        [Temperature],
        [StorageStatus],
        [StorageLocation],
        [CheckInDate],
        [Notes],
        [Active],
        [CreatedAt],
        [UpdatedAt]
    )
    VALUES
    (	
        'DCI-001', 
        '1001', 
        '55555555-5555-5555-5555-555555555555',
        'Ball Peen Hammer',
        5,
        'Tools',
        72.0,
        'In Storage',
        'Warehouse A',
        DATEADD(day, -5, GETDATE()),
        'Checked in by Receiving Clerk',
        1,
        DATEADD(day, -5, GETDATE()),
        DATEADD(day, -5, GETDATE())
    ),
    (	
        'DCI-002', 
        '1002', 
        '55555555-5555-5555-5555-555555555555',
        'Canned Food',
        50,
        'Food',
        38.5,
        'In Storage',
        'Cold Storage B',
        DATEADD(day, -3, GETDATE()),
        'Perishable items - temperature logged',
        1,
        DATEADD(day, -3, GETDATE()),
        DATEADD(day, -3, GETDATE())
    ),
    (	
        'DCI-003', 
        '1003', 
        '44444444-4444-4444-4444-444444444444',
        'Books',
        20,
        'Education',
        70.0,
        'Pending',
        'Shelf C-1',
        DATEADD(day, -1, GETDATE()),
        'Pending storage assignment',
        1,
        DATEADD(day, -1, GETDATE()),
        DATEADD(day, -1, GETDATE())
    );
END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Insert procedure for DonationCheckIn - records a donation check-in with temperature logging.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_insert_donation_checkin'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_insert_donation_checkin')
BEGIN
    DROP PROCEDURE [dbo].[sp_insert_donation_checkin];
END
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_checkin]
	(
		@DonationCheckInID		[nvarchar](50),
		@DonationID				[nvarchar](50),
		@ReceivingUserID		[nvarchar](50),
		@ItemID				[nvarchar](100),
		@ItemQuantity			[int],
		@Classification			[nvarchar](50),
		@Temperature			[decimal](9,2),
		@StorageStatus			[nvarchar](50),
		@StorageLocation		[nvarchar](100),
		@Notes					[nvarchar](500)
	)
AS
	BEGIN
		DECLARE @CheckInDate [datetime] = GETDATE();
		DECLARE @Now [datetime] = GETDATE();
		
		INSERT INTO [dbo].[DonationCheckIn] 
		(
			[DonationCheckInID],
			[DonationID],
			[ReceivingUserID],
			[ItemID],
			[ItemQuantity],
			[Classification],
			[Temperature],
			[StorageStatus],
			[StorageLocation],
			[CheckInDate],
			[Notes]
		)
		VALUES 
		(
			@DonationCheckInID,
			@DonationID,
			@ReceivingUserID,
			@ItemID,
			@ItemQuantity,
			@Classification,
			@Temperature,
			@StorageStatus,
			@StorageLocation,
			@CheckInDate,
			@Notes
		)
		
		IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'Active')
		BEGIN
			UPDATE [dbo].[DonationCheckIn] SET [Active] = 1 WHERE [DonationCheckInID] = @DonationCheckInID;
		END
		
		IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'CreatedAt')
		BEGIN
			UPDATE [dbo].[DonationCheckIn] SET [CreatedAt] = @Now WHERE [DonationCheckInID] = @DonationCheckInID AND [CreatedAt] IS NULL;
		END
		
		IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'UpdatedAt')
		BEGIN
			UPDATE [dbo].[DonationCheckIn] SET [UpdatedAt] = @Now WHERE [DonationCheckInID] = @DonationCheckInID AND [UpdatedAt] IS NULL;
		END
		
		SELECT @DonationCheckInID AS DonationCheckInID
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Select procedure for getting one DonationCheckIn record by ID.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donation_checkin_by_id'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_select_donation_checkin_by_id')
BEGIN
    DROP PROCEDURE [dbo].[sp_select_donation_checkin_by_id];
END
GO
CREATE PROCEDURE [dbo].[sp_select_donation_checkin_by_id]
	(
		@DonationCheckInID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [DonationCheckInID],
			   [DonationID],
			   [ReceivingUserID],
			   [ItemID],
			   [ItemQuantity],
			   [Classification],
			   [Temperature],
			   [StorageStatus],
			   [StorageLocation],
			   [CheckInDate],
			   [Notes]
		FROM [dbo].[DonationCheckIn]
		WHERE [DonationCheckInID] = @DonationCheckInID
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Select procedure for getting all DonationCheckIn records.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_all_donation_checkins'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_select_all_donation_checkins')
BEGIN
    DROP PROCEDURE [dbo].[sp_select_all_donation_checkins];
END
GO
CREATE PROCEDURE [dbo].[sp_select_all_donation_checkins]
AS
	BEGIN
		SELECT [DonationCheckInID],
			   [DonationID],
			   [ReceivingUserID],
			   [ItemID],
			   [ItemQuantity],
			   [Classification],
			   [Temperature],
			   [StorageStatus],
			   [StorageLocation],
			   [CheckInDate],
			   [Notes]
		FROM [dbo].[DonationCheckIn]
		ORDER BY [CheckInDate] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Select procedure for getting DonationCheckIn records by Donation ID.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donation_checkins_by_donation_id'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_select_donation_checkins_by_donation_id')
BEGIN
    DROP PROCEDURE [dbo].[sp_select_donation_checkins_by_donation_id];
END
GO
CREATE PROCEDURE [dbo].[sp_select_donation_checkins_by_donation_id]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [DonationCheckInID],
			   [DonationID],
			   [ReceivingUserID],
			   [ItemID],
			   [ItemQuantity],
			   [Classification],
			   [Temperature],
			   [StorageStatus],
			   [StorageLocation],
			   [CheckInDate],
			   [Notes]
		FROM [dbo].[DonationCheckIn]
		WHERE [DonationID] = @DonationID
		ORDER BY [CheckInDate] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Update procedure for DonationCheckIn record - used for error fixing (Alternative Flow 1).
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_donation_checkin'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_update_donation_checkin')
BEGIN
    DROP PROCEDURE [dbo].[sp_update_donation_checkin];
END
GO
CREATE PROCEDURE [dbo].[sp_update_donation_checkin]
	(
		@DonationCheckInID		[nvarchar](50),
		@OldItemID				[nvarchar](100),
		@OldItemQuantity		[int],
		@OldClassification		[nvarchar](50),
		@OldTemperature			[decimal](9,2),
		@OldStorageStatus		[nvarchar](50),
		@OldStorageLocation		[nvarchar](100),
		@OldNotes				[nvarchar](500),
		
		@NewItemID				[nvarchar](100),
		@NewItemQuantity		[int],
		@NewClassification		[nvarchar](50),
		@NewTemperature		[decimal](9,2),
		@NewStorageStatus		[nvarchar](50),
		@NewStorageLocation	[nvarchar](100),
		@NewNotes				[nvarchar](500)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationCheckIn]
		
		SET [ItemID] = @NewItemID,
			[ItemQuantity] = @NewItemQuantity,
			[Classification] = @NewClassification,
			[Temperature] = @NewTemperature,
			[StorageStatus] = @NewStorageStatus,
			[StorageLocation] = @NewStorageLocation,
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
			
		WHERE [DonationCheckInID] = @DonationCheckInID
		  AND [ItemID] = @OldItemID
		  AND [ItemQuantity] = @OldItemQuantity
		  AND ([Classification] = @OldClassification OR ([Classification] IS NULL AND @OldClassification IS NULL))
		  AND [Temperature] = @OldTemperature
		  AND [StorageStatus] = @OldStorageStatus
		  AND ([StorageLocation] = @OldStorageLocation OR ([StorageLocation] IS NULL AND @OldStorageLocation IS NULL))
		  AND ([Notes] = @OldNotes OR ([Notes] IS NULL AND @OldNotes IS NULL))
		  AND [Active] = 1
		   
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Soft delete procedure for DonationCheckIn - used for error fixing (deactivating record).
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_soft_delete_donation_checkin'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_soft_delete_donation_checkin')
BEGIN
    DROP PROCEDURE [dbo].[sp_soft_delete_donation_checkin];
END
GO
CREATE PROCEDURE [dbo].[sp_soft_delete_donation_checkin]
	(
		@DonationCheckInID [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationCheckIn]
		SET [Active] = 0,
			[UpdatedAt] = GETDATE()
		WHERE [DonationCheckInID] = @DonationCheckInID
		
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Update storage status procedure - sets item to "in storage" or similar status.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_donation_checkin_status'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_update_donation_checkin_status')
BEGIN
    DROP PROCEDURE [dbo].[sp_update_donation_checkin_status];
END
GO
CREATE PROCEDURE [dbo].[sp_update_donation_checkin_status]
	(
		@DonationCheckInID [nvarchar](50),
		@StorageStatus [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationCheckIn]
		SET [StorageStatus] = @StorageStatus,
			[UpdatedAt] = GETDATE()
		WHERE [DonationCheckInID] = @DonationCheckInID
		  AND [Active] = 1
		
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Log temperature procedure - used as part of the Check in Donation flow.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_log_checkin_temperature'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_log_checkin_temperature')
BEGIN
    DROP PROCEDURE [dbo].[sp_log_checkin_temperature];
END
GO
CREATE PROCEDURE [dbo].[sp_log_checkin_temperature]
	(
		@DonationCheckInID		[nvarchar](50),
		@UserID					[nvarchar](50),
		@Temperature			[decimal](9,2),
		@CorrectTemperature		[decimal](9,2)
	)
AS
	BEGIN
		DECLARE @LogID [int];
		
		INSERT INTO [dbo].[TempLog]
		(
			[PerishableLocationID],
			[UserID],
			[Temperature],
			[LoggedTime],
			[CorrectTemperature],
			[DonationCheckInID]
		)
		VALUES
		(
			NULL,
			@UserID,
			@Temperature,
			GETDATE(),
			@CorrectTemperature,
			@DonationCheckInID
		)
		
		SELECT SCOPE_IDENTITY() AS TempLogID
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Add to inventory procedure - adds checked-in donation to Item table for inventory tracking.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
    What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_add_checkin_to_inventory'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_add_checkin_to_inventory')
BEGIN
    DROP PROCEDURE [dbo].[sp_add_checkin_to_inventory];
END
GO
CREATE PROCEDURE [dbo].[sp_add_checkin_to_inventory]
	(
		@DonationCheckInID		[nvarchar](50),
		@ItemID				[nvarchar](100),
		@ItemQuantity			[int],
		@ItemLocationID		[int],
		@Classification			[nvarchar](50)
	)
AS
	BEGIN
		DECLARE @ExistingItem [int];
		
		SELECT @ExistingItem = COUNT(*)
		FROM [dbo].[Item]
		WHERE [ItemID] = @ItemID
		  AND [Active] = 1;
		
		IF @ExistingItem > 0
			BEGIN
				UPDATE [dbo].[Item]
				SET [QtyOnHand] = [QtyOnHand] + @ItemQuantity,
					[UpdatedAt] = GETDATE()
				WHERE [ItemID] = @ItemID
				  AND [Active] = 1;
			END
		ELSE
			BEGIN
				INSERT INTO [dbo].[Item]
				(
					[ItemID],
					[ItemLocationID],
					[Weight],
					[Fragile],
					[ItemTypeID],
					[AvgValue],
					[QtyOnHand],
					[QtyReserved],
					[Active],
					[CreatedAt],
					[UpdatedAt]
				)
				VALUES
				(
					@ItemID,
					@ItemLocationID,
					0,
					0,
					@Classification,
					0,
					@ItemQuantity,
					0,
					1,
					GETDATE(),
					GETDATE()
				);
			END
		
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim
Created: 04/10/2026
Summary: Complete check-in procedure - combines logging temperature, updating status, and adding to inventory.
Last Updated By: Yahya Halim
Last Updated: 04/10/2026
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_complete_donation_checkin'
GO
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_complete_donation_checkin')
BEGIN
    DROP PROCEDURE [dbo].[sp_complete_donation_checkin];
END
GO
CREATE PROCEDURE [dbo].[sp_complete_donation_checkin]
	(
		@DonationCheckInID		[nvarchar](50),
		@UserID					[nvarchar](50),
		@Temperature			[decimal](9,2),
		@CorrectTemperature		[decimal](9,2),
		@StorageStatus			[nvarchar](50),
		@ItemLocationID			[int]
	)
AS
	BEGIN
		DECLARE @Result [int] = 0;
		
		BEGIN TRY
			BEGIN TRANSACTION;
			
			-- Update storage status (handle UpdatedAt column if exists)
			IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'UpdatedAt')
			BEGIN
				UPDATE [dbo].[DonationCheckIn]
				SET [StorageStatus] = @StorageStatus,
					[UpdatedAt] = GETDATE()
				WHERE [DonationCheckInID] = @DonationCheckInID;
			END
			ELSE
			BEGIN
				UPDATE [dbo].[DonationCheckIn]
				SET [StorageStatus] = @StorageStatus
				WHERE [DonationCheckInID] = @DonationCheckInID;
			END
			
			-- Log temperature (handle optional DonationCheckInID column)
			IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[TempLog]') AND name = 'DonationCheckInID')
			BEGIN
				INSERT INTO [dbo].[TempLog]
				(
					[PerishableLocationID],
					[UserID],
					[Temperature],
					[LoggedTime],
					[CorrectTemperature],
					[DonationCheckInID]
				)
				VALUES
				(
					NULL,
					@UserID,
					@Temperature,
					GETDATE(),
					@CorrectTemperature,
					@DonationCheckInID
				);
			END
			ELSE
			BEGIN
				INSERT INTO [dbo].[TempLog]
				(
					[UserID],
					[Temperature],
					[LoggedTime],
					[CorrectTemperature]
				)
				VALUES
				(
					@UserID,
					@Temperature,
					GETDATE(),
					@CorrectTemperature
				);
			END
			
			DECLARE @ItemID [nvarchar](100);
			DECLARE @ItemQuantity [int];
			DECLARE @Classification [nvarchar](50);
			
			SELECT @ItemID = [ItemID],
				   @ItemQuantity = [ItemQuantity],
				   @Classification = [Classification]
			FROM [dbo].[DonationCheckIn]
			WHERE [DonationCheckInID] = @DonationCheckInID;
			
			IF @ItemID IS NOT NULL
				BEGIN
					DECLARE @ExistingItem [int];
					
					SELECT @ExistingItem = COUNT(*)
					FROM [dbo].[Item]
					WHERE [ItemID] = @ItemID
					  AND [Active] = 1;
					
					IF @ExistingItem > 0
						BEGIN
							UPDATE [dbo].[Item]
							SET [QtyOnHand] = [QtyOnHand] + @ItemQuantity,
								[ItemLocationID] = COALESCE(@ItemLocationID, [ItemLocationID]),
								[UpdatedAt] = GETDATE()
							WHERE [ItemID] = @ItemID
							  AND [Active] = 1;
						END
					ELSE
						BEGIN
							INSERT INTO [dbo].[Item]
							(
								[ItemID],
								[ItemLocationID],
								[Weight],
								[Fragile],
								[ItemTypeID],
								[AvgValue],
								[QtyOnHand],
								[QtyReserved],
								[Active],
								[CreatedAt],
								[UpdatedAt]
							)
							VALUES
							(
								@ItemID,
								@ItemLocationID,
								0,
								0,
								ISNULL(@Classification, 'General'),
								0,
								@ItemQuantity,
								0,
								1,
								GETDATE(),
								GETDATE()
							);
						END
				END
			
			COMMIT TRANSACTION;
			SELECT 1 AS Result
		END TRY
		BEGIN CATCH
			ROLLBACK TRANSACTION;
			SELECT 0 AS Result
		END CATCH
	END
GO

print '' print '*** Ending Check in Donation scripts'
GO