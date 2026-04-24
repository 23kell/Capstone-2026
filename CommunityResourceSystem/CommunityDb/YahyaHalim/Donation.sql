print 'YAHYA HALIM CODE BEGINS'
GO
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Yahya Halims scripts'
GO
/*
<Summary>
Creator: Yahya Halim

Created:
01/23/2026

Summary:
	Creation for Donation and DonationLine tables with CRUD stored procedures.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Added Status and HandoffType columns, updated all procedures to follow standard format.
<Summary>
*/
print '' print '*** Creating the Donation table'
GO
CREATE TABLE [dbo].[Donation] (
    [DonationID]			[nvarchar](50)		NOT NULL,
    [UserID]				[nvarchar](50)		NOT NULL,
    [Email]					[nvarchar](50)		NULL,
    [DonationDescription]	[nvarchar](500)		NULL,
    [DonationDate]			[date]				NOT NULL DEFAULT GETDATE(),
    [ProviderID]			[nvarchar](50)		NULL,
    [Status]				[nvarchar](50)		NOT NULL DEFAULT 'Pending', -- Pending, Approved, Completed, Cancelled
    [HandoffType]			[nvarchar](50)		NOT NULL DEFAULT 'Drop-off', -- Drop-off, Pick-up
    [Active]				[bit]				NOT NULL DEFAULT 1,
    [CreatedAt]				[datetime]			NOT NULL DEFAULT GETDATE(),
    [UpdatedAt]				[datetime]			NOT NULL DEFAULT GETDATE(),
    [Notes]					[text]				NULL,
    CONSTRAINT [pk_donationid] PRIMARY KEY ([DonationID] ASC),
    CONSTRAINT [fk_donation_userid] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_donation_providerid] FOREIGN KEY ([ProviderID])
        REFERENCES [dbo].[ServiceProvider]([ProviderID])
);
GO

print '' print '*** Inserting sample donation records'
print '' print '*** Inserting sample donation records'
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
    '1001', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'General Donation for Annual Fund',
    '2024-01-15',
    '47474747-4747-4747-4747-474747474747', 
    'Approved',
    'Drop-off',
    'System Donation Note 1'
),
(	
    '1002', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'Monthly Recurring Donation',
    '2024-02-01',
    '47474747-4747-4747-4747-474747474747', 
    'Approved',
    'Drop-off',
    'System Donation Note 2'
),
(	
    '1003', 
    '22222222-2222-2222-2222-222222222222', 
    'emily.j@communityresource.com',
    'Scholarship Fund Donation',
    '2024-01-20',
    '56565656-5656-5656-5656-565656565656', 
    'Approved',
    'Pick-up',
    'System Donation Note 3'
),
(	
    '1004', 
    '33333333-3333-3333-3333-333333333333', 
    'michael.b@communityresource.com',
    'Building Fund Contribution',
    '2024-02-10',
    '35353535-3535-3535-3535-353535353535', 
    'Pending',
    'Drop-off',
    'System Donation Note 4'
),
(	
    '1005', 
    '44444444-4444-4444-4444-444444444444', 
    'sarah.w@communityresource.com',
    'Emergency Relief Donation',
    GETDATE(),
    '47474747-4747-4747-4747-474747474747', 
    'Pending',
    'Pick-up',
    'System Donation Note 5'
);
GO

print '' print '*** Creating the DonationLine table'
GO
CREATE TABLE [dbo].[DonationLine] (
    [DonationLineID]	[int] IDENTITY(100000,1) NOT NULL,
    [DonationID]		[nvarchar](50)			NOT NULL,
    [ItemID]			[nvarchar](100)			NULL,
    [ItemQuantity]		[int]					NOT NULL DEFAULT 1,
    [LineDescription]	[nvarchar](500)			NULL,
    [Perishable]		[bit]					NOT NULL DEFAULT 0,
    [Active]			[bit]					NOT NULL DEFAULT 1,
    [CreatedAt]			[datetime]				NOT NULL DEFAULT GETDATE(),
    [UpdatedAt]			[datetime]				NOT NULL DEFAULT GETDATE(),
    [Notes]				[text]					NULL,
    CONSTRAINT [pk_donationlineid] PRIMARY KEY ([DonationLineID] ASC),
    CONSTRAINT [fk_donationline_donationid] FOREIGN KEY ([DonationID])
        REFERENCES [dbo].[Donation]([DonationID])
);
GO

