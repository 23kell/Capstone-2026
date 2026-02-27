/*
<Summary>
Creator:            Ethan Thompson
Created:            02/26/2026
Summary:            Creates the DonationRequest and DonationRequestLine tables,
                    seeds sample data, and defines stored procedures for the
                    Create Donation Request feature.
Last Updated By:    Ethan Thompson
Last Updated:       02/26/2026
What Was Changed:   Initial Creation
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
        [StatusID]                  NVARCHAR(50)    NOT NULL,
        [PickupDeliveryDetailsID]   INT             NOT NULL,
        [RequestDate]               DATE            NOT NULL    DEFAULT GETDATE(),

        CONSTRAINT [pk_donationrequest_donationrequestid]
            PRIMARY KEY ([DonationRequestID] ASC),
        CONSTRAINT [fk_donationrequest_userid]
            FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
        -- NOTE: FK to Status and PickupDeliveryDetail intentionally omitted
        -- until those tables are added to the database by their respective owners.
    )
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
        [DonationRequestID]     INT             NOT NULL,
        [ItemID]                NVARCHAR(150)   NOT NULL,
        [Quantity]              INT             NOT NULL,
        [Perishable]            BIT             NOT NULL    DEFAULT 0,
        [StatusID]              NVARCHAR(50)    NOT NULL,

        CONSTRAINT [pk_donationrequestline_donationrequestid_itemid]
            PRIMARY KEY ([DonationRequestID] ASC, [ItemID] ASC),
        CONSTRAINT [fk_donationrequestline_donationrequestid]
            FOREIGN KEY ([DonationRequestID]) REFERENCES [dbo].[DonationRequest]([DonationRequestID])
        -- NOTE: FK to Item and Status intentionally omitted
        -- until those tables are confirmed present and stable.
    )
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
        ([UserID], [StatusID], [PickupDeliveryDetailsID], [RequestDate])
    VALUES
        ('11111111-1111-1111-1111-111111111111', 'Pending',  1, '2026-03-01'),
        ('22222222-2222-2222-2222-222222222222', 'Approved', 1, '2026-03-05')
END
GO

print '' print '*** inserting sample DonationRequestLine data (if empty) ***'
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[DonationRequestLine])
BEGIN
    INSERT INTO [dbo].[DonationRequestLine]
        ([DonationRequestID], [ItemID], [Quantity], [Perishable], [StatusID])
    VALUES
        (10000, 'Canned Beans',  3, 0, 'Pending'),
        (10000, 'Bread Loaf',    2, 1, 'Pending'),
        (10001, 'Winter Jacket', 1, 0, 'Approved')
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
Last Updated By:    Ethan Thompson
Last Updated:       02/26/2026
What Was Changed:   Initial Creation
<Summary>
*/
print '' print '*** creating sp_insert_donation_request ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_request]
(
    @UserID                  NVARCHAR(50),
    @StatusID                NVARCHAR(50),
    @PickupDeliveryDetailsID INT
)
AS
BEGIN
    INSERT INTO [dbo].[DonationRequest]
        ([UserID], [StatusID], [PickupDeliveryDetailsID], [RequestDate])
    VALUES
        (@UserID, @StatusID, @PickupDeliveryDetailsID, GETDATE())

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
Last Updated By:    Ethan Thompson
Last Updated:       02/26/2026
What Was Changed:   Initial Creation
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
        [StatusID],
        [PickupDeliveryDetailsID],
        [RequestDate]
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