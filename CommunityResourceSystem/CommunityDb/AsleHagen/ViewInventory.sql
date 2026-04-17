/*
<Summary>
Creator: Asle Hagen
Created: 01/23/2026
Summary: Creation for Item Table 
Last Updated By: Asle Hagen 
Last Updated: 01/29/2026 
What Was Changed: Created Item Type Table and inserted some dummy data
<Summary>
*/

print '' print '*** using communityDb'
GO
USE [communityDb]
GO
print '' print ' Beginning Asle Hagen '
GO

/*Sample data created by google gemini */

print '' print '*** Inserting PerishableItemType Data ***'
GO
INSERT INTO [dbo].[PerishableItemType] 
([PerishableItemTypeID], [Description], [CorrectTemperature], [PerishableItemTypeImage], [NutritionLabelImage])
VALUES 
('Honey Crisp Apple', 'Fresh Red Apples', 4.00, NULL, 0x010203),
('Milk', 'Fresh Dairy Milk', 2.00, NULL, 0x040506),
('Bread', 'Fresh Baked Bread', 20.00, NULL, 0x070809),
('Cheese', 'Aged Cheddar Cheese', 3.00, NULL, 0x101112),
('Banana', 'Ripe Yellow Bananas', 5.00, NULL, 0x131415),
('Yogurt', 'Greek Yogurt Cups', 2.00, NULL, 0x161718),
('Lettuce', 'Fresh Iceberg Lettuce', 4.00, NULL, 0x171819),
('Chicken', 'Raw Chicken Breast', -2.00, NULL, 0x202122),
('Eggs', 'Large Grade A Eggs', 3.00, NULL, 0x232425)
GO

/*
print '' print '*** Inserting PerishableLocationType Data ***'
GO
INSERT INTO [dbo].[PerishableLocationType] ([PerishableLocationTypeID], [Description])
VALUES 
('WALK-IN-FREEZER', 'Main industrial freezer unit'),
('REFRIG-SHELF', 'Standard refrigerated shelving area'),
('COLD-VAULT', 'High-security climate controlled vault'),
('DEEP-CHILL', 'Blast chiller zone')
GO
*/


print '' print '*** Inserting PerishableLocation Data ***'
GO
INSERT INTO [dbo].[PerishableLocation] 
([PerishableLocationTypeID], [IsFull], [MaxWeight], [StorageSize], [Active])
VALUES 
('WALK-IN-FREEZER', 0, 9000.00, 500.00, 1),
('REFRIG-SHELF', 0, 20000.00, 50.00, 1),
('COLD-VAULT', 0, 31500.00, 30.00, 1),
('DEEP-CHILL', 0, 31230.00, 400.00, 1),
('WALK-IN-FREEZER',0, 3000.00, 500.00, 1),
('REFRIG-SHELF', 0, 10000.00, 50.00, 1)
GO

print '' print '*** Inserting PerishableBatch Data ***'
GO
INSERT INTO [dbo].[PerishableBatch] 
([PerishableItemTypeID], [PerishableLocationID], [ItemCount], [Description], [ExpirationDate], [DateObtained], [Weight], [Fragile], [Active])
VALUES 

-- Apple batches → WALK-IN-FREEZER (10000)
('Honey Crisp Apple', 10003, 100, 'Red Apple Batch A', '2026-03-01', GETDATE(), 80.00, 0, 1),
('Honey Crisp Apple', 10003, 120, 'Red Apple Batch B', '2026-03-10', GETDATE(), 95.00, 0, 1),

-- Milk batches → REFRIG-SHELF (10001)
('Milk', 10004, 50, 'Whole Milk Batch A', '2026-02-20', GETDATE(), 52.50, 0, 1),
('Milk', 10004, 75, 'Whole Milk Batch B', '2026-02-25', GETDATE(), 78.00, 0, 1),

-- Bread batches → COLD-VAULT (10002)
('Bread', 10005, 200, 'White Bread Batch A', '2026-02-18', GETDATE(), 120.00, 0, 1),
('Bread', 10005, 180, 'Wheat Bread Batch B', '2026-02-19', GETDATE(), 110.00, 0, 1),

-- Cheese batches → DEEP-CHILL (10003)
('Cheese', 10006, 60, 'Cheddar Block Batch A', '2026-04-01', GETDATE(), 65.00, 0, 1),
('Cheese', 10006, 80, 'Cheddar Block Batch B', '2026-04-15', GETDATE(), 85.00, 0, 1),

-- Banana batches → WALK-IN-FREEZER #2 (10004)
('Banana', 10007, 150, 'Banana Batch A', '2026-02-22', GETDATE(), 5.00, 0, 1),
('Banana', 10007, 130, 'Banana Batch B', '2026-02-24', GETDATE(), 5.00, 0, 1),

-- Yogurt batches → REFRIG-SHELF #2 (10005)
('Yogurt', 10008, 90, 'Greek Yogurt Batch A', '2026-03-05', GETDATE(), 60.00, 1, 1),
('Yogurt', 10008, 110, 'Greek Yogurt Batch B', '2026-03-08', GETDATE(), 75.00, 1, 1),

-- Lettuce, Chicken, Eggs → reuse existing locations
('Lettuce', 10003, 100, 'Iceberg Lettuce Batch A', '2026-02-21', GETDATE(), 40.00, 1, 1),
('Lettuce', 10003, 90,  'Iceberg Lettuce Batch B', '2026-02-23', GETDATE(), 35.00, 1, 1),

('Chicken', 10006, 70, 'Chicken Breast Batch A', '2026-02-17', GETDATE(), 140.00, 0, 1),
('Chicken', 10006, 85, 'Chicken Breast Batch B', '2026-02-19', GETDATE(), 170.00, 0, 1),

