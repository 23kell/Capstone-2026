/*
<Summary>
Creator: Yahya Halim
Created: 03/06/2026
Summary: Database tables and stored procedures for the Donation Drive tracking and Edit Total feature.
Last Updated By: Yahya Halim
Last Updated: 03/06/2026
What Was Changed: Changed RETURN @@ROWCOUNT to SELECT @@ROWCOUNT to fix ExecuteScalar retrieval.
</Summary>
*/

PRINT '' PRINT '*** using database communityDb ***'
GO
USE [communityDb]
GO

PRINT '' PRINT '*** creating DonationDrive table ***'
GO
IF OBJECT_ID('dbo.[DonationDrive]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DonationDrive]
    (
        [DriveID]               INT             NOT NULL    IDENTITY(100000, 1),
        [DriveName]             NVARCHAR(100)   NOT NULL,
        [Location]              NVARCHAR(100)   NOT NULL,
        [StartDate]             DATE            NOT NULL,
        [EndDate]               DATE            NOT NULL,
        [TotalDonationAmount]   DECIMAL(18,2)   NOT NULL    DEFAULT 0.00,

        CONSTRAINT [pk_donationdrive_driveid]
            PRIMARY KEY ([DriveID] ASC)
    )
END
GO

PRINT '' PRINT '*** inserting sample DonationDrive data ***'
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[DonationDrive])
BEGIN
    INSERT INTO [dbo].[DonationDrive]
        ([DriveName], [Location], [StartDate], [EndDate], [TotalDonationAmount])
    VALUES
        ('Winter Coat Drive 2026', 'Downtown Center', '2026-01-01', '2026-03-31', 5050.00),
        ('Spring Food Drive', 'South Side Hub', '2026-04-01', '2026-05-15', 0.00),
        ('Back to School Supplies', 'North District', '2026-07-20', '2026-08-30', 0.00),
        ('Holiday Toy Drive', 'Downtown Center', '2025-11-01', '2025-12-24', 12500.50)
END
GO

PRINT '' PRINT '*** creating sp_select_all_donation_drives ***'
GO
IF OBJECT_ID('sp_select_all_donation_drives', 'P') IS NOT NULL
    DROP PROCEDURE [sp_select_all_donation_drives]
GO
CREATE PROCEDURE [dbo].[sp_select_all_donation_drives]
AS
BEGIN
    SELECT
        [DriveID],
        [DriveName],
        [Location],
        [StartDate],
        [EndDate],
        [TotalDonationAmount]
    FROM [dbo].[DonationDrive]
    ORDER BY [StartDate] DESC
END
GO

PRINT '' PRINT '*** creating sp_update_donation_drive_total ***'
GO
IF OBJECT_ID('sp_update_donation_drive_total', 'P') IS NOT NULL
    DROP PROCEDURE [sp_update_donation_drive_total]
GO
CREATE PROCEDURE [dbo].[sp_update_donation_drive_total]
(
    @DriveID                INT,
    @OldTotalDonationAmount DECIMAL(18,2),
    @NewTotalDonationAmount DECIMAL(18,2)
)
AS
BEGIN
    UPDATE [dbo].[DonationDrive]
    SET [TotalDonationAmount] = @NewTotalDonationAmount
    WHERE [DriveID] = @DriveID
      AND [TotalDonationAmount] = @OldTotalDonationAmount
    
    SELECT @@ROWCOUNT
END
GO
