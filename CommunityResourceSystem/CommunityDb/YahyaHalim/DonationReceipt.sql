print 'YAHYA HALIM CODE BEGINS - DONATION RECEIPT'
GO
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Yahya Halims Donation Receipt scripts'
GO
/*
<Summary>
Creator: Yahya Halim

Created:
03/04/2026

Summary:
	Database objects for UC-DON-19: Send Donation Receipt + Thank You feature.
	Simple receipt logging table with basic stored procedures.

Last Updated By: Yahya Halim

Last Updated:
03/04/2026

What Was Changed:
	Initial creation
<Summary>
*/

print '' print '*** Creating the DonationReceipt table'
GO
CREATE TABLE [dbo].[DonationReceipt] (
    [ReceiptID]			[int] IDENTITY(100000,1) NOT NULL,
    [DonationID]		[nvarchar](50)		NOT NULL,
    [UserID]			[nvarchar](50)		NOT NULL,
    [ReceiptType]		[nvarchar](20)		NOT NULL DEFAULT 'Digital', -- Digital, Print
    [DeliveryMethod]	[nvarchar](20)		NOT NULL DEFAULT 'Email', -- Email, SMS, Portal, Print
    [RecipientEmail]	[nvarchar](255)		NULL,
    [RecipientPhone]	[nvarchar](20)		NULL,
    [ReceiptContent]	[text]				NOT NULL,
    [ThankYouMessage]	[text]				NULL,
    [DeliveryStatus]	[nvarchar](20)		NOT NULL DEFAULT 'Pending', -- Pending, Sent, Failed
    [SentAt]			[datetime]			NULL,
    [CreatedAt]			[datetime]			NOT NULL DEFAULT GETDATE(),
    [Notes]				[text]				NULL,
    CONSTRAINT [pk_receiptid] PRIMARY KEY ([ReceiptID] ASC),
    CONSTRAINT [fk_receipt_donationid] FOREIGN KEY ([DonationID])
        REFERENCES [dbo].[Donation]([DonationID]),
    CONSTRAINT [fk_receipt_userid] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID])
);
GO

print '' print '*** Creating indexes for DonationReceipt table'
GO
CREATE INDEX [ix_receipt_donationid] ON [dbo].[DonationReceipt] ([DonationID]);
CREATE INDEX [ix_receipt_userid] ON [dbo].[DonationReceipt] ([UserID]);
CREATE INDEX [ix_receipt_status] ON [dbo].[DonationReceipt] ([DeliveryStatus]);
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/04/2026

Summary:
	Creates a new donation receipt record.

Last Updated By: Yahya Halim

Last Updated:
03/04/2026

What Was Changed:
	Initial creation
<Summary>
*/
print '' print '*** Creating procedure sp_insert_donation_receipt'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_receipt]
    @DonationID nvarchar(50),
    @ReceiptType nvarchar(20) = 'Digital',
    @DeliveryMethod nvarchar(20) = 'Email',
    @ReceiptContent text,
    @ThankYouMessage text = NULL,
    @Notes text = NULL
AS
BEGIN
    DECLARE @UserID nvarchar(50)
    DECLARE @Email nvarchar(255)
    DECLARE @Phone nvarchar(20)
    
    -- Get user info from donation
    SELECT @UserID = [UserID]
    FROM [dbo].[Donation]
    WHERE [DonationID] = @DonationID
    
    -- Get user contact info
    SELECT @Email = [Email], @Phone = [PhoneNumber]
    FROM [dbo].[User]
    WHERE [UserID] = @UserID
    
    -- Insert receipt
    INSERT INTO [dbo].[DonationReceipt] (
        [DonationID], [UserID], [ReceiptType], [DeliveryMethod],
        [RecipientEmail], [RecipientPhone], [ReceiptContent],
        [ThankYouMessage], [Notes]
    )
    VALUES (
        @DonationID, @UserID, @ReceiptType, @DeliveryMethod,
        @Email, @Phone, @ReceiptContent, @ThankYouMessage, @Notes
    )
    
    SELECT SCOPE_IDENTITY() AS ReceiptID
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/04/2026

Summary:
	Updates receipt delivery status.

Last Updated By: Yahya Halim

Last Updated:
03/04/2026

What Was Changed:
	Initial creation
<Summary>
*/
print '' print '*** Creating procedure sp_update_receipt_status'
GO
CREATE PROCEDURE [dbo].[sp_update_receipt_status]
    @ReceiptID int,
    @DeliveryStatus nvarchar(20),
    @Notes text = NULL
AS
BEGIN
    UPDATE [dbo].[DonationReceipt]
    SET [DeliveryStatus] = @DeliveryStatus,
        [SentAt] = CASE WHEN @DeliveryStatus = 'Sent' THEN GETDATE() ELSE [SentAt] END,
        [Notes] = CASE WHEN @Notes IS NOT NULL THEN @Notes ELSE [Notes] END
    WHERE [ReceiptID] = @ReceiptID
    
    SELECT @@ROWCOUNT AS RowsAffected
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/04/2026

