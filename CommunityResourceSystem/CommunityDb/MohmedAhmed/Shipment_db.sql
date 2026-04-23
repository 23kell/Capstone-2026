/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Create Update Activate Deactivate Shipments
Last Updated By: 	Cameron Bredberg
Last Updated: 		04/22/2026
What Was Changed: 	Added summaries to each table and stored procedure.
<Summary>
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Mohmed Ahmed Shipments ***'
GO

/* ############################ CREATING TABLES ############################# */

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Create status table
<Summary>
*/
print '' print '*** Creating Status table ***'
GO

CREATE TABLE [dbo].[Status] (
    [StatusID]    NVARCHAR(50)   NOT NULL,
    [Description] NVARCHAR(255)  NULL,
    CONSTRAINT [pk_status] PRIMARY KEY ([StatusID] ASC)
);
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Create PickUpDelivery table
<Summary>
*/
print '' print '*** Creating PickupDeliveryDetail table ***'
GO

CREATE TABLE [dbo].[PickupDeliveryDetail] (
    [PickupDeliveryDetailID] INT IDENTITY(10000,1) NOT NULL,
    [UserID]                 NVARCHAR(50)          NOT NULL,
    [StatusID]               NVARCHAR(50)          NOT NULL DEFAULT 'Pending',
    [StreetAddress]          NVARCHAR(150)         NOT NULL,
    [City]                   NVARCHAR(100)         NOT NULL,
    [State]                  NVARCHAR(50)          NOT NULL,
    [ZipCode]                NVARCHAR(10)          NOT NULL,
    [SpecialInstruction]     NVARCHAR(500)         NOT NULL DEFAULT '',

    CONSTRAINT [pk_pickupdeliverydetail] PRIMARY KEY ([PickupDeliveryDetailID] ASC),
    CONSTRAINT [fk_pickupdeliverydetail_user] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User] ([UserID]),
    CONSTRAINT [fk_pickupdeliverydetail_status] FOREIGN KEY ([StatusID])
        REFERENCES [dbo].[Status] ([StatusID])
);
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Create shipper table to track who is shipping the item
<Summary>
*/
print '' print '*** Creating Shipper Table ***'
GO
CREATE TABLE [dbo].[Shipper] (
	[ShipperID]      INT           IDENTITY(1,1) NOT NULL,
	[ShipperName]    NVARCHAR(50) NOT NULL,
	[Description]    NVARCHAR(255),
	[IsActive]       BIT           NOT NULL DEFAULT 1,
	CONSTRAINT [pk_shipperid] PRIMARY KEY ([ShipperID] ASC)
);
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Create shipment table that tracks the actual shipment
<Summary>
*/
print '' print '*** Creating Shipment Table ***'
GO
CREATE TABLE [dbo].[Shipment] (
	[ShipmentID]       INT           IDENTITY(1000000,1) NOT NULL,
	[UserID]           NVARCHAR(50)  NOT NULL,
	[DonationRequestID]INT           NOT NULL,
	[ShipperID]        INT,
	[Instructions]     NVARCHAR(500),
	[IsActive]         BIT           NOT NULL DEFAULT 1,
	[SendOutTime]      DATETIME,
	[ReceivedTime]     DATETIME,
	[LastRecordedTemp] DECIMAL(3,1),
	CONSTRAINT [pk_shipmentid] PRIMARY KEY ([ShipmentID] ASC),
	CONSTRAINT [fk_shipment_userid] FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User]([UserID]),
	CONSTRAINT [fk_shipment_shipperid] FOREIGN KEY ([ShipperID])
		REFERENCES [dbo].[Shipper]([ShipperID]),
);
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Create ShipmentLineItem table
<Summary>
*/
print '' print '*** Creating ShipmentLineItem Table ***'
GO
CREATE TABLE [dbo].[ShipmentLineItem] (
	[LineItemID]  INT           IDENTITY(1,1) NOT NULL,
	[ShipmentID]  INT           NOT NULL,
	[Quantity]    INT           NOT NULL,
	[Description] NVARCHAR(255),
	CONSTRAINT [pk_lineitemid] PRIMARY KEY ([LineItemID] ASC),
	CONSTRAINT [fk_lineitem_shipmentid] FOREIGN KEY ([ShipmentID])
		REFERENCES [dbo].[Shipment]([ShipmentID])
);
GO

