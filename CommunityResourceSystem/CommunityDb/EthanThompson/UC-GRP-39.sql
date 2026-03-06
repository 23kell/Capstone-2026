/*
<Summary>
Creator:            Ethan Thompson
Created:            02/26/2026
Summary:            Creates the DonationRequest and DonationRequestLine tables,
                    seeds sample data, and defines stored procedures for the
                    Create Donation Request feature.
Last Updated By:    Mohmed Ahmed
Last Updated:       02/26/2026
What Was Changed:   Add fields [StreetAddress], [City], [State], [ZipCode], [IsActive] to DonationRequest Table.
					Add field [RequestID] to DonationRequestLine Table.
					Update inserting sample data for DonationRequest and DonationRequestLine.
					Update stored Procedures to match table changes.
<Summary>
*/

print '' print '*** using database communityDb ***'
GO
USE [communityDb]
GO

-- =============================================
-- DonationRequest Table
-- =============================================

print '' print '*** creating DonationRequest table (if missing) ***'
GO
IF OBJECT_ID('dbo.[DonationRequest]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DonationRequest]
    (
        [DonationRequestID]         INT             NOT NULL    IDENTITY(10000, 1),
        [UserID]                    NVARCHAR(50)    NOT NULL,
        [StreetAddress]             NVARCHAR(150)   NOT NULL,
        [City]                      NVARCHAR(100)   NOT NULL,
        [State]                     NVARCHAR(50)    NOT NULL,
        [ZipCode]                   NVARCHAR(10)    NOT NULL,
        [StatusID]                  NVARCHAR(50)    NOT NULL DEFAULT 'Pending',
        [PickupDeliveryDetailsID]   INT             NOT NULL,
        [RequestDate]               DATE            NOT NULL    DEFAULT GETDATE(),
        [IsActive]                  BIT             NOT NULL    DEFAULT 1,
        CONSTRAINT [pk_donationrequest_donationrequestid]
            PRIMARY KEY ([DonationRequestID] ASC),
        CONSTRAINT [fk_donationrequest_userid]
            FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID]),
        CONSTRAINT [fk_donationrequest_status]
            FOREIGN KEY ([StatusID]) REFERENCES [dbo].[Status]([StatusID]),
        CONSTRAINT [fk_donationrequest_pickupdelivery]
            FOREIGN KEY ([PickupDeliveryDetailsID]) 
			REFERENCES [dbo].[PickupDeliveryDetail]([PickupDeliveryDetailID])
    );
END
GO

-- =============================================
-- DonationRequestLine Table
-- =============================================

print '' print '*** creating DonationRequestLine table (if missing) ***'
GO
IF OBJECT_ID('dbo.[DonationRequestLine]', 'U') IS NULL
BEGIN
     CREATE TABLE [dbo].[DonationRequestLine]
    (
        [DonationRequestLineID] INT IDENTITY(10000,1)   NOT NULL,
        [DonationRequestID]     INT                     NOT NULL,   
        [ItemID]                NVARCHAR(150)           NOT NULL,
        [Quantity]              INT                     NOT NULL,
        [Perishable]            BIT                     NOT NULL    DEFAULT 0,
        [StatusID]              NVARCHAR(50)            NOT NULL,
        CONSTRAINT [pk_donationrequestline_donationrequestid_itemid]
            PRIMARY KEY ([DonationRequestID] ASC, [ItemID] ASC),
        CONSTRAINT [fk_donationrequestline_donationrequestid]
            FOREIGN KEY ([DonationRequestID]) REFERENCES [dbo].[DonationRequest]([DonationRequestID])
        -- FK to Item and Status intentionally omitted until those tables are confirmed.
    );
END
GO

-- =============================================
-- Sample Data
-- =============================================

print '' print '*** inserting sample DonationRequest data (if empty) ***'
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[DonationRequest])
BEGIN
    INSERT INTO [dbo].[DonationRequest]
        ([UserID], [StreetAddress], [City], [State], [ZipCode], [StatusID], 
		[PickupDeliveryDetailsID], [RequestDate], [IsActive])
    VALUES
         ('77777777-7777-7777-7777-777777777777', '707 Grand Ave', 'Des Moines',
         'IA', '50311', 'Pending', 10000, '2026-03-01', 1),
        ('88888888-8888-8888-8888-888888888888', '808 1st Ave', 'Cedar Rapids',
         'IA', '52404', 'Approved', 10001, '2026-03-02', 1),
        ('99999999-9999-9999-9999-999999999999', '909 Locust St', 'Davenport',
         'IA', '52803', 'Completed', 10002, '2026-03-03', 1),
        ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '1010 Hamilton Blvd', 'Sioux City',
         'IA', '51104', 'Pending', 10003, '2026-03-04', 1),
        ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '1111 Walnut St', 'Des Moines',
         'IA', '50312', 'InProgress', 10004, '2026-03-05', 1),
        ('cccccccc-cccc-cccc-cccc-cccccccccccc', '1200 Main St', 'Ames',
         'IA', '50010', 'Pending', 10005, '2026-03-06', 1),
        ('dddddddd-dddd-dddd-dddd-dddddddddddd', '450 Oak Ave', 'Iowa City',
         'IA', '52240', 'Approved', 10006, '2026-03-07', 1);
