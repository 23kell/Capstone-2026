/*
<Summary>
Creator:			Caspian Wilson

Created:			2/26/2026

Summary:			Stored Procedures and Creating the Receiving Record Table.

Last Updated by:	Caspian Wilson

Last Updated:		2/26/2026

Last Change:		Date of Creation
</Summary>
*/
print '' print '*** CASPIAN WILSON'
print '' print '*** Perishable Batch section'
print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO


print '' print '*** inserting sample Item Types'
GO
INSERT INTO [dbo].[ItemType]
		(
			[ItemTypeID],			
			[Description],
			[Requirements]		
		)
	VALUES
		('Hammer', 'Tool for hitting in nails and other items', ''),
		('Pickaxe', 'Tool for mining stone', ''),
		('Flesh', 'Not edible, will give you disease', '')
		
GO

print '' print '*** inserting sample Item Location Types'
GO
INSERT INTO [dbo].[ItemLocationType]
		(
		[ItemLocationTypeID],
		[Description]			
		)
	VALUES
		('Garage', 'Here in my grage, just bought this uhh, lambugini here, but you know what I like'), 
		('Warehouse', 'House of storing wares')
GO

print '' print '*** inserting sample Items'
GO
INSERT INTO [dbo].[Item]
		(	
		[ItemID],		
		[ItemLocationID],
		[Weight],			
		[Fragile],		
		[ItemTypeID],	
		[AvgValue],		
		[QtyOnHand],		
		[QtyReserved],	
		[ItemImage]		
		)
	VALUES
		('Ball Peen Hammer', null , 6.2, 0, 'Hammer', 98.2, 1, 0, null),
		('Steel Pickaxe', null, 15.1, 0, 'Pickaxe', 17.7, 2, 1, null)
GO


print '' print '*** inserting sample Perishable Item Types'
GO
INSERT INTO [dbo].[PerishableItemType]
		(
		[PerishableItemTypeID],
		[Description],			
		[CorrectTemperature],	
		[PerishableItemTypeImage],
		[NutritionLabelImage]		
		)
	VALUES
		('Meat', 'Flesh of an animal', 41.0, null, null), 
		('Fruit', 'Seed bearing structure in flowering plants', 41.0, null, null),
		('Vegetables', 'Plant or part of a plant that is used as food', 41.0, null, null)
GO




print '' print '*** creating the Perishable Location Type table'
GO
CREATE TABLE [dbo].[PerishableItemLocationType] (
[PerishableItemLocationTypeID]		[nvarchar](100)	NOT NULL,
[Description]						[nvarchar](500)	NULL,
CONSTRAINT [pk_PerishableItemLocationTypeID] PRIMARY KEY([PerishableItemLocationTypeID] ASC),
CONSTRAINT [ak_PerishableItemLocationTypeID] UNIQUE([PerishableItemLocationTypeID] ASC)
)
GO

print '' print '*** inserting sample Perishable Location Types'
GO
INSERT INTO [dbo].[PerishableItemLocationType]
		(
		[PerishableItemLocationTypeID],
		[Description]			
		)
	VALUES
		('Cold Storage', 'Fake Example Cold storage location in Southwestern Iowa'), 
		('Ice Cold Storage', 'Fake Example Ice Cold storage location in Northwestern Iowa'), 
		('Kitchen', 'Fake Example neutral storage location in Northeastern Iowa')
GO




/*
print '' print '*** attempting extra creation of Perishable Batch table in the case it does not exist yet NOT'
GO


CREATE TABLE [dbo].[PerishableBatch] (
[PerishableBatchID]		[int]	IDENTITY(10000, 1)	NOT NULL,
[PerishableItemTypeID]	[nvarchar](100)				NOT NULL,
[PerishableLocationID]	[int]						NOT NULL,
[ItemCount]				[int]						NOT NULL,
[Description]			[nvarchar](100)				NOT NULL DEFAULT "Enter Desc",
[ExpirationDate]		[datetime]					NOT NULL,
[DateObtained]			[datetime]					NOT NULL DEFAULT GETDATE(),
[Weight]				[decimal](9,2)				NOT NULL,
[Fragile]				[bit]						NOT NULL,
[Active]				[bit]						NOT NULL,

CONSTRAINT [pk_PerishableBatchID] PRIMARY KEY([PerishableBatchID] ASC),
CONSTRAINT [ak_PerishableBatchID] UNIQUE([PerishableBatchID] ASC),
CONSTRAINT [fk_PerishableItemTypeID] FOREIGN KEY([PerishableItemTypeID]) REFERENCES [PerishableItemType]([PerishableItemTypeID]), 
CONSTRAINT [fk_PerishableLocationID] FOREIGN KEY([PerishableLocationID]) REFERENCES [PerishableLocation]([PerishableLocationID]) 
)
GO
*/



/*
Originally Written by Hunter Jordan, Edited by Caspian Wilson
*/
print '' print '*** adding to the PerishableLocationType Table ***'
GO
INSERT INTO [dbo].[PerishableLocationType]
	([PerishableLocationTypeID],[Description])
VALUES
	('Deep Freezer',''),
	('Fridgid Fridge',''),
	('Super Fridge',''),
	('Great Freezer','')
GO

