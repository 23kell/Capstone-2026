print '' print '*** using communityDb ***'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Creation for sp_insert_item_location
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-03
What Was Changed:	Removed IsFull parameter
<Summary>
*/
print '' print '*** creating sp_insert_item_location ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_item_location]
	(
		@ItemLocationTypeID		[nvarchar](150),
		@StorageSize			[decimal](9,2),
		@MaxWeight				[decimal](9,2)
	)
AS
	BEGIN
		INSERT INTO [dbo].[ItemLocation]
			([ItemLocationTypeID],[StorageSize],[MaxWeight])
		VALUES
			(@ItemLocationTypeID,@StorageSize,@MaxWeight)
		RETURN SCOPE_IDENTITY();
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Creation for sp_select_item_location_types
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating sp_select_item_location_types ***'
GO
CREATE PROCEDURE [dbo].[sp_select_item_location_types]
AS
	BEGIN
		SELECT	[ItemLocationTypeID],[Description]
		FROM	[ItemLocationType]
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Creation for sp_insert_perishable_location
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-03
What Was Changed:	Removed IsFull parameter
<Summary>
*/
print '' print '*** creating sp_insert_perishable_location ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_perishable_location]
	(
		@PerishableLocationTypeID[nvarchar](100),
		@StorageSize			[decimal](9,2),
		@MaxWeight				[decimal](9,2)
	)
AS
	BEGIN
		INSERT INTO [dbo].[PerishableLocation]
			([PerishableLocationTypeID],[StorageSize],[MaxWeight])
		VALUES
			(@PerishableLocationTypeID,@StorageSize,@MaxWeight)
		RETURN SCOPE_IDENTITY();
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Creation for sp_select_perishable_location_types
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating sp_select_perishable_location_types ***'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_location_types]
AS
	BEGIN
		SELECT	[PerishableLocationTypeID],[Description]
		FROM	[PerishableLocationType]
	END
GO

/*
<Summary>
Creator: 			Hunter Jordan
Created:			2026-02-02
Summary:			Creation for sp_update_item_location
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-03
What Was Changed:	Added Active parameter		
</Summary>
*/
print '' print '*** creating sp_update_item_location ***'
GO
CREATE PROCEDURE [dbo].[sp_update_item_location]
(
	@ItemLocationID				[int],			
	@ItemLocationTypeID			[nvarchar](150),	
	@IsFull						[bit],		
	@StorageSize				[decimal](9,2),	
	@MaxWeight					[decimal](9,2),
	@Active						[bit]
)
AS
	BEGIN
		UPDATE 	[dbo].[ItemLocation]
		SET 	[ItemLocationTypeID] = @ItemLocationTypeID,
				[IsFull] = @IsFull,
				[StorageSize] = @StorageSize,
				[MaxWeight] = @MaxWeight,
				[Active] = @Active
		WHERE 	[ItemLocationID] = @ItemLocationID
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: 			Hunter Jordan
Created:			2026-02-02
Summary:			Creation for sp_update_perishable_location
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-03
What Was Changed:	Added Active parameter	
</Summary>
*/
print '' print '*** creating sp_update_perishable_location ***'
GO
CREATE PROCEDURE [dbo].[sp_update_perishable_location]
(
	@PerishableLocationID		[int],			
	@PerishableLocationTypeID	[nvarchar](150),	
	@IsFull						[bit],		
	@StorageSize				[decimal](9,2),	
	@MaxWeight					[decimal](9,2),
	@Active						[bit]
)
AS
	BEGIN
		UPDATE 	[dbo].[PerishableLocation]
		SET 	[PerishableLocationTypeID] = @PerishableLocationTypeID,
				[IsFull] = @IsFull,
				[StorageSize] = @StorageSize,
				[MaxWeight] = @MaxWeight,
				[Active] = @Active
		WHERE 	[PerishableLocationID] = @PerishableLocationID
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-03
Summary:			Deactivates a PerishableLocation record
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-03
What Was Changed:	Initial Creation	
</Summary>
*/
print '' print '*** creating sp_deactivate_perishable_location ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_perishable_location]
(
	@PerishableLocationID		[int]
)
AS
	BEGIN
		UPDATE 	[PerishableLocation]
		SET		[Active] = 0
		WHERE	[PerishableLocationID] = @PerishableLocationID
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-03
Summary:			Deactivates a ItemLocation record
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-03
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_deactivate_item_location ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_item_location]
(
	@ItemLocationID		[int]
)
AS
	BEGIN
		UPDATE 	[ItemLocation]
		SET		[Active] = 0
		WHERE	[ItemLocationID] = @ItemLocationID
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Selects all records of ItemLocations with all fields
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-08
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_item_locations ***'
GO
CREATE PROCEDURE [dbo].[sp_select_item_locations]
AS
	BEGIN
		SELECT 	[ItemLocation].[ItemLocationID],[ItemLocation].[ItemLocationTypeID],
				[ItemLocation].[IsFull],[ItemLocation].[StorageSize],
				[ItemLocation].[MaxWeight],[ItemLocation].[Active]
		FROM	[ItemLocation]
		ORDER BY [ItemLocation].[Active]
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Selects compnents to create an ItemLocationVM
					selects Item.ItemID, Item.Weight, Item.QtyOnHand
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-08
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_item_locations_components ***'
GO
CREATE PROCEDURE [dbo].[sp_select_item_locations_components]
AS
	BEGIN
		SELECT 	[Item].[ItemLocationID],[Item].[ItemID],
				[Item].[Weight],[Item].[QtyOnHand]
		FROM	[Item]
		WHERE	[Item].[ItemLocationID] IS NOT NULL
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Selects all records of PerishableLocations with all fields
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_perishable_locations ***'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_locations]
AS
	BEGIN
		SELECT 	[PerishableLocation].[PerishableLocationID],[PerishableLocation].[PerishableLocationTypeID],
				[PerishableLocation].[IsFull],[PerishableLocation].[MaxWeight],
				[PerishableLocation].[StorageSize],[PerishableLocation].[Active]
		FROM	[PerishableLocation]
		ORDER BY [PerishableLocation].[Active]
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Selects compnents to create a PerishableLocationVM
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-08
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_perishable_locations_batch_compnents ***'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_locations_batch_compnents]
AS
	BEGIN
		SELECT 	[PerishableBatch].[PerishableLocationID],[PerishableBatch].[PerishableItemTypeID],
				[PerishableBatch].[ItemCount],[PerishableBatch].[Weight],
				[PerishableBatch].[ExpirationDate]
		FROM	[PerishableBatch]
		WHERE	[PerishableBatch].[PerishableLocationID] IS NOT NULL
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Selects all TempLogs related to a PerishableLocation
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-08
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_perishable_locations_temp_logs ***'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_locations_temp_logs]
AS
	BEGIN
		SELECT 	[TempLog].[PerishableLocationID],[TempLog].[Temperature]
		FROM	[TempLog]
		WHERE	[TempLog].[PerishableLocationID] IS NOT NULL
	END
GO

print '' print '*** Ending Hunter Jordan ***'