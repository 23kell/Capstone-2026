/*
<Summary>
Creator: Yahya Halim
Created: 02/06/2026
Summary: 
Alters Donation and DonationLine tables to include an 'Active' column for soft deletes.
Updates delete stored procedures to perform soft deletes (deactivation).
Updates select stored procedures to only return active records.

Last Updated By: Yahya Halim
Last Updated: 02/06/2026
What Was Changed: Initial Creation
<Summary>
*/

USE [communityDb]
GO

print ''
print '*** Adding Active column to Donation Table ***'
GO
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Donation]') AND name = 'Active')
BEGIN
    ALTER TABLE [dbo].[Donation]
    ADD [Active] [bit] NOT NULL DEFAULT 1
END
GO

print ''
print '*** Adding Active column to DonationLine Table ***'
GO
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[DonationLine]') AND name = 'Active')
BEGIN
    ALTER TABLE [dbo].[DonationLine]
    ADD [Active] [bit] NOT NULL DEFAULT 1
END
GO

print ''
print '*** Updating sp_delete_donation_by_id to soft delete ***'
GO
ALTER PROCEDURE [dbo].[sp_delete_donation_by_id]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		SET [Active] = 0
		WHERE [DonationID] = @DonationID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Updating sp_delete_donation to soft delete ***'
GO
ALTER PROCEDURE [dbo].[sp_delete_donation]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		SET [Active] = 0
		WHERE [DonationID] = @DonationID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Updating sp_delete_donationlines_by_id to soft delete ***'
GO
ALTER PROCEDURE [dbo].[sp_delete_donationlines_by_id]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationLine]
		SET [Active] = 0
		WHERE [DonationID] = @DonationID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Updating sp_delete_donationline_by_id to soft delete ***'
GO
ALTER PROCEDURE [dbo].[sp_delete_donationline_by_id]
	(
		@DonationLineID int
	)
AS
	BEGIN
		UPDATE [dbo].[DonationLine]
		SET [Active] = 0
		WHERE [DonationLineID] = @DonationLineID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Updating sp_select_donation_by_donationid to filter Active and match Accessor ***'
GO
ALTER PROCEDURE [dbo].[sp_select_donation_by_donationid]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		SELECT
			D.[DonationID],			-- 0
			D.[UserID],				-- 1
			ISNULL(D.[Email], U.[Email]) AS Email, -- 2
			U.[GivenName],			-- 3
			U.[FamilyName],			-- 4
			D.[DonationDescription],-- 5
			D.[DonationDate],		-- 6
			D.[Active],				-- 7
			D.[ProviderID]			-- 8
		FROM [dbo].[Donation] D
		JOIN [dbo].[User] U ON D.[UserID] = U.[UserID]
		WHERE D.[DonationID] = @DonationID
		  AND D.[Active] = 1
	END
GO

print ''
print '*** Updating sp_select_donationlines_by_donationid to filter Active and match Accessor ***'
GO
ALTER PROCEDURE [dbo].[sp_select_donationlines_by_donationid]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		SELECT
			[DonationLineID],		-- 0
			[DonationID],			-- 1
			[ItemQuantity],			-- 2
			[LineDescription],		-- 3
			[Perishable],			-- 4
			[Active]				-- 5
		FROM [dbo].[DonationLine]
		WHERE [DonationID] = @DonationID
		  AND [Active] = 1
	END
GO

print ''
print '*** Updating sp_select_donations_by_user to filter Active and match Accessor ***'
GO
ALTER PROCEDURE [dbo].[sp_select_donations_by_user]
	(
		@UserID NVARCHAR(50)
	)
AS
	BEGIN
		SELECT
			D.[DonationID],			-- 0
			D.[UserID],				-- 1
			ISNULL(D.[Email], U.[Email]) AS Email, -- 2
			U.[GivenName],			-- 3
			U.[FamilyName],			-- 4
			D.[DonationDescription],-- 5
			D.[DonationDate],		-- 6
			D.[Active],				-- 7
			D.[ProviderID]			-- 8
		FROM [dbo].[Donation] D
		JOIN [dbo].[User] U ON D.[UserID] = U.[UserID]
		WHERE D.[UserID] = @UserID
		  AND D.[Active] = 1
	END
GO

