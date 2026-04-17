/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
    Database schema and stored procedures for Donation Requirements feature.
    Supports UC-REQ-25: See Requirements for Donation use case.
    Allows donors to view specific requirements for quickly perishable goods.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
    Initial Creation - Complete database implementation for donation requirements
</Summary>
*/
print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Creating DonationRequirement table'
GO

CREATE TABLE [dbo].[DonationRequirement] (
    [RequirementID]		[nvarchar](50)			NOT NULL PRIMARY KEY,
    [Category]			[nvarchar](100)			NOT NULL,                -- Perishable, Non-Perishable, etc.
    [Title]			[nvarchar](200)			NOT NULL,
    [Description]		[nvarchar](max)			NOT NULL,
    [Guidelines]		[nvarchar](max)			NULL,                    -- Detailed guidelines
    [Requirements]		[nvarchar](max)			NULL,                    -- Specific requirements list
    [ProhibitedItems]	[nvarchar](max)			NULL,                    -- Items that cannot be donated
    [StorageRequirements] [nvarchar](500)		NULL,                    -- Storage instructions
    [ExpirationInfo]	[nvarchar](500)		NULL,                    -- Expiration-related requirements
    [ContactInfo]		[nvarchar](500)		NULL,                    -- Who to contact for questions
    [DownloadURL]		[nvarchar](500)		NULL,                    -- URL for downloadable PDF/guide
    [IsActive]			[bit]					NOT NULL DEFAULT 1,
    [DisplayOrder]		[int]					NOT NULL DEFAULT 0,
    [CreatedAt]			[datetime]				NOT NULL DEFAULT GETDATE(),
    [UpdatedAt]			[datetime]				NOT NULL DEFAULT GETDATE(),
    [UpdatedBy]		[nvarchar](50)			NULL                     -- Admin who last updated
);
GO

