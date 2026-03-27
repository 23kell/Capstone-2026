USE [communityDb]


/* 
<summary>
Creator: 			Emilia Keller
Created: 			01/27/2026     
Summary: 			Creation for Location Table
Last Updated By: 	Emilia Keller
Last Updated: 		01/27/2026
What Was Changed: 	Initial Creation
</summary>
*/
print'' print '*** Beginning Emilia Keller '
GO

print'' print '*** Creating Location Table'

CREATE TABLE [dbo].[Location] (
	[LocationID]			[int] IDENTITY(10000, 1) 		NOT NULL,
	[City]					[nvarchar](60)					NOT NULL,
	[USState]				[char](2)						NOT NULL,
	[ZipCode]				[int]							NOT NULL,
	[Address]				[nvarchar](100)					NOT NULL,
	CONSTRAINT [pk_LocationID] PRIMARY KEY([LocationID] ASC)

)
GO

/* 
<summary>
Creator: 			Emilia Keller
Created: 			01/27/2026     
Summary: 			Creation for ServiceList Table
Last Updated By: 	Emilia Keller
Last Updated: 		01/30/2026
What Was Changed: 	Removed unneeded field RedirectLink
</summary>
*/ 
print'' print '*** Creating ServiceList Table'
GO

CREATE TABLE [dbo].[ServiceList] (
	[ServiceListID]			[int] IDENTITY(10000, 1) 		NOT NULL,
	[LocationID]			[int]							NULL,
	[ServiceName]			[nvarchar](250)					NOT NULL,
	[ServiceDescription]	[nvarchar](400)					NOT NULL,
	[ListingRequirements]	[nvarchar](400)					NOT NULL,
	[WebsiteLink]			[nvarchar](250)					NOT NULL,
	[Email]					[nvarchar](100)					NULL,
	[Phone]					[nvarchar](20)					NULL,
	[GeneralAvailability]	[nvarchar](400)					NOT NULL,
	[Active]				[bit]							NOT NULL DEFAULT 1,
	CONSTRAINT [pk_servicelistID] PRIMARY KEY([ServiceListID] ASC),
	CONSTRAINT [fk_servicelist_locationid] FOREIGN KEY([LocationID])
			REFERENCES [Location]([LocationID])
)
GO