Summary:
	Gets receipt details by ID.

Last Updated By: Yahya Halim

Last Updated:
03/04/2026

What Was Changed:
	Initial creation
<Summary>
*/
print '' print '*** Creating procedure sp_select_receipt_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_receipt_by_id]
    @ReceiptID int
AS
BEGIN
    SELECT [ReceiptID], 
           [Donation].[DonationDate], [Donation].[DonationDescription],
           [User].[GivenName], [User].[FamilyName]
    FROM [dbo].[DonationReceipt] [Receipt]
    LEFT JOIN [dbo].[Donation] [Donation] ON [Receipt].[DonationID] = [Donation].[DonationID]
    LEFT JOIN [dbo].[User] [User] ON [Receipt].[UserID] = [User].[UserID]
    WHERE [Receipt].[ReceiptID] = @ReceiptID
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/04/2026

Summary:
	Gets all receipts for a user.

Last Updated By: Yahya Halim

Last Updated:
03/04/2026

What Was Changed:
	Initial creation
<Summary>
*/
print '' print '*** Creating procedure sp_select_receipts_by_user'
GO
CREATE PROCEDURE [dbo].[sp_select_receipts_by_user]
    @UserID nvarchar(50)
AS
BEGIN
    SELECT [ReceiptID], 
           [Donation].[DonationDate], [Donation].[DonationDescription]
    FROM [dbo].[DonationReceipt] [Receipt]
    LEFT JOIN [dbo].[Donation] [Donation] ON [Receipt].[DonationID] = [Donation].[DonationID]
    WHERE [Receipt].[UserID] = @UserID
    ORDER BY [Receipt].[CreatedAt] DESC
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/04/2026

Summary:
	Gets all pending receipts for processing.

Last Updated By: Yahya Halim

Last Updated:
03/04/2026

What Was Changed:
	Initial creation
<Summary>
*/
print '' print '*** Creating procedure sp_select_pending_receipts'
GO
CREATE PROCEDURE [dbo].[sp_select_pending_receipts]
AS
BEGIN
    SELECT [ReceiptID], 
           [User].[GivenName], [User].[FamilyName], [User].[Email], [User].[PhoneNumber]
    FROM [dbo].[DonationReceipt] [Receipt]
    LEFT JOIN [dbo].[User] [User] ON [Receipt].[UserID] = [User].[UserID]
    WHERE [Receipt].[DeliveryStatus] = 'Pending'
    ORDER BY [Receipt].[CreatedAt] ASC
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/04/2026

Summary:
	Gets receipts by donation ID.

Last Updated By: Yahya Halim

Last Updated:
03/04/2026

What Was Changed:
	Initial creation
<Summary>
*/
print '' print '*** Creating procedure sp_select_receipts_by_donation'
GO
CREATE PROCEDURE [dbo].[sp_select_receipts_by_donation]
    @DonationID nvarchar(50)
AS
BEGIN
    SELECT *
    FROM [dbo].[DonationReceipt]
    WHERE [DonationID] = @DonationID
    ORDER BY [CreatedAt] DESC
END
GO

print '' print '*** Inserting sample donation receipt records'
GO
INSERT INTO [dbo].[DonationReceipt] (
    [DonationID], [UserID], [ReceiptType], [DeliveryMethod],
    [RecipientEmail], [ReceiptContent], [ThankYouMessage], [DeliveryStatus], [CreatedAt]
)
VALUES
('1001', '11111111-1111-1111-1111-111111111111', 'Digital', 'Email',
 'john.s@communityresource.com', 'Thank you for your donation of food items...', 
 'We appreciate your generosity!', 'Sent', '2026-03-04 10:30:00'),

('1002', '11111111-1111-1111-1111-111111111111', 'Digital', 'Email',
 'john.s@communityresource.com', 'Thank you for your donation of clothing...', 
 'Your contribution makes a difference!', 'Pending', '2026-03-04 11:15:00'),

('1003', '22222222-2222-2222-2222-222222222222', 'Digital', 'Email',
 'jane.[Donation]@communityresource.com', 'Thank you for your donation of household items...', 
 'Your generosity helps our community!', 'Pending', '2026-03-04 14:20:00'),

('1004', '33333333-3333-3333-3333-333333333333', 'Digital', 'Email',
 'mike.[Receipt]@communityresource.com', 'Thank you for your donation of electronics...', 
 'Technology donations help bridge the digital divide!', 'Sent', '2026-03-04 16:45:00'),

('1005', '11111111-1111-1111-1111-111111111111', 'Digital', 'Email',
 'john.s@communityresource.com', 'Thank you for your emergency donation...', 
 'Your quick response saves lives!', 'Failed', '2026-03-04 18:30:00')
GO

print '' print '*** Yahya Halims Donation Receipt scripts completed'
GO
print 'YAHYA HALIM CODE ENDS - DONATION RECEIPT'
GO