print '' print '*** Inserting sample donation requirement records'
GO
INSERT INTO [dbo].[DonationRequirement] 
(
    [RequirementID],
    [Category],
    [Title],
    [Description],
    [Guidelines],
    [Requirements],
    [ProhibitedItems],
    [StorageRequirements],
    [ExpirationInfo],
    [ContactInfo],
    [DownloadURL],
    [DisplayOrder]
)
VALUES 
(
    'REQ-001',
    'Quickly Perishable',
    'Fresh Meat & Poultry Requirements',
    'Requirements for donating fresh meat and poultry products to ensure food safety and quality.',
    'All meat and poultry donations must meet USDA food safety standards. Products must be properly handled, stored, and transported to maintain freshness and prevent contamination.',
    '- Must be commercially inspected and approved
- Temperature must be 40°F or below
- Maximum 48 hours from slaughter to donation
- Proper packaging with original labels intact
- No signs of spoilage or contamination
- Valid expiration dates visible',
    '- Spoiled or contaminated meat
- Products without proper inspection marks
- Home-processed meat
- Wild game (unless properly processed)
- Products past expiration dates',
    'Keep refrigerated at 40°F or below. Use insulated containers with ice packs during transport.',
    'Must be donated within 48 hours of processing. Cannot accept products within 24 hours of expiration.',
    'Food Safety Coordinator: ext. 1234
Email: foodsafety@community.org',
    '/downloads/meat-poultry-guide.pdf',
    1
),
(
    'REQ-002',
    'Quickly Perishable',
    'Dairy Products Requirements',
    'Requirements for donating dairy products including milk, cheese, and other dairy items.',
    'Dairy products must be properly refrigerated and handled to prevent spoilage. All items should be from certified facilities and properly labeled.',
    '- Pasteurized products only
- Temperature must be 40°F or below
- Unopened and properly sealed
- Original labels with expiration dates
- Maximum 7 days from production date
- No signs of mold or spoilage',
    '- Unpasteurized dairy products
- Opened or damaged containers
- Products past expiration dates
- Homemade dairy products
- Products with broken seals',
    'Refrigerate immediately at 40°F or below. Transport in coolers with ice packs.',
    'Must be donated at least 3 days before expiration date.',
    'Dairy Coordinator: ext. 1235
Email: dairy@community.org',
    '/downloads/dairy-products-guide.pdf',
    2
),
(
    'REQ-003',
    'Quickly Perishable',
    'Fresh Produce Requirements',
    'Requirements for donating fresh fruits and vegetables to ensure quality and safety.',
    'Fresh produce should be of good quality, free from damage, and properly handled to maintain freshness during distribution.',
    '- Fresh, firm, and free from mold/rot
- No signs of pest damage
- Properly sorted by type
- Clean and free from soil/debris
- No broken skins or bruises (where applicable)',
    '- Moldy or rotten produce
- Signs of pest infestation
- Heavily bruised or damaged items
- Produce with chemical residue
- Wild berries (unless identified)',
    'Store in cool, dry place. Refrigerate if appropriate. Keep separate from meat products.',
    'Use within 2-5 days of donation depending on item type.',
    'Produce Coordinator: ext. 1236
Email: produce@community.org',
    '/downloads/fresh-produce-guide.pdf',
    3
),
(
    'REQ-004',
    'Non-Perishable',
    'Canned Goods Requirements',
    'Requirements for donating canned and packaged non-perishable food items.',
    'Canned goods must be properly sealed, labeled, and within expiration dates to ensure safety and quality.',
    '- Commercially canned/packaged only
- Labels intact and readable
- No dents, rust, or swelling
- Within 6 months of expiration date
- Properly sealed and unopened',
    '- Dented, rusted, or bulging cans
- Homemade canned goods
- Items past expiration date
- Damaged or missing labels
- Opened containers',
    'Store in cool, dry place away from direct sunlight. Keep off concrete floors.',
    'Must be at least 6 months away from expiration date.',
    'Pantry Coordinator: ext. 1237
Email: pantry@community.org',
    '/downloads/canned-goods-guide.pdf',
    4
),
(
    'REQ-005',
    'Quickly Perishable',
    'Bakery & Baked Goods Requirements',
    'Requirements for donating fresh baked goods including bread, pastries, and other bakery items.',
    'Baked goods should be fresh, properly handled, and free from contamination. Items should be from commercial facilities or certified home bakers.',
    '- Fresh (within 24 hours of baking)
- Properly wrapped or packaged
- No signs of mold or staleness
- From commercial bakery or certified kitchen
- Free from cross-contamination',
    '- Moldy or stale items
- Unwrapped or improperly packaged goods
- Items from uncertified home kitchens
- Products with cream fillings (unless refrigerated)
- Items past 24 hours from baking',
    'Store in airtight containers. Refrigerate if containing dairy or cream fillings.',
    'Must be donated within 24 hours of baking.',
    'Bakery Coordinator: ext. 1238
Email: bakery@community.org',
    '/downloads/bakery-guide.pdf',
    5
);
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
    The select procedure for getting all active donation requirements.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
    Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_all_donation_requirements'
GO
CREATE PROCEDURE [dbo].[sp_select_all_donation_requirements]
AS
BEGIN
    SELECT [RequirementID],
           [Category],
           [Title],
           [Description],
           [Guidelines],
           [Requirements],
           [ProhibitedItems],
           [StorageRequirements],
           [ExpirationInfo],
           [ContactInfo],
           [DownloadURL],
           [IsActive],
           [DisplayOrder],
           [CreatedAt],
           [UpdatedAt],
           [UpdatedBy]
    FROM [dbo].[DonationRequirement]
    WHERE [IsActive] = 1
    ORDER BY [DisplayOrder], [Category], [Title]
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
    The select procedure for getting donation requirements by category.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
    Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donation_requirements_by_category'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_requirements_by_category]
    (
        @Category [nvarchar](100)
    )
AS
BEGIN
    SELECT [RequirementID],
           [Category],
           [Title],
           [Description],
           [Guidelines],
           [Requirements],
           [ProhibitedItems],
           [StorageRequirements],
           [ExpirationInfo],
           [ContactInfo],
           [DownloadURL],
           [IsActive],
           [DisplayOrder],
           [CreatedAt],
           [UpdatedAt],
           [UpdatedBy]
    FROM [dbo].[DonationRequirement]
    WHERE [IsActive] = 1
      AND [Category] = @Category
    ORDER BY [DisplayOrder], [Title]
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
    The select procedure for getting a single donation requirement by ID.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
    Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_donation_requirement_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_requirement_by_id]
    (
        @RequirementID [nvarchar](50)
    )