/* ############################# INSERTING DATA ############################# */

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Inserts status test data
<Summary>
*/
print '' print '*** Inserting Status values ***'
GO
INSERT INTO [dbo].[Status] ([StatusID], [Description])
VALUES
    ('Pending', 'Request is pending review'),
    ('Approved', 'Request has been approved'),
    ('InProgress', 'Request is in progress'),
    ('Completed', 'Request has been completed'),
    ('Cancelled', 'Request was cancelled'),
    ('Delivered', 'Shipment delivered'),
    ('InTransit', 'Shipment in transit'),
    ('Expired', 'Request has expired');
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Inserts additional user recored to mock people requesting items
<Summary>
*/
print '' print '*** Inserting additional User records (Requesters)***'
GO
INSERT INTO [dbo].[User] ([UserID], [Email], [GivenName], [FamilyName], 
[PhoneNumber], [ZipCode], [StreetAddress])
VALUES
    ('eeeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', 'Robert.C@CommunityResource.com', 
	'Robert', 'Clark', '5155551007', '50311', '707 Grand Ave'),
    ('88888888-8888-8888-8888-888888888888', 'Lisa.M@CommunityResource.com', 
	'Lisa', 'Martinez', '3195551008', '52404', '808 1st Ave'),
    ('99999999-9999-9999-9999-999999999999', 'James.T@CommunityResource.com', 
	'James', 'Taylor', '5635551009', '52803', '909 Locust St'),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'Patricia.L@CommunityResource.com',
	'Patricia', 'Lewis', '7125551010', '51104', '1010 Hamilton Blvd'),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'Charles.H@CommunityResource.com', 
	'Charles', 'Harris', '5155551011', '50312', '1111 Walnut St'),
	('cccccccc-cccc-cccc-cccc-cccccccccccc', 'Angela.W@CommunityResource.com',
	'Angela','Walker','6415551012','50010','1200 Main St'),
	('dddddddd-dddd-dddd-dddd-dddddddddddd', 'Brian.S@CommunityResource.com',
     'Brian','Scott','3195551013','52240','450 Oak Ave');
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Inserts pickupdelivery test data
<Summary>
*/
print '' print '*** Inserting PickupDeliveryDetail records ***'
GO
INSERT INTO [dbo].[PickupDeliveryDetail] ([UserID], [StatusID], [StreetAddress],
 [City], [State], [ZipCode], [SpecialInstruction])
VALUES
    ('eeeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', 'Pending', '707 Grand Ave', 
	'Des Moines', 'IA', '50311', 'Ring doorbell'),
    ('88888888-8888-8888-8888-888888888888', 'Approved', '808 1st Ave', 
	'Cedar Rapids', 'IA', '52404', 'Leave at back door'),
    ('99999999-9999-9999-9999-999999999999', 'Completed', '909 Locust St', 
	'Davenport', 'IA', '52803', 'Call when arriving'),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'Pending', '1010 Hamilton Blvd', 
	'Sioux City', 'IA', '51104', 'Gate code 1234'),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'InProgress', '1111 Walnut St', 
	'Des Moines', 'IA', '50312', 'Apartment 3B'),
	('cccccccc-cccc-cccc-cccc-cccccccccccc','Pending','1200 Main St',
     'Ames','IA','50010','Call before arrival'),
	('dddddddd-dddd-dddd-dddd-dddddddddddd','Approved','450 Oak Ave',
     'Iowa City','IA','52240','Leave at front desk');
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Inserts shipper test data
<Summary>
*/
print '' print '*** Inserting Shipper records ***'
GO
INSERT INTO [dbo].[Shipper] ([ShipperName], [Description], [IsActive])
VALUES
    ('FedEx', 'Fast shipping', 1),
    ('UPS', 'Worldwide logistics', 1),
    ('DHL', 'International express', 1),
    ('Volunteer Network', 'Local volunteer delivery', 1),
    ('Quick Transport', 'Regional courier', 1);
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Inserts shipment test data
<Summary>
*/
print '' print '*** Inserting Shipment records ***'
GO
INSERT INTO [dbo].[Shipment] ([UserID], [DonationRequestID], [ShipperID], 
[Instructions], [IsActive], [SendOutTime], [ReceivedTime], [LastRecordedTemp])
VALUES
    ('eeeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', 10000, 1, 
	'Fragile items - handle with care', 1, '2026-03-02 08:00:00',
	'2026-03-02 12:30:00', 20.5),
    ('88888888-8888-8888-8888-888888888888', 10001, 2, 
	'Leave with reception', 1, '2026-03-03 09:15:00', 
	'2026-03-03 11:45:00', NULL),
    ('99999999-9999-9999-9999-999999999999', 10002, 3, 
	'Perishable - keep refrigerated', 1, '2026-03-04 07:30:00',
	NULL, 4.0),
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 10003, 4, 
	'Volunteer pickup', 1, '2026-03-05 14:00:00', 
	'2026-03-05 16:20:00', 18.0),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 10004, 5, 
	'Deliver to back entrance', 1, '2026-03-06 10:00:00', 
	'2026-03-06 13:15:00', 22.3),
    ('eeeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', 10005, 1, 
	'Electronic equipment', 1, '2026-03-07 11:00:00', 
	'2026-03-07 14:45:00', 21.0),
    ('88888888-8888-8888-8888-888888888888', 10006, 2, 
	'Clothing donation', 1, '2026-03-08 09:00:00',
	NULL, NULL);
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Inserts shipmentlineitem test data
<Summary>
*/
print '' print '*** Inserting ShipmentLineItem records ***'
GO
INSERT INTO [dbo].[ShipmentLineItem] ([ShipmentID], [Quantity], [Description])
VALUES
    (1000000, 10, 'Canned vegetables'),
    (1000000, 5, 'Rice bags'),
    (1000001, 8, 'Milk cartons'),
    (1000002, 3, 'Insulin pens'),
    (1000002, 2, 'Ice packs'),
    (1000003, 1, 'Sofa'),
    (1000004, 2, 'Laptops'),
    (1000005, 20, 'T-shirts'),
    (1000006, 15, 'Winter coats'),
    (1000006, 10, 'Jeans');
