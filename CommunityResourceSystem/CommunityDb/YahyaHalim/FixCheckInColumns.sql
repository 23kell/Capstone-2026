-- Fix script for Check In Donation - adds missing columns
USE [communityDb]
GO

-- Add Active column to DonationCheckIn if missing
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'Active')
BEGIN
    ALTER TABLE [dbo].[DonationCheckIn] ADD [Active] [bit] NULL;
    UPDATE [dbo].[DonationCheckIn] SET [Active] = 1 WHERE [Active] IS NULL;
    ALTER TABLE [dbo].[DonationCheckIn] ALTER COLUMN [Active] [bit] NOT NULL;
    PRINT 'Added Active column';
END

-- Add CreatedAt column to DonationCheckIn if missing
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'CreatedAt')
BEGIN
    ALTER TABLE [dbo].[DonationCheckIn] ADD [CreatedAt] [datetime] NULL;
    UPDATE [dbo].[DonationCheckIn] SET [CreatedAt] = GETDATE() WHERE [CreatedAt] IS NULL;
    ALTER TABLE [dbo].[DonationCheckIn] ALTER COLUMN [CreatedAt] [datetime] NOT NULL;
    PRINT 'Added CreatedAt column';
END

-- Add UpdatedAt column to DonationCheckIn if missing
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[DonationCheckIn]') AND name = 'UpdatedAt')
BEGIN
    ALTER TABLE [dbo].[DonationCheckIn] ADD [UpdatedAt] [datetime] NULL;
    UPDATE [dbo].[DonationCheckIn] SET [UpdatedAt] = GETDATE() WHERE [UpdatedAt] IS NULL;
    ALTER TABLE [dbo].[DonationCheckIn] ALTER COLUMN [UpdatedAt] [datetime] NOT NULL;
    PRINT 'Added UpdatedAt column';
END

-- Add DonationCheckInID column to TempLog if missing
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[TempLog]') AND name = 'DonationCheckInID')
BEGIN
    ALTER TABLE [dbo].[TempLog] ADD [DonationCheckInID] [nvarchar](50) NULL;
    PRINT 'Added DonationCheckInID to TempLog';
END

-- Drop and recreate the complete stored procedure
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_complete_donation_checkin')
BEGIN
    DROP PROCEDURE [dbo].[sp_complete_donation_checkin];
END
GO

CREATE PROCEDURE [dbo].[sp_complete_donation_checkin]
(
    @DonationCheckInID [nvarchar](50),
    @UserID [nvarchar](50),
    @Temperature [decimal](9,2),
    @CorrectTemperature [decimal](9,2),
    @StorageStatus [nvarchar](50),
    @ItemLocationID [int]
)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        
        UPDATE [dbo].[DonationCheckIn]
        SET [StorageStatus] = @StorageStatus,
            [UpdatedAt] = GETDATE()
        WHERE [DonationCheckInID] = @DonationCheckInID;
        
        IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[dbo].[TempLog]') AND name = 'DonationCheckInID')
        BEGIN
            INSERT INTO [dbo].[TempLog] ([PerishableLocationID], [UserID], [Temperature], [LoggedTime], [CorrectTemperature], [DonationCheckInID])
            VALUES (NULL, @UserID, @Temperature, GETDATE(), @CorrectTemperature, @DonationCheckInID);
        END
        ELSE
        BEGIN
            INSERT INTO [dbo].[TempLog] ([UserID], [Temperature], [LoggedTime], [CorrectTemperature])
            VALUES (@UserID, @Temperature, GETDATE(), @CorrectTemperature);
        END
        
        DECLARE @ItemID [nvarchar](100);
        DECLARE @ItemQuantity [int];
        DECLARE @Classification [nvarchar](50);
        
        SELECT @ItemID = [ItemID], @ItemQuantity = [ItemQuantity], @Classification = [Classification]
        FROM [dbo].[DonationCheckIn]
        WHERE [DonationCheckInID] = @DonationCheckInID;
        
        IF @ItemID IS NOT NULL
        BEGIN
            DECLARE @ExistingItem [int];
            SELECT @ExistingItem = COUNT(*) FROM [dbo].[Item] WHERE [ItemID] = @ItemID AND [Active] = 1;
            
            IF @ExistingItem > 0
            BEGIN
                UPDATE [dbo].[Item]
                SET [QtyOnHand] = [QtyOnHand] + @ItemQuantity,
                    [ItemLocationID] = COALESCE(@ItemLocationID, [ItemLocationID]),
                    [UpdatedAt] = GETDATE()
                WHERE [ItemID] = @ItemID AND [Active] = 1;
            END
            ELSE
            BEGIN
                INSERT INTO [dbo].[Item] ([ItemID], [ItemLocationID], [Weight], [Fragile], [ItemTypeID], [AvgValue], [QtyOnHand], [QtyReserved], [Active], [CreatedAt], [UpdatedAt])
                VALUES (@ItemID, @ItemLocationID, 0, 0, ISNULL(@Classification, 'General'), 0, @ItemQuantity, 0, 1, GETDATE(), GETDATE());
            END
        END
        
        COMMIT TRANSACTION;
        SELECT 1 AS Result;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 0 AS Result;
    END CATCH
END
GO

PRINT 'Fix complete - sp_complete_donation_checkin recreated';
GO