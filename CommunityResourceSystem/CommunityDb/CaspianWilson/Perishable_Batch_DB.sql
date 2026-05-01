/*
<Summary>
Creator:			Caspian Wilson
Created:			2/26/2026
Summary:			Stored Procedures and Creating the Receiving Record Table.
Last Updated by:	Caspian Wilson
Last Updated:		2/26/2026
Last Change:		Date of Creation

Last Updated By:	Edward McKeown
Last Updated:		04/30/2026
What Was Changed:	Critical fix to sp_select_all_perishablebatchs — the
					procedure was named for PerishableBatch but its SELECT
					body referenced the ReceivingRecord table (a copy-paste
					error from CaspianWilsonReceivingRecord.sql). Any caller
					expecting batch data was getting receiving records.
					Updated the FROM clause to [PerishableBatch] and the
					column list to match that table's schema. Moved the
					three "*** ... NOT" print statements (one for the
					commented-out PerishableBatch CREATE TABLE fallback,
					one for sp_insert_perishable_batch, one for
					sp_update_perishable_batch) inside their /* ... */
					comment blocks so the build log no longer reports
					procedures being created when they were intentionally
					skipped (the canonical sp_insert_perishable_batch and
					sp_update_perishable_batch are created in Hunter
					Jordan's section). Replaced placeholder/joke sample
					data in ItemType, ItemLocationType, Item,
					PerishableItemType, PerishableItemLocationType, and
					PerishableBatch with realistic descriptions matching
					the schema's intent (cow flesh -> ground beef, glow-
					in-dark vegetables -> mixed leafy greens, etc.) so
					these rows render appropriately in inventory list
					views during the May 1 industry presentation. Fixed
					the trailing whitespace on the 'Deep Freezer ' value
					in the PerishableLocation insert (the matching
					PerishableLocationType key has no trailing space, so
					the FK lookup was relying on collation forgiveness).
					Converted ambiguous mm-dd-yy date literals
					('12-10-26', '04-20-69', etc.) to ISO yyyy-mm-dd
					format so date parsing is deterministic regardless of
					server DATEFORMAT setting. No procedure logic,
					parameter signatures, or table definitions were
					modified.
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
		('Hammer', 'Hand tool used for driving nails and shaping materials', ''),
		('Pickaxe', 'Hand tool used for breaking up stone and hard ground', ''),
		('Produce', 'Fresh fruits and vegetables', '')
		
GO

print '' print '*** inserting sample Item Location Types'
GO
INSERT INTO [dbo].[ItemLocationType]
		(
		[ItemLocationTypeID],
		[Description]			
		)
	VALUES
		('Garage', 'On-site garage storage for tools and equipment'), 
		('Warehouse', 'Primary warehouse storage for non-perishable inventory')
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
		('Ball Peen Hammer', null , 6.2, 0, 'Hammer', 24.99, 1, 0, null),
		('Steel Pickaxe', null, 15.1, 0, 'Pickaxe', 32.50, 2, 1, null)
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
		('Meat', 'Refrigerated meat products requiring temperature control', 41.0, null, null), 
		('Fruit', 'Fresh fruit requiring refrigerated storage', 41.0, null, null),
		('Vegetables', 'Fresh vegetables requiring refrigerated storage', 41.0, null, null)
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
		('Cold Storage', 'Refrigerated cold storage facility - Southwestern Iowa'), 
		('Ice Cold Storage', 'Sub-zero freezer storage facility - Northwestern Iowa'), 
		('Kitchen', 'Ambient temperature kitchen storage - Northeastern Iowa')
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
	('Deep Freezer',0,1280,60,1),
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
		('Meat', 10003, 8, 'Ground beef, lean - 1 lb packages', '2026-12-10', GETDATE(), 98.3, 1, 1), 
		('Fruit', 10004, 5, 'Dragon fruit, assorted varieties', '2027-09-10', '2025-04-08', 14.2, 0, 1), 
		('Vegetables', 10005, 3, 'Mixed leafy greens', '2026-07-12', '2026-07-14', 7.2, 0, 1),
		('Vegetables', 10006, 12, 'Bell peppers, assorted colors', '2026-08-15', '2026-04-20', 6.9, 1, 0) 
GO

print '' print '*** create procedure sp_select_all_perishablebatchs'
GO
CREATE PROCEDURE [dbo].[sp_select_all_perishablebatchs]
AS
	BEGIN
		SELECT 	[PerishableBatchID],
				[PerishableItemTypeID],
				[PerishableLocationID],
				[ItemCount],
				[Description],
				[ExpirationDate],
				[DateObtained],
				[Weight],
				[Fragile],
				[Active]
		FROM 	[PerishableBatch]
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

/*
print '' print '*** create procedure sp_insert_perishable_batch NOT'
GO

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

/*
print '' print '*** create procedure sp_update_perishable_batch NOT'
GO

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