print '' print '*** Inserting sample donation line records'
GO
INSERT INTO [dbo].[DonationLine] 
(
    [DonationID],
    [ItemQuantity],
    [LineDescription],
    [Perishable],
    [Notes]
)
VALUES
(	
    '1001',
    1,
    'Cash Donation - $500',
    0,
    'Annual fund cash donation'
),
(	
    '1001',
    5,
    'Children Books',
    0,
    'Educational materials for youth program'
),
(	
    '1002',
    1,
    'Monthly Support - $100',
    0,
    'Recurring monthly donation'
),
(	
    '1003',
    2,
    'Scholarship Books',
    0,
    'Textbooks for scholarship students'
),
(	
    '1003',
    1,
    'Scholarship Funds - $1000',
    0,
    'Financial aid for deserving student'
),
(	
    '1004',
    20,
    'Building Materials - Paint',
    0,
    'Paint for community center renovation'
),
(	
    '1004',
    10,
    'Building Materials - Brushes',
    0,
    'Paint brushes and rollers'
),
(	
    '1005',
    50,
    'Emergency Food Kits',
    1,
    'Non-perishable food items for disaster relief'
),
(	
    '1005',
    25,
    'Emergency Blankets',
    0,
    'Warm blankets for emergency shelter'
),
(	
    '1005',
    100,
    'Water Bottles',
    0,
    'Cases of bottled water for emergency distribution'
);
GO