print ''
print '*** Creating sp_select_all_donations ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_donations]
AS
	BEGIN
		SELECT
			D.[DonationID],			-- 0
			D.[UserID],				-- 1
			ISNULL(D.[Email], U.[Email]) AS Email, -- 2
			U.[GivenName],			-- 3
			U.[FamilyName],			-- 4
			D.[DonationDescription],-- 5
			D.[DonationDate],		-- 6
			D.[Active],				-- 7
			D.[ProviderID]			-- 8
		FROM [dbo].[Donation] D
		JOIN [dbo].[User] U ON D.[UserID] = U.[UserID]
		WHERE D.[Active] = 1
	END
GO

print ''
print '*** Creating sp_select_donations_by_user_email ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donations_by_user_email]
	(
		@UserID NVARCHAR(50),
		@Email NVARCHAR(50)
	)
AS
	BEGIN
		SELECT
			D.[DonationID],			-- 0
			D.[UserID],				-- 1
			ISNULL(D.[Email], U.[Email]) AS Email, -- 2
			U.[GivenName],			-- 3
			U.[FamilyName],			-- 4
			D.[DonationDescription],-- 5
			D.[DonationDate],		-- 6
			D.[Active],				-- 7
			D.[ProviderID]			-- 8
		FROM [dbo].[Donation] D
		JOIN [dbo].[User] U ON D.[UserID] = U.[UserID]
		WHERE D.[UserID] = @UserID
		  AND (D.[Email] = @Email OR (D.[Email] IS NULL AND U.[Email] = @Email))
		  AND D.[Active] = 1
	END
GO

print ''
print '*** Creating sp_update_donation_description ***'
GO
CREATE PROCEDURE [dbo].[sp_update_donation_description]
	(
		@DonationID				[nvarchar](50),
		@Email					[nvarchar](50),
		@UserID					[nvarchar](50),
		@OldDescription			[nvarchar](500),
		@NewDescription			[nvarchar](500)
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		SET
			[Email] = @Email,
			[DonationDescription] = @NewDescription
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND ([DonationDescription] = @OldDescription 
				OR ([DonationDescription] IS NULL AND @OldDescription IS NULL))
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Updating sp_update_donation to full update with concurrency ***'
GO
ALTER PROCEDURE [dbo].[sp_update_donation]
	(
		@OldDonationID			[nvarchar](50),
		@NewDonationID			[nvarchar](50),
		@NewUserID				[nvarchar](50),
		@NewEmail               [nvarchar](50),
		@NewGivenName           [nvarchar](100),
		@NewFamilyName          [nvarchar](100),
		@NewDonationDescription [nvarchar](500),
		@NewDonationDate		[date],
		@NewProviderID			[nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		SET
			[UserID] = @NewUserID,
			[Email] = @NewEmail,
			[DonationDescription] = @NewDonationDescription,
			[DonationDate] = @NewDonationDate,
			[ProviderID] = @NewProviderID
		WHERE [DonationID] = @OldDonationID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Updating sp_update_donationline to match Accessor (simplified) ***'
GO
ALTER PROCEDURE [dbo].[sp_update_donationline]
	(
		@DonationLineID			[int],
		@DonationID				[nvarchar](50),
		@ItemQuantity			[int],
		@LineDescription		[nvarchar](500),
		@Perishable				[bit]
	)
AS
	BEGIN
		UPDATE [dbo].[DonationLine]
		SET
			[DonationID] = @DonationID,
			[ItemQuantity] = @ItemQuantity,
			[LineDescription] = @LineDescription,
			[Perishable] = @Perishable
		WHERE [DonationLineID] = @DonationLineID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Updating sp_select_aggregated_donation_value_by_userID to filter Active ***'
GO
ALTER PROCEDURE [dbo].[sp_select_aggregated_donation_value_by_userID]
	(
		@UserID NVARCHAR(50)
	)
AS
	BEGIN
		SELECT 
			COUNT(D.[DonationID]) AS TotalDonations,
			COUNT(DL.[DonationLineID]) AS TotalItems,
			SUM(DL.[ItemQuantity]) AS TotalQuantity
		FROM [dbo].[Donation] D
		LEFT JOIN [dbo].[DonationLine] DL ON D.[DonationID] = DL.[DonationID] AND DL.[Active] = 1
		WHERE D.[UserID] = @UserID
		  AND D.[Active] = 1
	END
GO