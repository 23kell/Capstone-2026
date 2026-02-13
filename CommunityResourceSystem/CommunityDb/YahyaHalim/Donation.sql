/*
<Summary>
Creator: Yahya Halim

Created:
01/23/2026

Summary:
Creation for Donation and DonationLine tables with CRUD stored procedures

Last Updated By: Yahya Halim

Last Updated:
01/27/2026

What Was Changed: Complete implementation with UserAccount linkage
<Summary>
*/

print '' print '*** BEGINING YAHYA HALIM'
GO
USE [communityDb]
GO

print ''
print '*** Creating Donation Table ***'
GO

CREATE TABLE [dbo].[Donation] (
    [DonationID]			[nvarchar](50)		NOT NULL,
    [UserID]				[nvarchar](50)		NOT NULL,
    [Email]					[nvarchar](50)		NULL,
    [DonationDescription]	[nvarchar](500)		NULL,
    [DonationDate]			[date]				NOT NULL DEFAULT GETDATE(),
    [ProviderID]			[nvarchar](50)		NULL,
    [Active]				[bit]				NOT NULL DEFAULT 1,
    CONSTRAINT [pk_donationid] PRIMARY KEY ([DonationID] ASC),
    CONSTRAINT [fk_donation_userid] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_donation_providerid] FOREIGN KEY ([ProviderID])
        REFERENCES [dbo].[ServiceProvider]([ProviderID])
)
GO

print ''
print '*** Inserting Sample Data into Donation Table ***'
GO

-- Insert sample donations
INSERT INTO [dbo].[Donation] ([DonationID], [UserID], [Email], [DonationDescription], [DonationDate], [ProviderID], [Active])
VALUES 
('1001', '11111111-1111-1111-1111-111111111111', 'john.s@communityresource.com', 'General Donation for Annual Fund', '2024-01-15', '47474747-4747-4747-4747-474747474747', 1),
('1002', '11111111-1111-1111-1111-111111111111', 'john.s@communityresource.com', 'Monthly Recurring Donation', '2024-02-01', '47474747-4747-4747-4747-474747474747', 1),
('1003', '22222222-2222-2222-2222-222222222222', 'emily.j@communityresource.com', 'Scholarship Fund Donation', '2024-01-20', '56565656-5656-5656-5656-565656565656', 1),
('1004', '33333333-3333-3333-3333-333333333333', 'michael.b@communityresource.com', 'Building Fund Contribution', '2024-02-10', '35353535-3535-3535-3535-353535353535', 1),
('1005', '44444444-4444-4444-4444-444444444444', 'sarah.w@communityresource.com', 'Emergency Relief Donation', GETDATE(), '47474747-4747-4747-4747-474747474747', 1), 
('1006', '22222222-2222-2222-2222-222222222222', 'emily.j@communityresource.com', 'Memorial Gift for John Smith', '2024-02-05', '47474747-4747-4747-4747-474747474747', 1),
('1007', '55555555-5555-5555-5555-555555555555', 'david.m@communityresource.com', 'Sports Equipment Donation', '2024-01-25', '56565656-5656-5656-5656-565656565656', 1),
('1008', '11111111-1111-1111-1111-111111111111', 'john.s@communityresource.com', 'End of Year Charitable Gift', '2023-12-28', '47474747-4747-4747-4747-474747474747', 1),
('1009', '66666666-6666-6666-6666-666666666666', 'laura.a@communityresource.com', 'Medical Supplies Donation', GETDATE(), '35353535-3535-3535-3535-353535353535', 1), 
('1010', '33333333-3333-3333-3333-333333333333', 'michael.b@communityresource.com', 'Educational Materials Fund', '2024-02-14', '56565656-5656-5656-5656-565656565656', 1),
('1011', '88888888-8888-8888-8888-888888888888', 'Good.User@CommunityResource.com', 'Community Garden Seeds', '2024-03-01', '15151515-1515-1515-1515-151515151515', 1),
('1012', '88888888-8888-8888-8888-888888888888', 'Good.User@CommunityResource.com', 'Youth Center Tech Fund', '2024-03-05', '56565656-5656-5656-5656-565656565656', 1);
GO

print ''
print '*** Data inserted successfully ***'
GO

print ''
print '*** Creating DonationLine Table ***'
GO

CREATE TABLE [dbo].[DonationLine] (
    [DonationLineID]	[int] IDENTITY(100000,1) NOT NULL,
    [DonationID]		[nvarchar](50)			NOT NULL,
    [ItemQuantity]		[int]					NOT NULL DEFAULT 1,
    [LineDescription]	[nvarchar](500)			NULL,
    [Perishable]		[bit]					NOT NULL DEFAULT 0,
    [Active]			[bit]					NOT NULL DEFAULT 1,
    CONSTRAINT [pk_donationlineid] PRIMARY KEY ([DonationLineID] ASC),
    CONSTRAINT [fk_donationline_donationid] FOREIGN KEY ([DonationID])
        REFERENCES [dbo].[Donation]([DonationID])
)
GO

print ''
print '*** Inserting Sample Data into DonationLine Table ***'
GO