('Eggs', 10004, 300, 'Egg Carton Batch A', '2026-03-15', GETDATE(), 180.00, 1, 1),
('Eggs', 10004, 280, 'Egg Carton Batch B', '2026-03-20', GETDATE(), 170.00, 1, 1)

GO


print '' print '*** Inserting ItemType Data ***'
GO
INSERT INTO [dbo].[ItemType] ([ItemTypeID], [Description], [Requirements])
VALUES 
('ELECTRONICS', 'General electronic components', 'Dry storage, Anti-static'),
('TEXTILES', 'Fabric and clothing items', 'Keep away from moisture'),
('TOOLS', 'Hardware and hand tools', 'Heavy duty shelving'),
('OFFICE', 'Stationery and supplies', 'Standard shelving'),
('CLEANING', 'Janitorial chemicals', 'Ventilated area'),
('PACKAGING', 'Shipping boxes and tape', 'Large volume area')
GO

print '' print '*** Inserting ItemLocationType Data ***'
GO
INSERT INTO [dbo].[ItemLocationType] ([ItemLocationTypeID], [Description])
VALUES 
('General Warehouse Aisle',''),
('Secure Electronics Cage',''),
('Hazardous Material Rack',''),
('Bulk Storage Floor','')
GO

print '' print '*** Inserting ItemLocation Data ***'
GO
INSERT INTO [dbo].[ItemLocation] 
([ItemLocationTypeID], [IsFull], [MaxWeight], [StorageSize], [Active])
VALUES 
('General Warehouse Aisle', 0, 5000.00, 1000.00, 1),
('Secure Electronics Cage', 0, 500.00, 100.00, 1),
('Hazardous Material Rack', 0, 1200.00, 200.00, 1),
('Bulk Storage Floor', 0, 10000.00, 5000.00, 1),
('General Warehouse Aisle', 0, 3000.00, 800.00, 1),
('Secure Electronics Cage', 0, 400.00, 150.00, 1)
GO

print '' print '*** Inserting Item Data ***'
GO
INSERT INTO [dbo].[Item] 
([ItemID],[ItemTypeID], [Weight], [Fragile], [AvgValue], [QtyOnHand], [QtyReserved])
VALUES 
-- Using hex literals to represent binary image data
('LAPTOP-X1','ELECTRONICS', 2.500, 1, 1200.00, 15, 2 ),
('TSHIRT-L-WHT','TEXTILES', 0.200, 0, 15.50, 200, 0 ),
('HAMMER-01','TOOLS', 1.500, 0, 25.00, 50, 5),
('PAPER-A4','OFFICE', 5.000, 0, 45.00, 100, 10),
('BLEACH-5L','CLEANING', 5.200, 0, 12.00, 30, 0),
('BOX-LARGE','PACKAGING', 0.800, 0, 2.50, 500, 50)
GO

/*
<Summary>
Creator: Asle Hagen
Created: 02/06/2026
Summary: Stored Procedure to retrieve all perishable batches from the database 
Last Updated By: Asle Hagen 
Last Updated: 02/06/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_select_all_perishable_batches'
GO
CREATE PROCEDURE [dbo].[sp_select_all_perishable_batches]
AS
	BEGIN
		SELECT 		[PerishableBatchID],
					[PerishableItemTypeID],
					[PerishableLocationID],
					[ItemCount],
					[Description],
					[ExpirationDate],
					[DateObtained],
					[Weight],
					[Fragile],
					[Active]
		FROM 		[PerishableBatch]
		ORDER BY 	[PerishableItemTypeID]
	END
GO

/*
<Summary>
Creator: Asle Hagen
Created: 01/29/2026
Summary: Stored Procedure to retrieve all items from the database 
Last Updated By: Asle Hagen 
Last Updated: 01/29/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_select_all_items'
GO
CREATE PROCEDURE [dbo].[sp_select_all_items]
AS
	BEGIN
		SELECT 		[ItemID],
					[ItemLocationID],
					[ItemTypeID],
					[Weight],
					[Fragile],
					[AvgValue],
					[QtyOnHand],
					[QtyReserved],
					[ItemImage]
		FROM 		[Item]
		ORDER BY 	[ItemID]
	END
GO

/*
<Summary>
Creator: Asle Hagen
Created: 02/10/2026
Summary: Stored Procedure to retrieve all perishable batch types
Last Updated By: Asle Hagen 
Last Updated: 02/10/2026
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_select_perishable_batch_types'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_batch_types]
AS
	BEGIN
		SELECT 		[PerishableItemTypeID],
					[Description],
					[CorrectTemperature],
					[PerishableItemTypeImage],
					[NutritionLabelImage]
		FROM 		[PerishableItemType]
		ORDER BY 	[PerishableItemTypeID]
	END
GO

/*
<Summary>
Creator: Asle Hagen
Created: 02/12/2026
Summary: Stored Procedure to retrieve perishable batches by type
Last Updated By: Asle Hagen
Last Updated: 02/12/2026
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_select_perishable_batch_by_type'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_batch_by_type]
(
	@PerishableItemTypeID	[nvarchar](100)
)
AS
	BEGIN	
		SELECT 		[PerishableBatchID],
					[PerishableItemTypeID],
					[PerishableLocationID],
					[ItemCount],
					[Description],
					[ExpirationDate],
					[DateObtained],
					[Weight],
					[Fragile],
					[Active]
		FROM 		[PerishableBatch]
		WHERE 		[PerishableItemTypeID] = @PerishableItemTypeID
		ORDER BY 	[ExpirationDate] ASC
	END 
GO


print '' print ' Ending Asle Hagen '
GO