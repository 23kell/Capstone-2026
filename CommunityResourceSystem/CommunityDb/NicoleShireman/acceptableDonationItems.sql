print '' print '*** Nicole Shireman Folder Begins ***'
GO
USE [communityDb] 
GO

/*
<Summary>
Creator:			Nicole Shireman
Created:			03/08/2026
Summary:			Stored procedure altering item type table to include Active
Last Updated By:	Nicole Shireman
Last Updated:		03/08/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_alter_ItemType_table_include_Active ***'
GO
CREATE PROCEDURE [dbo].[sp_alter_ItemType_table_include_Active]
AS
	BEGIN
		ALTER TABLE [dbo].[ItemType]
			ADD [Active]	[bit]	NOT NULL	DEFAULT 1
	END
GO

print '' print '*** calling stored procedure sp_alter_ItemType_table_include_Active ***'
GO
EXEC sp_alter_ItemType_table_include_Active;
GO

/*
<Summary>
Creator:			Nicole Shireman
Created:			03/22/2026
Summary:			Stored procedure altering item table to include Active
Last Updated By:	Nicole Shireman
Last Updated:		03/22/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_alter_Item_table_include_Active ***'
GO
CREATE PROCEDURE [dbo].[sp_alter_Item_table_include_Active]
AS
	BEGIN
		ALTER TABLE [dbo].[Item]
			ADD [Active]	[bit]	NOT NULL	DEFAULT 1
	END
GO

print '' print '*** calling stored procedure sp_alter_Item_table_include_Active ***'
GO
EXEC sp_alter_Item_table_include_Active;
GO


/*
<Summary>
Creator:			Nicole Shireman
Created:			02/24/2026
Summary:			Stored procedure creation for item type
Last Updated By:	Nicole Shireman
Last Updated:		02/24/2026
What Was Changed:	Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_insert_item_type ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_item_type]
	(
		@ItemTypeID		[nvarchar](150),
		@Description	[NVARCHAR](500),
		@Requirements	[NVARCHAR](500),
		@Active			[bit]
	)
AS
	BEGIN
		INSERT INTO [dbo].[ItemType]
			([ItemTypeID],[Description],[Requirements],[Active])
		VALUES
			(@ItemTypeID,@Description,@Requirements,@Active)
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Nicole Shireman
Created:			03/08/2026
Summary:			Stored procedure creation for item
Last Updated By:	Nicole Shireman
Last Updated:		03/08/2026
What Was Changed:	Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_insert_item ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_item]
	(
		@ItemID				[nvarchar](100),
		@ItemLocationID		[int],
		@Weight				[decimal](9,2),
		@Fragile			[bit],
		@ItemTypeID			[nvarchar](150),
		@AvgValue			[decimal](9,2),
		@QtyOnHand			[int],
		@QtyReserved		[int],
		@ItemImage			[varbinary](max)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Item]
			([ItemID],[ItemLocationID],[Weight],[Fragile],[ItemTypeID],
			[AvgValue],[QtyOnHand],[QtyReserved],[ItemImage])
		VALUES
			(@ItemID,@ItemLocationID,@Weight,@Fragile,@ItemTypeID,
			@AvgValue,@QtyOnHand,@QtyReserved,@ItemImage)
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Nicole Shireman
Created:			03/22/2026
Summary:			Stored procedure for selecting an item by ID
Last Updated By:	Nicole Shireman
Last Updated:		03/22/2026
What Was Changed:	Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_select_item_by_ID ***'
GO
CREATE PROCEDURE [dbo].[sp_select_item_by_ID]
	(
		@ItemID				[nvarchar](100)
	)
AS
	BEGIN
		SELECT [Weight],[Fragile],[ItemTypeID],[AvgValue],[QtyOnHand],[QtyReserved],[Active]
		FROM [Item]
		WHERE [ItemID] = @ItemID
	END
GO


/*
<Summary>
Creator:			Nicole Shireman
Created:			03/22/2026
Summary:			Stored procedure for updating an item by ID
Last Updated By:	Nicole Shireman
Last Updated:		03/22/2026
What Was Changed:	Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_update_item_by_ID ***'
GO
CREATE PROCEDURE [dbo].[sp_update_item_by_ID]
	(
		@ItemID				[nvarchar](100),
		@OldWeight			[decimal](9,2),
		@OldFragile			[bit],
		@OldItemTypeID		[nvarchar](150),
		@OldAvgValue		[decimal](9,2),
		@OldQtyOnHand		[int],
		@OldQtyReserved		[int],
		@NewWeight			[decimal](9,2),
		@NewFragile			[bit],
		@NewItemTypeID		[nvarchar](150),
		@NewAvgValue		[decimal](9,2),
		@NewQtyOnHand		[int],
		@NewQtyReserved		[int]
	)
AS
	BEGIN
		UPDATE [Item]
		SET [Weight] = @NewWeight,
			[Fragile] = @NewFragile,
			[ItemTypeID] = @NewItemTypeID,
			[AvgValue] = @NewAvgValue,
			[QtyOnHand] = @NewQtyOnHand,
			[QtyReserved] = @NewQtyReserved
		WHERE [ItemID] = @ItemID
			AND [Weight] = @OldWeight
			AND [Fragile] = @OldFragile
			AND [ItemTypeID] = @OldItemTypeID
			AND [AvgValue] = @OldAvgValue
			AND [QtyOnHand] = @OldQtyOnHand
			AND [QtyReserved] = @OldQtyReserved
		RETURN @@ROWCOUNT
	END
GO


/*
<Summary>
Creator:			Nicole Shireman
Created:			03/22/2026
Summary:			Stored procedure for deactivating or reactivating an item by ID
Last Updated By:	Nicole Shireman
Last Updated:		03/22/2026
What Was Changed:	Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_deactivate_reactivate_item_by_ID ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_reactivate_item_by_ID]
	(
		@ItemID				[nvarchar](100),
		@NewActive			[bit]
	)
AS
	BEGIN
		UPDATE [Item]
		SET [Active] = @NewActive
		WHERE [ItemID] = @ItemID
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** Nicole Shireman Folder Ending ***'
GO