INSERT INTO [dbo].[DonationLine] ([DonationID], [ItemQuantity], [LineDescription], [Perishable], [Active])
VALUES
('1001', 1, 'Standard Annual Fund Contribution', 0, 1),
('1002', 1, 'Recurring Support Monthly Credit', 0, 1),
('1005', 10, 'Winter Jackets', 0, 1),
('1009', 50, 'First Aid Kits', 0, 1),
('1011', 25, 'Tomato Seed Packets', 1, 1),
('1012', 2, 'Laptops', 0, 1);
GO

print ''
print '*** Creating sp_insert_donation ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation]
	(
		@DonationID			[nvarchar](50),
		@UserID				[nvarchar](50),
		@Email				[nvarchar](50),
		@DonationDescription [nvarchar](500),
		@DonationDate		[date],
		@ProviderID			[nvarchar](50)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Donation] (
			[DonationID],
			[UserID],
			[Email],
			[DonationDescription],
			[DonationDate],
			[ProviderID]
		)
		VALUES (
			@DonationID,
			@UserID,
			@Email,
			@DonationDescription,
			@DonationDate,
			@ProviderID
		)
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Creating sp_select_donation_by_donationid ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_by_donationid]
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
	END
GO

print ''
print '*** Creating sp_select_donationlines_by_donationid ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donationlines_by_donationid]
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
	END
GO

print ''
print '*** Creating sp_update_donation ***'
GO
CREATE PROCEDURE [dbo].[sp_update_donation]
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
print '*** Creating sp_delete_donation_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_donation_by_id]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		DELETE FROM [dbo].[Donation]
		WHERE [DonationID] = @DonationID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Creating sp_delete_donationlines_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_donationlines_by_id]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		DELETE FROM [dbo].[DonationLine]
		WHERE [DonationID] = @DonationID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Creating sp_select_donations_by_user ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donations_by_user]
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
	END
GO

print ''
print '*** Creating sp_insert_donationline ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_donationline]
	(
		@DonationID			[nvarchar](50),
		@ItemQuantity		[int],
		@LineDescription	[nvarchar](500),
		@Perishable			[bit]
	)
AS
	BEGIN
		INSERT INTO [dbo].[DonationLine] (
			[DonationID],
			[ItemQuantity],
			[LineDescription],
			[Perishable]
		)
		VALUES (
			@DonationID,
			@ItemQuantity,
			@LineDescription,
			@Perishable
		)
		
		RETURN SCOPE_IDENTITY()
	END
GO

print ''
print '*** Creating sp_update_donationline ***'
GO
CREATE PROCEDURE [dbo].[sp_update_donationline]
	(
		@DonationID				[nvarchar](50),
		@OldItemQuantity		[int],
		@OldLineDescription		[nvarchar](500),
		@OldPerishable			[bit],
		@NewItemQuantity		[int],
		@NewLineDescription		[nvarchar](500),
		@NewPerishable			[bit]
	)
AS
	BEGIN
		UPDATE [dbo].[DonationLine]
		SET
			[ItemQuantity] = @NewItemQuantity,
			[LineDescription] = @NewLineDescription,
			[Perishable] = @NewPerishable
		WHERE [DonationID] = @DonationID
		  AND [ItemQuantity] = @OldItemQuantity
		  AND ([LineDescription] = @OldLineDescription 
				OR ([LineDescription] IS NULL AND @OldLineDescription IS NULL))
		  AND [Perishable] = @OldPerishable
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Creating sp_select_aggregated_donation_value_by_userID ***'
GO
CREATE PROCEDURE [dbo].[sp_select_aggregated_donation_value_by_userID]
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
		LEFT JOIN [dbo].[DonationLine] DL ON D.[DonationID] = DL.[DonationID]
		WHERE D.[UserID] = @UserID
	END
GO

print ''
print '*** Creating sp_delete_donation ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_donation]
	(
		@DonationID nvarchar(50)
	)
AS
	BEGIN
		DELETE FROM [dbo].[Donation]
		WHERE [DonationID] = @DonationID
		
		RETURN @@ROWCOUNT
	END
GO

print ''
print '*** Creating sp_insert_donation (alternate version) ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_v2]
	(
		@UserID					[nvarchar](50),
		@Email					[nvarchar](50) = NULL,
		@DonationDescription	[nvarchar](500),
		@DonationDate			[date],
		@ProviderID				[nvarchar](50)
	)
AS
	BEGIN
		DECLARE @NewDonationID nvarchar(50)
		SET @NewDonationID = 'DON' + CAST(NEWID() AS nvarchar(36))
		
		INSERT INTO [dbo].[Donation] (
			[DonationID],
			[UserID],
			[Email],
			[DonationDescription],
			[DonationDate],
			[ProviderID]
		)
		VALUES (
			@NewDonationID,
			@UserID,
			@Email,
			@DonationDescription,
			@DonationDate,
			@ProviderID
		)
		
		SELECT @NewDonationID AS DonationID
	END
GO

print ''
print '*** Creating sp_delete_donationline_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_donationline_by_id]
	(
		@DonationLineID int
	)
AS
	BEGIN
		DELETE FROM [dbo].[DonationLine]
		WHERE [DonationLineID] = @DonationLineID
		
		RETURN @@ROWCOUNT
	END
GO