AS
BEGIN
    SELECT [RequirementID],
           [Category],
           [Title],
           [Description],
           [Guidelines],
           [Requirements],
           [ProhibitedItems],
           [StorageRequirements],
           [ExpirationInfo],
           [ContactInfo],
           [DownloadURL],
           [IsActive],
           [DisplayOrder],
           [CreatedAt],
           [UpdatedAt],
           [UpdatedBy]
    FROM [dbo].[DonationRequirement]
    WHERE [RequirementID] = @RequirementID
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
    The insert procedure for donation requirement records.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
    Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_insert_donation_requirement'
GO
CREATE PROCEDURE [dbo].[sp_insert_donation_requirement]
    (
        @RequirementID			[nvarchar](50),
        @Category				[nvarchar](100),
        @Title					[nvarchar](200),
        @Description			[nvarchar](max),
        @Guidelines				[nvarchar](max),
        @Requirements			[nvarchar](max),
        @ProhibitedItems		[nvarchar](max),
        @StorageRequirements	[nvarchar](500),
        @ExpirationInfo			[nvarchar](500),
        @ContactInfo			[nvarchar](500),
        @DownloadURL			[nvarchar](500),
        @DisplayOrder			[int],
        @UpdatedBy				[nvarchar](50)
    )
AS
BEGIN
    INSERT INTO [dbo].[DonationRequirement] 
    (
        [RequirementID],
        [Category],
        [Title],
        [Description],
        [Guidelines],
        [Requirements],
        [ProhibitedItems],
        [StorageRequirements],
        [ExpirationInfo],
        [ContactInfo],
        [DownloadURL],
        [DisplayOrder],
        [UpdatedBy]
    )
    VALUES 
    (
        @RequirementID,
        @Category,
        @Title,
        @Description,
        @Guidelines,
        @Requirements,
        @ProhibitedItems,
        @StorageRequirements,
        @ExpirationInfo,
        @ContactInfo,
        @DownloadURL,
        @DisplayOrder,
        @UpdatedBy
    )
    
    SELECT @RequirementID AS RequirementID
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
    The update procedure for donation requirement records.

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
    Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_donation_requirement'
GO
CREATE PROCEDURE [dbo].[sp_update_donation_requirement]
    (
        @RequirementID			[nvarchar](50),
        @Category				[nvarchar](100),
        @Title					[nvarchar](200),
        @Description			[nvarchar](max),
        @Guidelines				[nvarchar](max),
        @Requirements			[nvarchar](max),
        @ProhibitedItems		[nvarchar](max),
        @StorageRequirements	[nvarchar](500),
        @ExpirationInfo			[nvarchar](500),
        @ContactInfo			[nvarchar](500),
        @DownloadURL			[nvarchar](500),
        @DisplayOrder			[int],
        @IsActive				[bit],
        @UpdatedBy				[nvarchar](50)
    )
AS
BEGIN
    UPDATE [dbo].[DonationRequirement]
    SET [Category] = @Category,
        [Title] = @Title,
        [Description] = @Description,
        [Guidelines] = @Guidelines,
        [Requirements] = @Requirements,
        [ProhibitedItems] = @ProhibitedItems,
        [StorageRequirements] = @StorageRequirements,
        [ExpirationInfo] = @ExpirationInfo,
        [ContactInfo] = @ContactInfo,
        [DownloadURL] = @DownloadURL,
        [DisplayOrder] = @DisplayOrder,
        [IsActive] = @IsActive,
        [UpdatedAt] = GETDATE(),
        [UpdatedBy] = @UpdatedBy
    WHERE [RequirementID] = @RequirementID
    
    SELECT @@ROWCOUNT AS RowsAffected
END
GO

/*
<Summary>
Creator: Yahya Halim

Created:
03/08/2026

Summary:
    The delete procedure for donation requirement records (soft delete).

Last Updated By: Yahya Halim

Last Updated:
03/08/2026

What Was Changed:
    Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_donation_requirement'
GO
CREATE PROCEDURE [dbo].[sp_delete_donation_requirement]
    (
        @RequirementID [nvarchar](50)
    )
AS
BEGIN
    UPDATE [dbo].[DonationRequirement]
    SET [IsActive] = 0,
        [UpdatedAt] = GETDATE()
    WHERE [RequirementID] = @RequirementID
    
    SELECT @@ROWCOUNT AS RowsAffected
END
GO

print '' print '*** Ending Yahya Halim scripts for Donation Requirements'
GO


