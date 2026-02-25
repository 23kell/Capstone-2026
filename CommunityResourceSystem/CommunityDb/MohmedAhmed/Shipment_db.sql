/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			02/18/2026
Summary:			Create Update Activate Deactivate Shipments
Last Updated By:
Last Updated:
What Was Changed:	Initial Creation
<Summary>
*/

print '' print ' Using database communityDb '
GO
USE [communityDb]
GO

print '' print ' Beginning Mohmed Ahmed Shipments '
GO

/* ############################ CREATING TABLES ############################# */

print '' print '*** creating Shipment Table ***'
GO
CREATE TABLE [dbo].[Shipment](
	[ShipmentID]			[int]				IDENTITY(1000000,1)	NOT NULL,
	[UserID]				[nvarchar]	(50)	NOT NULL,
	[StreetAddress]			[nvarchar]	(150)	NOT NULL,
	[City]					[nvarchar]	(100)	NOT NULL,
	[State]					[nvarchar]	(50)	NOT NULL,
	[ZipCode]				[nvarchar]	(10)	NOT NULL,
	[Instructions]			[nvarchar]	(500),
	[IsActive]				[bit]				NOT NULL DEFAULT 1,
	[SendOutTime]			[datetime],
	[ReceivedTime]			[datetime],
	[Weight]				[decimal](9,2)		NOT NULL,
	[LastRecordedTemp]		[decimal](3,1),
	CONSTRAINT [pk_shipmentid] PRIMARY KEY ([ShipmentID] ASC),
	CONSTRAINT [fk_shipment_userid] FOREIGN KEY ([UserID]) 
		REFERENCES [dbo].[User]([UserID])
)
GO

/* ############################# INSERTING DATA ############################# */

print '' print '*** inserting sample Shipment records ***'
GO
INSERT INTO [dbo].[Shipment]
    ([UserID], [StreetAddress], [City], [State], [ZipCode],
     [Instructions], [IsActive], [SendOutTime], [ReceivedTime],
     [Weight], [LastRecordedTemp])
VALUES
    ('44444444-4444-4444-4444-444444444444',
     '123 Main Street', 'Des Moines', 'IA', '50309',
     'Leave at front desk.', 1,
     '2026-03-01 08:00:00', '2026-03-01 12:30:00',
     150.50, 38.5),

    ('44444444-4444-4444-4444-444444444444',
     '456 Oak Avenue', 'Cedar Rapids', 'IA', '52401',
     'Call upon arrival.', 1,
     '2026-03-02 09:15:00', '2026-03-02 13:45:00',
     89.75, 40.2),

    ('44444444-4444-4444-4444-444444444444',
     '789 Pine Road', 'Iowa City', 'IA', '52240',
     NULL, 1,
     '2026-03-03 07:30:00', '2026-03-03 11:10:00',
     200.00, 37.8),

    ('44444444-4444-4444-4444-444444444444',
     '321 Maple Drive', 'Ames', 'IA', '50010',
     'Back door delivery.', 0,
     '2026-03-04 10:00:00', NULL,
     120.25, 41.0),

    ('44444444-4444-4444-4444-444444444444',
     '654 Birch Lane', 'Davenport', 'IA', '52801',
     NULL, 1,
     '2026-03-05 06:45:00', '2026-03-05 10:15:00',
     175.80, NULL),

    ('44444444-4444-4444-4444-444444444444',
     '987 Cedar Street', 'Sioux City', 'IA', '51101',
     'Ring doorbell twice.', 0,
     '2026-03-06 11:20:00', '2026-03-06 15:00:00',
     95.60, 36.9),

    ('66666666-6666-6666-6666-666666666666',
     '159 Walnut Street', 'Waterloo', 'IA', '50701',
     NULL, 1,
     '2026-03-07 08:30:00', NULL,
     110.40, NULL),

    ('66666666-6666-6666-6666-666666666666',
     '753 Cherry Blvd', 'Council Bluffs', 'IA', '51501',
     'Deliver to warehouse dock.', 1,
     '2026-03-08 09:50:00', '2026-03-08 14:25:00',
     210.90, 35.7),

    ('11111111-1111-1111-1111-111111111111',
     '852 Spruce Court', 'Marshalltown', 'IA', '50158',
     NULL, 1,
     '2026-03-09 07:10:00', '2026-03-09 11:55:00',
     140.00, NULL),

    ('11111111-1111-1111-1111-111111111111',
     '951 Aspen Way', 'Ankeny', 'IA', '50021',
     'Leave with security.', 0,
     '2026-03-10 12:00:00', NULL,
     160.35, 39.9);
GO


/* ####################### CREATING STORED PROCEDURES ####################### */

print '' print '*** create procedure sp_insert_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_shipment]
	(
	@UserID				[nvarchar](50),
	@StreetAddress		[nvarchar]	(150),
	@City				[nvarchar]	(100),
	@State				[nvarchar]	(50),
	@ZipCode			[nvarchar]	(10),
	@Instructions		[nvarchar]	(500),
	@IsActive			[bit] = 1,
	@SendOutTime		[datetime],
	@ReceivedTime		[datetime],
	@Weight				[decimal](9,2),
	@LastRecordedTemp	[decimal](3,1)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Shipment]
		(
			[UserID],
			[StreetAddress],
			[City],
			[State],
			[ZipCode],
			[Instructions],
			[IsActive],
			[SendOutTime],
			[ReceivedTime],
			[Weight],
			[LastRecordedTemp]
        )

		VALUES
		(
			@UserID,
			@StreetAddress,
			@City,
			@State,
			@ZipCode,
			@Instructions,
			@IsActive,
			@SendOutTime,
			@ReceivedTime,
			@Weight,
			@LastRecordedTemp
        )

		SELECT SCOPE_IDENTITY()
	END
