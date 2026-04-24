/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Creates stored procedures to handle donation requests
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summaries
</summary>
*/

print '' print '*** using communityDb'
GO
USE [communityDb]
GO
print '' print '*** Beginning Cooper Wilson '
GO

print '' print '*** Creating Status table ***'
GO

/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Creates table for statuses
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
IF OBJECT_ID('[dbo].[Status]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Status] (
        [StatusID]    NVARCHAR(50)   NOT NULL,
        [Description] NVARCHAR(255)  NULL,
        CONSTRAINT [pk_status] PRIMARY KEY ([StatusID] ASC)
    );
END
GO

/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Creates table for Pickup/delivery details
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** Creating PickupDeliveryDetail table ***'
GO

CREATE TABLE [dbo].[PickupDeliveryDetail] (
    [PickupDeliveryDetailID] INT IDENTITY(10000,1) NOT NULL,
    [UserID]                 NVARCHAR(50)          NOT NULL,
    [StatusID]               NVARCHAR(50)          NOT NULL
        CONSTRAINT [df_pickupdeliverydetail_status] DEFAULT 'Pending',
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
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Creates table for requests for donations
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** Creating DonationRequest table ***'
GO

CREATE TABLE [dbo].[DonationRequest] (
    [DonationRequestID]       INT IDENTITY(10000,1)    NOT NULL,
    [UserID]                  NVARCHAR(50)             NOT NULL,
    [StreetAddress]           NVARCHAR(150)            NOT NULL,
    [City]                    NVARCHAR(100)            NOT NULL,
    [State]                   NVARCHAR(50)             NOT NULL,
    [ZipCode]                 NVARCHAR(10)             NOT NULL,
    [StatusID]                NVARCHAR(50)             NOT NULL DEFAULT 'Pending',
    [PickupDeliveryDetailsID]  INT                      NOT NULL,
    [RequestDate]             DATE                	   NOT NULL DEFAULT GETDATE(),
    [IsActive]                BIT                      NOT NULL DEFAULT 1,
    CONSTRAINT [pk_donationrequest] PRIMARY KEY ([DonationRequestID] ASC),
    CONSTRAINT [fk_donationrequest_user] FOREIGN KEY ([UserID]) 
        REFERENCES [dbo].[User] ([UserID]),
    CONSTRAINT [fk_donationrequest_status] FOREIGN KEY ([StatusID]) 
        REFERENCES [dbo].[Status] ([StatusID]),
	CONSTRAINT [fk_donationrequest_pickupdelivery] FOREIGN KEY ([PickupDeliveryDetailsID])
		REFERENCES [dbo].[PickupDeliveryDetail]([PickupDeliveryDetailID])
);
GO

/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Creates table for line items in the donation request table
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** Creating DonationRequestLine table ***';
GO

CREATE TABLE [dbo].[DonationRequestLine] (
    [DonationRequestLineID] INT IDENTITY(10000,1)        NOT NULL,
	[DonationRequestID]     INT                          NOT NULL,
    [ItemID]        		NVARCHAR(150)                NOT NULL,
    [Quantity]      		INT                          NOT NULL,
    [Perishable]    		BIT                          NOT NULL DEFAULT 0,
    [StatusID]      		NVARCHAR(50)                 NOT NULL DEFAULT 'Pending',
    CONSTRAINT [pk_donationrequestline] PRIMARY KEY ([DonationRequestLineID] ASC),
    CONSTRAINT [fk_donationrequestline_status] FOREIGN KEY ([StatusID]) 
        REFERENCES [dbo].[Status] ([StatusID]),
    CONSTRAINT [fk_donationrequestline_donationrequest] FOREIGN KEY ([DonationRequestID]) 
        REFERENCES [dbo].[DonationRequest] ([DonationRequestID])
);
GO



/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Inserts test data for the status table
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** Inserting Status values ***'
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'Pending')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('Pending', 'Request is pending review');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'Approved')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('Approved', 'Request has been approved');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'InProgress')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('InProgress', 'Request is in progress');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'Completed')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('Completed', 'Request has been completed');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'Cancelled')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('Cancelled', 'Request was cancelled');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'Delivered')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('Delivered', 'Shipment delivered');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'InTransit')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('InTransit', 'Shipment in transit');
IF NOT EXISTS (SELECT 1 FROM [dbo].[Status] WHERE [StatusID] = 'Expired')
    INSERT INTO [dbo].[Status] ([StatusID], [Description]) VALUES ('Expired', 'Request has expired');


/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Inserts test data in the user tabls for requesters
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** Inserting additional User records (Requesters)***'
GO
INSERT INTO [dbo].[User] ([UserID], [Email], [GivenName], [FamilyName], 
[PhoneNumber], [ZipCode], [StreetAddress])
VALUES
    ('77777777-7777-7777-7777-777777777777', 'Robert.C@CommunityResource.com', 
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
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Inserts test data for the pickup/delivery details table
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** Inserting PickupDeliveryDetail records ***'
GO
INSERT INTO [dbo].[PickupDeliveryDetail] ([UserID], [StatusID], [StreetAddress],
 [City], [State], [ZipCode], [SpecialInstruction])
VALUES
    ('77777777-7777-7777-7777-777777777777', 'Pending', '707 Grand Ave', 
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
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Inserts sample data in the donation request table
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** inserting sample DonationRequest data ***'
GO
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


/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Inserts sample data in teh donation request line items table
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added summary
</summary>
*/
print '' print '*** inserting sample DonationRequestLine records ***'
GO
INSERT INTO [dbo].[DonationRequestLine]
(
	[DonationRequestID],  
	[ItemID],             
	[Quantity],           
	[Perishable],         
	[StatusID]
)
VALUES
(10000, 'Dell Laptop', 1, 0, 'Pending'),
(10001, 'HP Laptop', 1, 0, 'Completed'),
(10002, 'Mug', 4, 0, 'Pending'),
(10003, 'Plastic Cup', 15, 0, 'Pending'),
(10004, 'Mug', 3, 0, 'Completed'),
(10005, 'Dell Laptop', 1, 0, 'Cancelled'),
(10006, 'Mug', 2, 0, 'Pending'),
(10000, 'Plastic Cup', 8, 0, 'Pending')

print '' print '*** End Cooper Wilson'
GO