/*
<Summary>
Creator: Yahya Halim

Created:
01/23/2026

Summary:
	The general insert procedure for Donation table records.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** create procedure sp_insert_donation'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation]
	(
		@DonationID			[nvarchar](50),
		@UserID				[nvarchar](50),
		@Email				[nvarchar](50),
		@DonationDescription [nvarchar](500),
		@DonationDate		[date],
		@ProviderID			[nvarchar](50),
		@Status				[nvarchar](50),
		@HandoffType		[nvarchar](50),
		@Notes				[text]
	)
AS
	BEGIN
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
			[CreatedAt],
			[UpdatedAt],
			[Notes]
		)
		VALUES 
		(
			@DonationID,
			@UserID,
			@Email,
			@DonationDescription,
			@DonationDate,
			@ProviderID,
			@Status,
			@HandoffType,
			GETDATE(), -- CreatedAt
			GETDATE(), -- UpdatedAt
			@Notes
		)
		
		SELECT @DonationID AS DonationID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
01/23/2026

Summary:
	The general update procedure for Donation table records.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Updated SP parameters to match the columns shown in the data dictionary.
<Summary>
*/
print '' print '*** create procedure sp_update_donation'
GO
CREATE PROCEDURE [dbo].[sp_update_donation]
	(
		-- Record Search Key
		@DonationID				[nvarchar](50),
		
		-- Existing Value(s)
		@UserID					[nvarchar](50),
		@Email					[nvarchar](50),
		@DonationDescription	[nvarchar](500),
		@DonationDate			[date],
		@ProviderID				[nvarchar](50),
		@Status					[nvarchar](50),
		@HandoffType			[nvarchar](50),
		@Active					[bit],
		@Notes					[text],
		
		-- New Value(s)
		@NewUserID				[nvarchar](50),
		@NewEmail				[nvarchar](50),
		@NewDonationDescription	[nvarchar](500),
		@NewDonationDate		[date],
		@NewProviderID			[nvarchar](50),
		@NewStatus				[nvarchar](50),
		@NewHandoffType			[nvarchar](50),
		@NewActive				[bit],
		@NewNotes				[text]
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		
		SET [UserID] = @NewUserID,
			[Email] = @NewEmail,
			[DonationDescription] = @NewDonationDescription,
			[DonationDate] = @NewDonationDate,
			[ProviderID] = @NewProviderID,
			[Status] = @NewStatus,
			[HandoffType] = @NewHandoffType,
			[Active] = @NewActive,
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
			
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND (([Email] = @Email) OR ([Email] IS NULL AND @Email IS NULL))
		  AND (([DonationDescription] = @DonationDescription) 
		   OR ([DonationDescription] IS NULL AND @DonationDescription IS NULL))
		  AND [DonationDate] = @DonationDate
		  AND (([ProviderID] = @ProviderID) OR ([ProviderID] IS NULL AND @ProviderID IS NULL))
		  AND [Status] = @Status
		  AND [HandoffType] = @HandoffType
		  AND [Active] = @Active
		  AND (CAST([Notes] AS NVARCHAR(MAX)) = CAST(@Notes AS NVARCHAR(MAX)) 
		   OR ([Notes] IS NULL AND @Notes IS NULL))
		   
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The select procedure for getting one Donation table record by its ID.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donation_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_by_id]
	(
		@DonationID [nvarchar](50)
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
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
		   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
	The select procedure for getting one Donation table record by its ID.
	Fixes naming inconsistency between stored procedure and C# code.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
	Initial Creation - Added missing stored procedure that C# accessor calls.
<Summary>
*/
print '' print '*** create procedure sp_select_donation_by_donation_id'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_by_donation_id]
	(
		@DonationID [nvarchar](50)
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
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
			   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[DonationID] = @DonationID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The select procedure for getting all Donation table records.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation - Fixed missing Status and HandoffType columns.
<Summary>
*/
print '' print '*** create procedure sp_select_all_donations'
GO
CREATE PROCEDURE [dbo].[sp_select_all_donations]
AS
	BEGIN
		SELECT [dbo].[Donation].[DonationID],
			   [dbo].[Donation].[UserID],
			   ISNULL([dbo].[Donation].[Email], [dbo].[User].[Email]) AS Email,
			   [dbo].[User].[GivenName],
			   [dbo].[User].[FamilyName],
			   [dbo].[Donation].[DonationDescription],
			   [dbo].[Donation].[DonationDate],
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
		   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		ORDER BY [dbo].[Donation].[DonationDate] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The select procedure for getting Donation table records by User ID.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donations_by_user_id'
GO
CREATE PROCEDURE [dbo].[sp_select_donations_by_user_id]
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
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
			   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[UserID] = @UserID
		ORDER BY [dbo].[Donation].[DonationDate] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
	The select procedure for getting Donation table records by User ID and Email.
	Fixes naming inconsistency between stored procedure and C# code.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
	Initial Creation - Added missing stored procedure that C# accessor calls.
<Summary>
*/
print '' print '*** create procedure sp_select_donations_by_user_id_email'
GO
CREATE PROCEDURE [dbo].[sp_select_donations_by_user_id_email]
	(
		@UserID [nvarchar](50),
		@Email [nvarchar](50)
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
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
			   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[UserID] = @UserID
		  AND (([dbo].[Donation].[Email] = @Email) OR ([dbo].[User].[Email] = @Email))
		ORDER BY [dbo].[Donation].[DonationDate] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The select procedure for getting donations by status.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donations_by_status'
GO
CREATE PROCEDURE [dbo].[sp_select_donations_by_status]
	(
		@Status [nvarchar](50)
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
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
		   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[Status] = @Status
		ORDER BY [dbo].[Donation].[DonationDate] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The select procedure for getting donations by handoff type.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donations_by_handoff_type'
GO
CREATE PROCEDURE [dbo].[sp_select_donations_by_handoff_type]
	(
		@HandoffType [nvarchar](50)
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
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
		   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[HandoffType] = @HandoffType
		ORDER BY [dbo].[Donation].[DonationDate] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The procedure to update donation status.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_donation_status'
GO
CREATE PROCEDURE [dbo].[sp_update_donation_status]
	(
		@DonationID [nvarchar](50),
		@Status [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		SET [Status] = @Status,
			[UpdatedAt] = GETDATE()
		WHERE [DonationID] = @DonationID
		
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The soft delete procedure for Donation table records.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_soft_delete_donation'
GO
CREATE PROCEDURE [dbo].[sp_soft_delete_donation]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		SET [Active] = 0,
			[UpdatedAt] = GETDATE()
		WHERE [DonationID] = @DonationID
		
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
01/23/2026

Summary:
	The insert procedure for DonationLine table records.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Updated to return the new ID.
<Summary>
*/
print '' print '*** create procedure sp_insert_donationline'
GO
CREATE PROCEDURE [dbo].[sp_insert_donationline]
	(
		@DonationID			[nvarchar](50),
		@ItemQuantity		[int],
		@LineDescription	[nvarchar](500),
		@Perishable			[bit],
		@Notes				[text]
	)
AS
	BEGIN
		INSERT INTO [dbo].[DonationLine] 
		(
			[DonationID],
			[ItemQuantity],
			[LineDescription],
			[Perishable],
			[CreatedAt],
			[UpdatedAt],
			[Notes]
		)
		VALUES 
		(
			@DonationID,
			@ItemQuantity,
			@LineDescription,
			@Perishable,
			GETDATE(), -- CreatedAt
			GETDATE(), -- UpdatedAt
			@Notes
		)
		
		SELECT SCOPE_IDENTITY() AS DonationLineID
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
01/23/2026

Summary:
	The update procedure for DonationLine table records.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Updated to use proper optimistic concurrency control.
<Summary>
*/
print '' print '*** create procedure sp_update_donationline'
GO
CREATE PROCEDURE [dbo].[sp_update_donationline]
	(
		-- Record Search Key
		@DonationLineID			[int],
		
		-- Existing Value(s)
		@ItemQuantity			[int],
		@LineDescription		[nvarchar](500),
		@Perishable				[bit],
		@Active					[bit],
		@Notes					[text],
		
		-- New Value(s)
		@NewItemQuantity		[int],
		@NewLineDescription		[nvarchar](500),
		@NewPerishable			[bit],
		@NewActive				[bit],
		@NewNotes				[text]
	)
AS
	BEGIN
		UPDATE [dbo].[DonationLine]
		
		SET [ItemQuantity] = @NewItemQuantity,
			[LineDescription] = @NewLineDescription,
			[Perishable] = @NewPerishable,
			[Active] = @NewActive,
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
			
		WHERE [DonationLineID] = @DonationLineID
		  AND [ItemQuantity] = @ItemQuantity
		  AND (([LineDescription] = @LineDescription) 
		   OR ([LineDescription] IS NULL AND @LineDescription IS NULL))
		  AND [Perishable] = @Perishable
		  AND [Active] = @Active
		  AND (CAST([Notes] AS NVARCHAR(MAX)) = CAST(@Notes AS NVARCHAR(MAX)) 
		   OR ([Notes] IS NULL AND @Notes IS NULL))
		   
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The select procedure for getting DonationLine records by Donation ID.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donationlines_by_donationid'
GO
CREATE PROCEDURE [dbo].[sp_select_donationlines_by_donationid]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [DonationLineID],
			   [DonationID],
			   [ItemQuantity],
			   [LineDescription],
			   [Perishable],
			   [Active],
			   [CreatedAt],
			   [UpdatedAt],
			   [Notes]
		FROM [dbo].[DonationLine]
		WHERE [DonationID] = @DonationID
		  AND [Active] = 1
		ORDER BY [CreatedAt] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
	The select procedure for getting DonationLine records by Donation ID.
	Fixes naming inconsistency between stored procedure and C# code.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
	Initial Creation - Added missing stored procedure that C# accessor calls.
<Summary>
*/
print '' print '*** create procedure sp_select_donation_lines_by_donation_id'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_lines_by_donation_id]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		SELECT [DonationLineID],
			   [DonationID],
			   [ItemQuantity],
			   [LineDescription],
			   [Perishable],
			   [Active],
			   [CreatedAt],
			   [UpdatedAt],
			   [Notes]
		FROM [dbo].[DonationLine]
		WHERE [DonationID] = @DonationID
		  AND [Active] = 1
		ORDER BY [CreatedAt] DESC
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The delete procedure for DonationLine table records by ID.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_donationline_by_id'
GO
CREATE PROCEDURE [dbo].[sp_delete_donationline_by_id]
	(
		@DonationLineID [int]
	)
AS
	BEGIN
		DELETE FROM [dbo].[DonationLine]
		WHERE [DonationLineID] = @DonationLineID
		
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The soft delete procedure for DonationLine table records by Donation ID.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_donationlines_by_id'
GO
CREATE PROCEDURE [dbo].[sp_delete_donationlines_by_id]
	(
		@DonationID [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[DonationLine]
		SET [Active] = 0,
			[UpdatedAt] = GETDATE()
		WHERE [DonationID] = @DonationID
		
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/21/2026

Summary:
	The procedure to get aggregated donation values by User ID.

Last Updated By: Yahya Halim

Last Updated:
02/21/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_aggregated_donation_value_by_userid'
GO
CREATE PROCEDURE [dbo].[sp_select_aggregated_donation_value_by_userid]
	(
		@UserID [nvarchar](50)
	)
AS
	BEGIN
		SELECT COUNT(DISTINCT [dbo].[Donation].[DonationID]) AS TotalDonations,
			   COUNT([dbo].[DonationLine].[DonationLineID]) AS TotalItems,
			   SUM([dbo].[DonationLine].[ItemQuantity]) AS TotalQuantity
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[DonationLine] ON [dbo].[Donation].[DonationID] = [dbo].[DonationLine].[DonationID]
		WHERE [dbo].[Donation].[UserID] = @UserID
		  AND [dbo].[Donation].[Active] = 1
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/24/2026

Summary:
	The procedure to update only the DonationDescription column for a Donation record.
	Used by the edit form when the user changes the donation description.

Last Updated By: Yahya Halim

Last Updated:
02/24/2026

What Was Changed:
	Initial Creation - Added missing stored procedure that C# accessor calls.
<Summary>
*/
print '' print '*** create procedure sp_update_donation_description'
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
		
		SET [DonationDescription] = @NewDescription,
			[UpdatedAt] = GETDATE()
			
		WHERE [DonationID] = @DonationID
		  AND [UserID] = @UserID
		  AND (([Email] = @Email) OR ([Email] IS NULL AND @Email IS NULL))
		  AND (([DonationDescription] = @OldDescription) 
		   OR ([DonationDescription] IS NULL AND @OldDescription IS NULL))
		   
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
02/24/2026

Summary:
	The select procedure for getting Donation table records by User ID and Email.

Last Updated By: Yahya Halim

Last Updated:
02/24/2026

What Was Changed:
	Initial Creation - Added missing stored procedure that C# accessor calls.
<Summary>
*/
print '' print '*** create procedure sp_select_donations_by_user_email'
GO
CREATE PROCEDURE [dbo].[sp_select_donations_by_user_email]
	(
		@UserID [nvarchar](50),
		@Email [nvarchar](50)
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
			   [dbo].[Donation].[Active],              -- Boolean at index 7 as expected by C# code
			   [dbo].[Donation].[ProviderID],          -- String at index 8 as expected by C# code
			   [dbo].[Donation].[Status],              -- String at index 9 as expected by C# code
			   [dbo].[Donation].[HandoffType],          -- String at index 10 as expected by C# code
		   [dbo].[Donation].[Notes]                 -- Notes column at index 11 as expected by C# code
		FROM [dbo].[Donation]
		LEFT JOIN [dbo].[User] ON [dbo].[Donation].[UserID] = [dbo].[User].[UserID]
		WHERE [dbo].[Donation].[UserID] = @UserID
		  AND (([dbo].[Donation].[Email] = @Email) OR ([dbo].[User].[Email] = @Email))
		ORDER BY [dbo].[Donation].[DonationDate] DESC
	END
GO

print '' print '*** Ending Yahya Halim scripts'
GO