GO

print '' print '*** create procedure sp_update_shipment***'
GO
CREATE PROCEDURE [dbo].[sp_update_shipment]
(
	@StreetAddress			[nvarchar]	(150),
	@City					[nvarchar]	(100),
	@State					[nvarchar]	(50),
	@ZipCode				[nvarchar]	(10),
	@Instructions			[nvarchar]	(500),
	@IsActive				[bit],
	@SendOutTime			[datetime],
	@ReceivedTime			[datetime],
	@Weight					[decimal](9,2),
	@LastRecordedTemp		[decimal](3,1),

	@OldStreetAddress		[nvarchar]	(150),
	@OldCity				[nvarchar]	(100),
	@OldState				[nvarchar]	(50),
	@OldZipCode				[nvarchar]	(10),
	@OldInstructions		[nvarchar]	(500),
	@OldIsActive			[bit],
	@OldSendOutTime			[datetime],
	@OldReceivedTime		[datetime],
	@OldWeight				[decimal](9,2),
	@OldLastRecordedTemp	[decimal](3,1)
)
AS
BEGIN
	UPDATE	[dbo].[Shipment]
	SET		[StreetAddress] = @StreetAddress,
			[City] = @City,
			[State] = @State,
			[ZipCode] = @ZipCode,
			[Instructions] = @Instructions,
			[IsActive] = @IsActive,
			[SendOutTime] = @SendOutTime,
			[ReceivedTime] = @ReceivedTime,
			[Weight] = @Weight,
			[LastRecordedTemp] = @LastRecordedTemp
	WHERE	[StreetAddress] = @OldStreetAddress
	AND		[City] = @OldCity
	AND		[State] = @OldState
	AND		[ZipCode] = @OldZipCode
	AND		(([Instructions] IS NULL AND @OldInstructions IS NULL)
			 OR ([Instructions] = @OldInstructions))
	AND		[IsActive] = @OldIsActive
	AND		(([SendOutTime] IS NULL AND @OldSendOutTime IS NULL)
			 OR ([SendOutTime] = @OldSendOutTime))
	AND		(([ReceivedTime] IS NULL AND @OldReceivedTime IS NULL)
			 OR ([ReceivedTime] = @OldReceivedTime))
	AND		[Weight] = @OldWeight
	AND		(([LastRecordedTemp] IS NULL AND @OldLastRecordedTemp IS NULL)
			 OR ([LastRecordedTemp] = @OldLastRecordedTemp))

	RETURN @@ROWCOUNT
END
GO

print '' print '*** create procedure sp_select_all_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_shipment]
AS
BEGIN
	SELECT
		[Shipment].[ShipmentID],
		[Shipment].[UserID],
		[User].[FirstName],
		[User].[LastName],
		[Shipment].[StreetAddress],
		[Shipment].[City],
		[Shipment].[State],
		[Shipment].[ZipCode],
		[Shipment].[Instructions],
		[Shipment].[IsActive],
		[Shipment].[SendOutTime],
		[Shipment].[ReceivedTime],
		[Shipment].[Weight],
		[Shipment].[LastRecordedTemp]
	FROM [dbo].[Shipment]
	INNER JOIN [dbo].[User]
		ON [Shipment].[UserID] = [User].[UserID]
	ORDER BY [Shipment].[SendOutTime]
END
GO

print '' print '*** create procedure sp_select_active_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_select_active_shipment]
	(
		@IsActive		[bit]
	)
AS
BEGIN
	SELECT
		[Shipment].[ShipmentID],
		[Shipment].[UserID],
		[User].[FirstName],
		[User].[LastName],
		[Shipment].[StreetAddress],
		[Shipment].[City],
		[Shipment].[State],
		[Shipment].[ZipCode],
		[Shipment].[Instructions],
		[Shipment].[IsActive],
		[Shipment].[SendOutTime],
		[Shipment].[ReceivedTime],
		[Shipment].[Weight],
		[Shipment].[LastRecordedTemp]
	FROM [dbo].[Shipment]
	INNER JOIN [dbo].[User]
		ON [Shipment].[UserID] = [User].[UserID]
	WHERE [Shipment].[IsActive] = @IsActive
	ORDER BY [Shipment].[SendOutTime]
END
GO
print '' print '*** create procedure sp_deactivate_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_shipment]
	(
		@ShipmentID [int]
	)
AS
	BEGIN
		UPDATE	[dbo].[Shipment]
		SET		[IsActive] = 0
		WHERE	[ShipmentID] = @ShipmentID

		RETURN @@ROWCOUNT
	END
GO

print '' print '*** create procedure sp_activate_shipment ***'
GO
CREATE PROCEDURE [dbo].[sp_activate_shipment]
	(
		@ShipmentID [int]
	)
AS
	BEGIN
		UPDATE	[dbo].[Shipment]
		SET		[IsActive] = 1
		WHERE	[ShipmentID] = @ShipmentID

		RETURN @@ROWCOUNT
	END
GO

print '' print ' Ending Mohmed Ahmed Shipments '
GO