GO

/* ####################### CREATING STORED PROCEDURES ####################### */

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Creates stored procedure to insert a new shipment
<Summary>
*/
print '' print '*** creating procedure sp_insert_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_shipment]
	(
	@UserID            [nvarchar](50),
	@DonationRequestID [int],
	@ShipperID         [int],
	@Instructions      [nvarchar](500),
	@IsActive          [bit],
	@SendOutTime       [datetime],
	@ReceivedTime      [datetime],
	@LastRecordedTemp  [decimal](3,1)
	)
AS
BEGIN
	INSERT INTO [dbo].[Shipment]
	(
		[UserID],
		[DonationRequestID],
		[ShipperID],
		[Instructions],
		[IsActive],
		[SendOutTime],
		[ReceivedTime],
		[LastRecordedTemp]
	)
	VALUES
	(
		@UserID,
		@DonationRequestID,
		@ShipperID,
		@Instructions,
		@IsActive,
		@SendOutTime,
		@ReceivedTime,
		@LastRecordedTemp
	)

	SELECT SCOPE_IDENTITY()
END
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Creates stored procedure to update an existing shipment
<Summary>
*/
print '' print '*** creating procedure sp_update_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_update_shipment]
	(
		-- new values
		@UserID                [nvarchar](50),
		@DonationRequestID     [int],
		@ShipperID             [int],
		@Instructions          [nvarchar](500),
		@IsActive              [bit],
		@SendOutTime           [datetime],
		@ReceivedTime          [datetime],
		@LastRecordedTemp      [decimal](3,1),

		-- old values
		@OldUserID             [nvarchar](50),
		@OldDonationRequestID  [int],
		@OldShipperID          [int],
		@OldInstructions       [nvarchar](500),
		@OldIsActive           [bit],
		@OldSendOutTime        [datetime],
		@OldReceivedTime       [datetime],
		@OldLastRecordedTemp   [decimal](3,1)
	)
AS
BEGIN
	UPDATE [dbo].[Shipment]
	SET
		[UserID] = @UserID,
		[DonationRequestID] = @DonationRequestID,
		[ShipperID] = @ShipperID,
		[Instructions] = @Instructions,
		[IsActive] = @IsActive,
		[SendOutTime] = @SendOutTime,
		[ReceivedTime] = @ReceivedTime,
		[LastRecordedTemp] = @LastRecordedTemp
	WHERE
		[UserID] = @OldUserID
		AND [DonationRequestID] = @OldDonationRequestID
		AND (([ShipperID] IS NULL AND @OldShipperID IS NULL) 
			OR ([ShipperID] = @OldShipperID))
		AND (([Instructions] IS NULL AND @OldInstructions IS NULL) 
			OR ([Instructions] = @OldInstructions))
		AND [IsActive] = @OldIsActive
		AND (([SendOutTime] IS NULL AND @OldSendOutTime IS NULL) 
			OR ([SendOutTime] = @OldSendOutTime))
		AND (([ReceivedTime] IS NULL AND @OldReceivedTime IS NULL) 
			OR ([ReceivedTime] = @OldReceivedTime))
		AND (([LastRecordedTemp] IS NULL AND @OldLastRecordedTemp IS NULL) 
			OR ([LastRecordedTemp] = @OldLastRecordedTemp))

	RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator: 	Mohmed Ahmed
Created:	02/18/2026
Summary:	Creates stored procedure to return all shipments 
			Joins on Shipper table, requester table, and  User table