END
GO

print '' print '*** inserting sample DonationRequestLine data (if empty) ***'
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[DonationRequestLine])
BEGIN
    INSERT INTO [dbo].[DonationRequestLine]
        ([DonationRequestID], [ItemID], [Quantity], [Perishable], [StatusID])
    VALUES
        (10000, 'CAN001', 10, 0, 'Pending'),
        (10001, 'RICE005', 5, 0, 'Pending'),
        (10002, 'MILK02', 8, 1, 'Approved'),
        (10003, 'INSULIN', 3, 1, 'Pending'),
        (10004, 'SOFA', 1, 0, 'Approved'),
        (10005, 'LAPTOP', 2, 0, 'Completed'),
        (10006, 'TSHIRT', 20, 0, 'Pending');
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

/*
<Summary>
Creator:            Ethan Thompson
Created:            02/26/2026
Summary:            Inserts a new donation request for the given user and
                    returns the auto-generated DonationRequestID.
Last Updated By:    Mohmed Ahmed
Last Updated:       03/03/2026
What Was Changed:   Updated to match the table updates.
<Summary>
*/
print '' print '*** creating sp_insert_donation_request ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_request]
(
    @UserID                  NVARCHAR(50),
    @StreetAddress           NVARCHAR(150),
    @City                    NVARCHAR(100),
    @State                   NVARCHAR(50),
    @ZipCode                 NVARCHAR(10),
    @StatusID                NVARCHAR(50),
    @PickupDeliveryDetailsID INT,
    @IsActive                BIT = 1          -- optional default
)
AS
BEGIN
    INSERT INTO [dbo].[DonationRequest]
        ([UserID], [StreetAddress], [City], [State], [ZipCode],
         [StatusID], [PickupDeliveryDetailsID], [RequestDate], [IsActive])
    VALUES
        (@UserID, @StreetAddress, @City, @State, @ZipCode,
         @StatusID, @PickupDeliveryDetailsID, GETDATE(), @IsActive)

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [NewDonationRequestID]
END
GO

/*
<Summary>
Creator:            Ethan Thompson
Created:            02/26/2026
Summary:            Inserts a single line item into the DonationRequestLine
                    table for a given donation request. Returns 1 on success.
Last Updated By:    Ethan Thompson
Last Updated:       02/26/2026
What Was Changed:   Initial Creation
<Summary>
*/
print '' print '*** creating sp_insert_donation_request_line ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_request_line]
(
    @DonationRequestID  INT,
    @ItemID             NVARCHAR(150),
    @Quantity           INT,
    @Perishable         BIT,
    @StatusID           NVARCHAR(50)
)
AS
BEGIN
    INSERT INTO [dbo].[DonationRequestLine]
        ([DonationRequestID], [ItemID], [Quantity], [Perishable], [StatusID])
    VALUES
        (@DonationRequestID, @ItemID, @Quantity, @Perishable, @StatusID)

    RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator:            Ethan Thompson
Created:            02/26/2026
Summary:            Selects all donation requests belonging to the given
                    UserID, ordered by most recently requested first.
Last Updated By:    Mohmed Ahmed
Last Updated:       03/03/2026
What Was Changed:   Updated to match the table updates.
<Summary>
*/
print '' print '*** creating sp_select_donation_requests_by_user ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_requests_by_user]
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SELECT
        [DonationRequestID],
        [UserID],
        [StreetAddress],
        [City],
        [State],
        [ZipCode],
        [StatusID],
        [PickupDeliveryDetailsID],
        [RequestDate],
        [IsActive]
    FROM [dbo].[DonationRequest]
    WHERE [UserID] = @UserID
    ORDER BY [RequestDate] DESC
END
GO

/*
<Summary>
Creator:            Ethan Thompson
Created:            02/26/2026
Summary:            Selects all line items belonging to the given
                    DonationRequestID.
Last Updated By:    Ethan Thompson
Last Updated:       02/26/2026
What Was Changed:   Initial Creation
<Summary>
*/
print '' print '*** creating sp_select_donation_request_lines_by_request_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_request_lines_by_request_id]
(
    @DonationRequestID INT
)
AS
BEGIN
    SELECT
        [DonationRequestID],
        [ItemID],
        [Quantity],
        [Perishable],
        [StatusID]
    FROM [dbo].[DonationRequestLine]
    WHERE [DonationRequestID] = @DonationRequestID
END
GO