/*
Originally Written by Hunter Jordan, Edited by Caspian Wilson
*/
print '' print '*** inserting sample Perishable Locations for Batches'
GO
INSERT INTO [dbo].[PerishableLocation]
	([PerishableLocationTypeID],[IsFull],[MaxWeight],[StorageSize],[Active])
VALUES
	('Deep Freezer ',0,1280,60,1),
	('Fridgid Fridge',0,640,120,0),
	('Super Fridge',0,640,300,0),
	('Great Freezer',0,320,160,1)
GO



print '' print '*** inserting sample Perishable Batches'
GO
INSERT INTO [dbo].[PerishableBatch]
		(
		[PerishableItemTypeID],	
		[PerishableLocationID],	
		[ItemCount],				
		[Description],			
		[ExpirationDate],		
		[DateObtained],			
		[Weight],				
		[Fragile],				
		[Active]				
		)
	VALUES
		('Meat', 10003, 8, 'Various Strips of murdered Cow Flesh', '12-10-26', GETDATE(), 98.3, 1, 1), 
		('Fruit', 10004, 5, 'Dragon Fruits, assorted', '09-10-27', '04-08-25', 14.2, 0, 1), 
		('Vegetables', 10005, 3, 'Weird Green Vegetable that glows in the dark', '07-12-26', '07-14-24', 7.2, 0, 1),
		('Vegetables', 10006, 69, 'Trolololololol', '04-20-69', '06-07-69', 6.9, 1, 0) 
GO

print '' print '*** create procedure sp_select_all_perishablebatchs'
GO
CREATE PROCEDURE [dbo].[sp_select_all_perishablebatchs]
AS
	BEGIN
		SELECT 	[ReceivingRecordID],
				[PerishableBatchID], 
				[ItemID], 
				[DonorID], 
				[ReceivingUserID], 
				[DateReceived], 
				[Notes], 
				[Unit]
		FROM 	[ReceivingRecord]
	END
GO

print '' print '*** create procedure sp_deactivate_reactivate_perishablebatch_by_ID'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_reactivate_perishablebatch_by_ID]
(
	@PerishableBatchID [int],
	@NewActive [bit]
)
AS
	BEGIN
		UPDATE 	[PerishableBatch]
		SET 	[Active] = @NewActive
		WHERE 	[PerishableBatchID] = @PerishableBatchID
		
		RETURN @@ROWCOUNT
	END
GO


print '' print '*** create procedure sp_insert_perishable_batch NOT'
GO
/*
CREATE PROCEDURE [dbo].[sp_insert_perishable_batch]
(
	@PerishableItemTypeID [nvarchar](100),
	@PerishableLocationID [int],
	@ItemCount [int],
	@Description [nvarchar](100),
	@ExpirationDate [datetime],
	@DateObtained [datetime],
	@Weight [decimal](9,2),
	@Fragile [bit]
)
AS
	BEGIN
		INSERT INTO [dbo].[PerishableBatch]
			([PerishableItemTypeID], [PerishableLocationID], [ItemCount], [Description], [ExpirationDate], [DateObtained], [Weight], [Fragile], [Active])
		VALUES
			(@PerishableItemTypeID, @PerishableLocationID, @ItemCount, @Description, @ExpirationDate, @DateObtained, @Weight, @Fragile, 1)
		
		SELECT SCOPE_IDENTITY()
	END
GO
*/

print '' print '*** create procedure sp_update_perishable_batch NOT'
GO
/*
CREATE PROCEDURE [dbo].[sp_update_perishable_batch]
(
	@PerishableBatchID [int],
	@NewPerishableItemTypeID [nvarchar](100),
	@NewPerishableLocationID [int],
	@NewItemCount [int],
	@NewDescription [nvarchar](100),
	@NewExpirationDate [datetime],
	@NewDateObtained [datetime],
	@NewWeight [decimal](9,2),
	@NewFragile [bit],
	
	@OldPerishableItemTypeID [nvarchar](100),
	@OldPerishableLocationID [int],
	@OldItemCount [int],
	@OldDescription [nvarchar](100),
	@OldExpirationDate [datetime],
	@OldDateObtained [datetime],
	@OldWeight [decimal](9,2),
	@OldFragile [bit]
)
AS
	BEGIN
		UPDATE 	[PerishableBatch]
		SET 	[PerishableItemTypeID] = @NewPerishableItemTypeID,
				[PerishableLocationID] = @NewPerishableLocationID,
				[ItemCount] = @NewItemCount,
				[Description] = @NewDescription,
				[ExpirationDate] = @NewExpirationDate,
				[DateObtained] = @NewDateObtained,
				[Weight] = @NewWeight,
				[Fragile] = @NewFragile
		WHERE 	[PerishableBatchID] = @PerishableBatchID
		AND 	[PerishableItemTypeID] = @OldPerishableItemTypeID
		AND 	[PerishableLocationID] = @OldPerishableLocationID
		AND 	[ItemCount] = @OldItemCount
		AND 	[Description] = @OldDescription
		AND 	[ExpirationDate] = @OldExpirationDate
		AND 	[DateObtained] = @OldDateObtained
		AND 	[Weight] = @OldWeight
		AND 	[Fragile] = @OldFragile
		
		RETURN @@ROWCOUNT
	END
GO
*/

print '' print '*** End of Perishable Batch section'
GO