<Summary>
*/
print '' print '*** creating procedure sp_select_all_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_shipment]
AS
BEGIN
	SELECT
		[Shipment].[ShipmentID],
		[Shipment].[UserID] AS [ShipmentUserID], -- User who created the shipment
		[Requester].[GivenName] + ' ' + [Requester].[FamilyName] AS [RequesterFullName],
		[Shipment].[DonationRequestID],
		[DonationRequest].[StreetAddress] AS [RequestStreetAddress],
		[DonationRequest].[City] AS [RequestCity],
		[DonationRequest].[State] AS [RequestState],
		[DonationRequest].[ZipCode] AS [RequestZipCode],
		[Shipment].[ShipperID],
		[Shipper].[ShipperName],
		[Shipment].[Instructions],
		[Shipment].[IsActive],
		[Shipment].[SendOutTime],
		[Shipment].[ReceivedTime],
		[Shipment].[LastRecordedTemp]
	FROM [dbo].[Shipment]
	LEFT JOIN [dbo].[DonationRequest]
		ON [Shipment].[DonationRequestID] = [DonationRequest].[DonationRequestID]
	LEFT JOIN [dbo].[User] AS [Requester]
		ON [DonationRequest].[UserID] = [Requester].[UserID]
	LEFT JOIN [dbo].[Shipper]
		ON [Shipment].[ShipperID] = [Shipper].[ShipperID]
	ORDER BY [Shipment].[SendOutTime] DESC, [Shipment].[ShipmentID] DESC
END
GO

/*
<Summary>
Creator: 	Mohmed Ahmed
Created:	02/18/2026
Summary:	Creates stored procedure to return all active shipments 
			Joins on Shipper table, requester table, and  User table
<Summary>
*/
print '' print '*** creating procedure sp_select_active_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_select_active_shipment]
	(
	@IsActive [bit]
	)
AS
BEGIN
	SELECT
		[Shipment].[ShipmentID],
		[Shipment].[UserID] AS [ShipmentUserID],
		[Requester].[GivenName] + ' ' + [Requester].[FamilyName] AS [RequesterFullName],
		[Shipment].[DonationRequestID],
		[DonationRequest].[StreetAddress] AS [RequestStreetAddress],
		[DonationRequest].[City] AS [RequestCity],
		[DonationRequest].[State] AS [RequestState],
		[DonationRequest].[ZipCode] AS [RequestZipCode],
		[Shipment].[ShipperID],
		[Shipper].[ShipperName],
		[Shipment].[Instructions],
		[Shipment].[IsActive],
		[Shipment].[SendOutTime],
		[Shipment].[ReceivedTime],
		[Shipment].[LastRecordedTemp]
	FROM [dbo].[Shipment]
	LEFT JOIN [dbo].[DonationRequest]
		ON [Shipment].[DonationRequestID] = [DonationRequest].[DonationRequestID]
	LEFT JOIN [dbo].[User] AS [Requester]
		ON [DonationRequest].[UserID] = [Requester].[UserID]
	LEFT JOIN [dbo].[Shipper]
		ON [Shipment].[ShipperID] = [Shipper].[ShipperID]
	WHERE [Shipment].[IsActive] = @IsActive
	ORDER BY [Shipment].[SendOutTime] DESC, [Shipment].[ShipmentID] DESC
END
GO

/*
<Summary>
Creator: 	Mohmed Ahmed
Created:	02/18/2026
Summary:	Creates stored procedure to deactivate a shipment
<Summary>
*/
print '' print '*** creating procedure sp_deactivate_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_shipment]
	(
	@ShipmentID [int]
	)
AS
BEGIN
	UPDATE [dbo].[Shipment]
	SET [IsActive] = 0
	WHERE [ShipmentID] = @ShipmentID

	RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator: 	Mohmed Ahmed
Created:	02/18/2026
Summary:	Creates stored procedure to activate a shipment
<Summary>
*/
print '' print '*** creating procedure sp_activate_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_activate_shipment]
	(
	@ShipmentID [int]
	)
AS
BEGIN
	UPDATE [dbo].[Shipment]
	SET [IsActive] = 1
	WHERE [ShipmentID] = @ShipmentID

	RETURN @@ROWCOUNT
END
GO


/*
<Summary>
Creator: 	Mohmed Ahmed
Created:	02/18/2026
Summary:	Creates stored procedure to return all shippers 
			(those deliveirng the items to requester)
<Summary>
*/
print '' print '*** creating procedure sp_select_all_shippers ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_shippers]
AS
BEGIN
    SELECT
        [ShipperID],
        [ShipperName],
        [Description],
        [IsActive]
    FROM [dbo].[Shipper]
    ORDER BY [ShipperName]
END
GO

/*
<Summary>
Creator: 	Mohmed Ahmed
Created:	02/18/2026
Summary:	Creates stored procedure to return all donation requests
<Summary>
*/
print '' print '*** creating procedure sp_select_all_DonationRequests ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_DonationRequests]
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
    ORDER BY [RequestDate] DESC
END
GO

print '' print '*** Ending Mohmed Ahmed Shipments ***'
GO




