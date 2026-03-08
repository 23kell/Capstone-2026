print '' print '*** using communityDb ***'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for PerishableLocationType
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableLocationType Table ***'
GO
INSERT INTO [dbo].[PerishableLocationType]
	([PerishableLocationTypeID],[Description])
VALUES
	('WALK-IN-FREEZER', 'Main industrial freezer unit'),
	('REFRIG-SHELF', 'Standard refrigerated shelving area'),
	('COLD-VAULT', 'High-security climate controlled vault'),
	('DEEP-CHILL', 'Blast chiller zone'),
	('DRY-STORAGE', 'Standard storage area for dry goods')
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for PerishableLocation
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableLocation Table ***'
GO
INSERT INTO [dbo].[PerishableLocation]
	([PerishableLocationTypeID],[IsFull],[MaxWeight],[StorageSize],[Active])
VALUES
	('WALK-IN-FREEZER', 0, 320, 89, 1),
    ('REFRIG-SHELF',    0, 100, 100, 0),
    ('DRY-STORAGE',     1, 120, 40, 1)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for ItemLocationType
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the ItemLocationType Table ***'
GO
INSERT INTO [dbo].[ItemLocationType]
	([ItemLocationTypeID],[Description])
VALUES
	('Storage Rack',''),
	('Pallet',''),
	('Bulk','')
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for ItemLocation
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the ItemLocation Table ***'
GO
INSERT INTO [dbo].[ItemLocation]
	([ItemLocationTypeID],[IsFull],[MaxWeight],[StorageSize],[Active])
VALUES
	('Pallet',1,10,10,1),
	('Pallet',0,521,58,1),
	('Bulk',0,7483,243,0),
	('Storage Rack',0,320,42,1),
	('Storage Rack',0,2340,122,1)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Sample data for ItemType
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-008
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the ItemType Table ***'
GO
INSERT INTO [dbo].[ItemType]
	([ItemTypeID],[Description])
VALUES
	('Laptop',''),
	('Speaker',''),
	('Cup','')
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Sample data for Item
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-08
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the Item Table ***'
GO
INSERT INTO [dbo].[Item]
	([ItemID],[ItemLocationID],[Weight],[Fragile],[ItemTypeID],
	[AvgValue],[QtyOnHand],[QtyReserved])
VALUES
	('Dell Laptop',10000,6.7,0,'Laptop',800,1,5),
	('HP Laptop',null,6.5,0,'Laptop',800,3,1),
	('Mug',null,1.3,1,'Cup',8,23,4),
	('Glass Cup',10001,1,1,'Cup',8,45,2),
	('Plastic Cup',10002,1.7,0,'Cup',4,20,0),
	('Bose Speaker',10003,21.3,0,'Speaker',800,2,0)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Sample data for PerishableItemType
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableItemType Table ***'
GO
INSERT INTO [dbo].[PerishableItemType]
	([PerishableItemTypeID],[CorrectTemperature])
VALUES
	('Orange',41),
	('Apple',41),
	('Chicken Wings',37)
GO	

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Sample data for PerishableBatch
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableItemType Table ***'
GO
INSERT INTO [dbo].[PerishableBatch]
	([PerishableItemTypeID],[PerishableLocationID],[ItemCount],
	[ExpirationDate],[Weight],[Fragile],[Active])
VALUES
	('Orange',10000,43,'2026-03-03',4.2,0,1),
	('Apple',10001,3,'2025-12-12',7.1,0,0),
	('Chicken Wings',10002,12,'2026-01-01',1.2,1,1)
GO		

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Sample data for TempLog
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the TempLog Table ***'
GO
INSERT INTO [dbo].[TempLog]
	([PerishableLocationID],[UserID],[LoggedTime],
	[Temperature],[CorrectTemperature])
VALUES
	(10000,'11111111-1111-1111-1111-111111111111','2026-01-29',40,41),
	(10000,'11111111-1111-1111-1111-111111111111','2026-02-03',38,41),
	(10000,'11111111-1111-1111-1111-111111111111','2026-02-09',45,41),
	(10001,'11111111-1111-1111-1111-111111111111','2026-01-30',37,41),
	(10001,'11111111-1111-1111-1111-111111111111','2026-01-31',39,41),
	(10002,'11111111-1111-1111-1111-111111111111','2026-02-01',60,37)
GO