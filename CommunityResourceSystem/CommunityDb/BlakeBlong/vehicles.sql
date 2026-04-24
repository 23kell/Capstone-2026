print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Beginning Blake Blong ***'
GO

print '' print '*** creating table Vehicle'
GO
CREATE TABLE [dbo].[Vehicle] (
	[VehicleID]				[int] IDENTITY(100000, 1) 	NOT NULL,
	[UserID]				[nvarchar](50)				NOT NULL,
	[Make] 					[nvarchar](50)				NOT NULL,
	[Model]					[nvarchar](100)				NOT NULL,
	[ModelYear]				[int]						NOT NULL,
	[MaxCapacity]			[int]						NOT NULL,
	[Accessible]			[bit]						NOT NULL DEFAULT 0,
	[Active]				[bit]						NOT NULL DEFAULT 1,
	
	CONSTRAINT [pk_VehicleID] PRIMARY KEY([VehicleID] ASC), 
	
	CONSTRAINT [fk_vehicle_user_userid] 
		FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User]([UserID])
)
GO

-- Test Data 
print '' print '*** inserting sample Vehicle records'
GO
INSERT INTO [dbo].[Vehicle] 
		([UserID], [Make], [Model], [ModelYear], [MaxCapacity], [Accessible], [Active])
	VALUES
		('11111111-1111-1111-1111-111111111111', 'Volvo', 'S60', 2012, 5, 0, 1), 
		('11111111-1111-1111-1111-111111111111', 'Subaru', 'Forester', 2018, 6, 1, 1),
		('11111111-1111-1111-1111-111111111111', 'Lucid', 'Air', 2018, 6, 1, 1),
		('11111111-1111-1111-1111-111111111111', 'Toyota', 'Carolla', 1997, 4, 0, 0),
		('22222222-2222-2222-2222-222222222222', 'Toyota', 'camry', 2015, 6, 1, 1),
		('22222222-2222-2222-2222-222222222222', 'BMW', '330i', 2013, 6, 1, 1),
		('22222222-2222-2222-2222-222222222222', 'Ford', 'F-150', 2019, 6, 1, 1)
GO

print '' print '*** creating procedure sp_insert_vehicle'
GO
CREATE PROCEDURE [dbo].[sp_insert_vehicle]
	(
		@UserID			[nvarchar](50),
		@Make 			[nvarchar](50),	
		@Model			[nvarchar](100),
		@ModelYear		[int],			
		@MaxCapacity	[int],			
		@Accessible		[bit]		
	)
AS
	BEGIN
		INSERT INTO [dbo].[Vehicle] 
			([UserID], 
			[Make], [Model], 
			[ModelYear], 
			[MaxCapacity], 
			[Accessible])
		VALUES (
			@UserID,		
			@Make, 		
			@Model,		
			@ModelYear,	
			@MaxCapacity,
			@Accessible
		);
	END
GO




print '' print '*** creating procedure sp_update_vehicle'
GO

CREATE PROCEDURE [dbo].[sp_update_vehicle]
(
    @VehicleID     INT,
    @UserID        NVARCHAR(50),
    @Make          NVARCHAR(50),    
    @Model         NVARCHAR(100),
    @ModelYear     INT,            
    @MaxCapacity   INT,            
    @Accessible    BIT,
    @Active        BIT
)
AS
	BEGIN

		UPDATE dbo.Vehicle
		SET
			Make        = @Make,
			Model       = @Model,
			ModelYear   = @ModelYear,
			MaxCapacity = @MaxCapacity,
			Accessible  = @Accessible,
			Active      = @Active
		WHERE
			VehicleID = @VehicleID
			AND UserID = @UserID;
	END
GO



print '' print '*** creating procedure sp_deactivate_vehicle'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_vehicle]
	(
		@VehicleID			[int],
		@UserID				[nvarchar](50)
	)
AS
BEGIN
	UPDATE		[dbo].[Vehicle]
	SET			[Active] = 0
	WHERE		[VehicleID] = @VehicleID AND
				[UserID] = @UserID
END
GO

print '' print '*** creating procedure sp_activate_vehicle'
GO
CREATE PROCEDURE [dbo].[sp_activate_vehicle]
	(
		@VehicleID			[int],
		@UserID				[nvarchar](50)
	)
AS
BEGIN
	UPDATE		[dbo].[Vehicle]
	SET			[Active] = 1
	WHERE		[VehicleID] = @VehicleID AND
				[UserID] = @UserID
END
GO

print '' print '*** creating procedure sp_select_active_vehicles_for_user'
GO

GO
CREATE PROCEDURE [dbo].[sp_select_active_vehicles_for_user]
	(
		@UserID 	[nvarchar](50)
	)
AS
	BEGIN
		SELECT 	[UserID], [VehicleID], [Make], [Model], [ModelYear], 
		[MaxCapacity], [Accessible], [Active]
		FROM 	[Vehicle]
		WHERE	[UserID] = @UserID AND
				[Active] = 1
	END
GO

print '' print '*** creating procedure sp_select_inactive_vehicles_for_user'
GO
CREATE PROCEDURE [dbo].[sp_select_inactive_vehicles_for_user]
	(
		@UserID 	[nvarchar](50)
	)
AS
	BEGIN
		SELECT 	[UserID], [VehicleID], [Make], [Model], [ModelYear], 
		[MaxCapacity], [Accessible], [Active]
		FROM 	[Vehicle]
		WHERE	[UserID] = @UserID AND
				[Active] = 0
	END
GO

print '' print '*** creating procedure sp_select_vehicle_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_vehicle_by_id]
	(
		@VehicleID 	[int]
	)
AS
	BEGIN
		SELECT 	[UserID], [VehicleID], [Make], [Model], [ModelYear], 
		[MaxCapacity], [Accessible], [Active]
		FROM 	[Vehicle]
		WHERE	[VehicleID] = @VehicleID
	END
GO
