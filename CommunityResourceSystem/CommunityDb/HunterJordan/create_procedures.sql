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
Last Updated:		2026-04-01
What Was Changed:	Changed Return SCOPE_IDENTITY
					to SELECT SCOPE_IDENTITY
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
		SELECT SCOPE_IDENTITY();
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
Last Updated:		2026-04-01
What Was Changed:	Changed Return SCOPE_IDENTITY
					to SELECT SCOPE_IDENTITY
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
		SELECT SCOPE_IDENTITY();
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
Created:			2026-04-01
Summary:			Reactivates a PerishableLocation record
Last Updated By:	Hunter Jordan
Last Updated:		2026-04-01
What Was Changed:	Initial Creation	
</Summary>
*/
print '' print '*** creating sp_reactivate_perishable_location ***'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_perishable_location]
(
	@PerishableLocationID		[int]
)
AS
	BEGIN
		UPDATE 	[PerishableLocation]
		SET		[Active] = 1
		WHERE	[PerishableLocationID] = @PerishableLocationID
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-04-01
Summary:			Deactivates a ItemLocation record
Last Updated By:	Hunter Jordan
Last Updated:		2026-04-01
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_reactivate_item_location ***'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_item_location]
(
	@ItemLocationID		[int]
)
AS
	BEGIN
		UPDATE 	[ItemLocation]
		SET		[Active] = 1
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

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-16
Summary:			Returns fields used to display a 
					card about an AppointmentService with pagination
					for a specific provider
Last Updated By:	Hunter Jordan
Last Updated:		2026-03-31
What Was Changed:	Added ProviderID to the select statement
</Summary>
*/
print '' print '*** creating sp_select_appointment_service_by_provider_paginated ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_service_by_provider_paginated]
(
	@ProviderID			[nvarchar](50),
	@Status				[nvarchar](50) = NULL,
	@ServiceType		[nvarchar](100) = NULL,
	@PageNumber			[int] = 1,
	@PageSize			[int] = 20
)
AS
	BEGIN	
		SELECT	/*AppointmentServiceVM Fields*/
				[AppointmentService].[AppointmentSlotID],
				[AppointmentService].[ProviderID],
				[AppointmentService].[ServiceName],
				[ServiceProvider].[OrganizationName],
				[AppointmentService].[ServiceDescription],
				[AppointmentService].[SlotDate],
				[AppointmentService].[SlotTime],
				[AppointmentService].[StreetAddress],
				[AppointmentService].[City],
				[AppointmentService].[State],
				[AppointmentService].[ZipCode],
				[AppointmentService].[DurationMinutes],
				[AppointmentService].[Status],
				[AppointmentService].[Active],
				
				/*PaginatedList Components*/
				COUNT([AppointmentSlotID]) OVER() AS TotalCount,
				@PageNumber AS PageNumber, 
				@PageSize AS PageSize,
				CEILING(1.0 *  COUNT([AppointmentSlotID]) OVER() / @PageSize) AS TotalPages
				
		FROM	[AppointmentService] JOIN [ServiceProvider]
					ON [AppointmentService].[ProviderID] = [ServiceProvider].[ProviderID]
		WHERE	[AppointmentService].[ProviderID] = @ProviderID
			AND (@Status IS NULL OR [Status] = @Status)
			AND (@ServiceType IS NULL OR [AppointmentService].[ServiceType] = @ServiceType)

		/*Pagination*/
		ORDER BY [SlotDate] DESC
		OFFSET	@PageSize * (@PageNumber - 1) ROWS
		FETCH NEXT @PageSize ROWS ONLY;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-16
Summary:			Returns all distinct servicetypes
					an appointment provider has
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-16
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_appointment_service_types_by_providerid ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_service_types_by_providerid]
(
	@ProviderID			[nvarchar](50)
)
AS
	BEGIN	
		SELECT DISTINCT	[ServiceType]
		FROM			[AppointmentService]
		WHERE			[ProviderID] = @ProviderID
		ORDER BY		[ServiceType] DESC;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-16
Summary:			Returns all distinct servicetypes
					an appointment provider has
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-16
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_appointment_service_statuses ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_service_statuses]
AS
	BEGIN	
		SELECT DISTINCT	[Status]
		FROM			[AppointmentService]
		ORDER BY		[Status] DESC;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-17
Summary:			Returns all fields from AppointmentService
					Where the IDs match
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-25
What Was Changed:	Updated the select statement to return the new
					Location, Audit, and Booking fields
</Summary>
*/
print '' print '*** creating sp_select_appointment_service_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_service_by_id]
(
	@AppointmentSlotID	[int]
)
AS
	BEGIN
		SELECT	[AppointmentSlotID],
				[ProviderID],
				[ServiceName],
				[ServiceDescription],
				[SlotDate],
				[SlotTime],
				[DurationMinutes],
				[ServiceType],
				[Capacity],
				[BookedCount],
				[Status],
				[StreetAddress],
				[City],
				[State],
				[ZipCode],
				[Phone],
				[Email],
				[Website],
				[ServiceSpecialties],
				[Requirements],
				[BeforeInstructions],
				[DuringInstructions],
				[AfterInstructions],
				[OnlineBooking],
				[PhoneCheckIn],
				[OnlineQueueSystem],
				[AdvanceNotice],
				[SpecialRequirements],
				[DeactivationReason],
				[DeactivationNotes],
				[DeactivationTiming],
				[ModificationReason],
				[Active],
				[CreatedAt],
				[UpdatedAt],
				[DeactivatedAt]
		FROM 	[AppointmentService]
		WHERE	[AppointmentSlotID] = @AppointmentSlotID;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-17
Summary:			Returns the AppointmentServices
					that have the same service type,
					are Available and the date hasn't past
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-17
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_related_appointment_services ***'
GO
CREATE PROCEDURE [dbo].[sp_select_related_appointment_services]
(
	@ServiceType		[nvarchar](100),
	@AppointmentSlotID	[int]
)
AS
	BEGIN
		SELECT	[AppointmentService].[AppointmentSlotID],
				[AppointmentService].[ServiceName],
				[AppointmentService].[ServiceType],
				[AppointmentService].[SlotDate],
				[ServiceProvider].[OrganizationName]
		FROM	[AppointmentService] JOIN [ServiceProvider] 
					ON [AppointmentService].[ProviderID] = [ServiceProvider].[ProviderID]
		WHERE	[Status] = 'Available'
			AND [AppointmentService].[ServiceType] = @ServiceType
			AND [SlotDate] >=  GETDATE()
			AND	[AppointmentService].[Active] = 1
			AND [AppointmentSlotID] != @AppointmentSlotID
		ORDER BY [SlotDate] DESC
		OFFSET 0 ROWS
		FETCH NEXT 3 ROWS ONLY;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-26
Summary:			Returns all distinct servicetypes
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-26
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_select_appointment_service_types ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_service_types]
AS
	BEGIN
		SELECT DISTINCT	[ServiceType]
		FROM			[AppointmentService]
		ORDER BY		[ServiceType] DESC;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-27
Summary:			Inserts a new Appointment Service to
					AppointmentService
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-27
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_insert_appointment_service ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_appointment_service]
(
	@ProviderID					[nvarchar](50),
	@ServiceName				[nvarchar](100),
	@ServiceDescription			[nvarchar](2000),
	@SlotDate					[date],
	@SlotTime					[time],
	@DurationMinutes			[int],
	@ServiceType				[nvarchar](100),
	@Capacity					[int],
	@BookedCount				[int],
	@StreetAddress				[nvarchar](500),
	@City						[nvarchar](100),
	@State						[nvarchar](50),
	@ZipCode					[nvarchar](15),
	@Phone						[nvarchar](15),
	@Email						[nvarchar](250),
	@Website					[nvarchar](250),
	@ServiceSpecialties			[nvarchar](2000),
	@Requirements				[nvarchar](2000),
	@BeforeInstructions			[nvarchar](2000),
	@DuringInstructions			[nvarchar](2000),
	@AfterInstructions			[nvarchar](2000),
	@OnlineBooking				[bit],
	@PhoneCheckIn				[bit],
	@OnlineQueueSystem			[bit],
	@AdvanceNotice				[nvarchar](500),
	@SpecialRequirements		[nvarchar](2000)
)
AS
	BEGIN
		INSERT INTO	[AppointmentService]
			([ProviderID],[ServiceName],[ServiceDescription],[SlotDate],[SlotTime],
			 [DurationMinutes],[ServiceType],[Capacity],[BookedCount],[StreetAddress],
			 [City],[State],[ZipCode],[Phone],[Email],
			 [Website],[ServiceSpecialties],[Requirements],[BeforeInstructions],[DuringInstructions],
			 [AfterInstructions],[OnlineBooking],[PhoneCheckIn],[OnlineQueueSystem],[AdvanceNotice],
			 [SpecialRequirements],[DeactivationReason],[DeactivationNotes],[DeactivationTiming],[ModificationReason],
			 [DeactivatedAt])
		VALUES
			(@ProviderID,@ServiceName,@ServiceDescription,@SlotDate,@SlotTime,
			 @DurationMinutes,@ServiceType,@Capacity,@BookedCount,@StreetAddress,
			 @City,@State,@ZipCode,@Phone,@Email,
			 @Website,@ServiceSpecialties,@Requirements,@BeforeInstructions,@DuringInstructions,
			 @AfterInstructions,@OnlineBooking,@PhoneCheckIn,@OnlineQueueSystem,@AdvanceNotice,
			 @SpecialRequirements, NULL,NULL,NULL,NULL,NULL);
		SELECT SCOPE_IDENTITY();
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-03-03
Summary:			Updates an Appointment Service
Last Updated By:	Hunter Jordan
Last Updated:		2026-03-03
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_update_appointment_service ***'
GO
CREATE PROCEDURE [dbo].[sp_update_appointment_service]
(
	@AppointmentSlotID		[int],
	@ProviderID				[nvarchar](50),
	@OldServiceName			[nvarchar](100),
	@OldServiceType			[nvarchar](100),
	@OldSlotDate				[date],
	@OldSlotTime				[time],
	
	@NewServiceName				[nvarchar](100),
	@NewServiceDescription		[nvarchar](2000),
	@NewSlotDate				[date],
	@NewSlotTime				[time],
	@NewDurationMinutes			[int],
	@NewServiceType				[nvarchar](100),
	@NewCapacity				[int],
	@NewBookedCount				[int],
	@NewStatus					[nvarchar](50),
	@NewStreetAddress			[nvarchar](500),
	@NewCity					[nvarchar](100),
	@NewState					[nvarchar](50),
	@NewZipCode					[nvarchar](15),
	@NewPhone					[nvarchar](15),
	@NewEmail					[nvarchar](250),
	@NewWebsite					[nvarchar](250),
	@NewServiceSpecialties		[nvarchar](2000),
	@NewRequirements			[nvarchar](2000),
	@NewBeforeInstructions		[nvarchar](2000),
	@NewDuringInstructions		[nvarchar](2000),
	@NewAfterInstructions		[nvarchar](2000),
	@NewOnlineBooking			[bit],
	@NewPhoneCheckIn			[bit],
	@NewOnlineQueueSystem		[bit],
	@NewAdvanceNotice			[nvarchar](500),
	@NewSpecialRequirements		[nvarchar](2000),
	@NewModificationReason		[nvarchar](2000)
)
AS
	BEGIN
		UPDATE	[dbo].[AppointmentService]
		SET		[ServiceName] = @NewServiceName,
				[ServiceDescription]	 = @NewServiceDescription,
				[SlotDate]				 = @NewSlotDate,
				[SlotTime]				 = @NewSlotTime,
				[DurationMinutes]		 = @NewDurationMinutes,
				[ServiceType]			 = @NewServiceType,
				[Capacity]				 = @NewCapacity,
				[BookedCount]			 = @NewBookedCount,
				[Status]				 = @NewStatus,
				[StreetAddress]			 = @NewStreetAddress,
				[City]					 = @NewCity,
				[State]					 = @NewState,
				[ZipCode]				 = @NewZipCode,
				[Phone]					 = @NewPhone,
				[Email]					 = @NewEmail,
				[Website]				 = @NewWebsite,
				[ServiceSpecialties]	 = @NewServiceSpecialties,
				[Requirements]			 = @NewRequirements,
				[BeforeInstructions]	 = @NewBeforeInstructions,
				[DuringInstructions]	 = @NewDuringInstructions,
				[AfterInstructions]		 = @NewAfterInstructions,
				[OnlineBooking]			 = @NewOnlineBooking,
				[PhoneCheckIn]			 = @NewPhoneCheckIn,
				[OnlineQueueSystem]		 = @NewOnlineQueueSystem,
				[AdvanceNotice]			 = @NewAdvanceNotice,
				[SpecialRequirements]	 = @NewSpecialRequirements,
				[ModificationReason]	 = @NewModificationReason,
				[UpdatedAt]				 = GETDATE()
		WHERE	[AppointmentSlotID] = @AppointmentSlotID
			AND	[ProviderID] = @ProviderID
			AND	[ServiceName] = @OldServiceName
			AND	[ServiceType] = @OldServiceType
			AND	[SlotDate] = @OldSlotDate
			AND	[SlotTime] = @OldSlotTime
			
		RETURN @@ROWCOUNT;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-03-03
Summary:			Deactivates an Appointment Service
					at the AppointmentSlotID
Last Updated By:	Hunter Jordan
Last Updated:		2026-03-03
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_deactivate_appointment_service ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_appointment_service]
(
	@AppointmentSlotID      [nvarchar](50),
    @DeactivationReason     [nvarchar](100),
    @DeactivationNotes      [nvarchar](2000)	= NULL,
    @DeactivationTiming     [nvarchar](50)		= 'Immediate'
)
AS
	BEGIN
		UPDATE	[dbo].[AppointmentService]
		SET		[Active] = 0,
				[Status] = 'Inactive',
				[DeactivationReason] = @DeactivationReason,
				[DeactivationNotes] = @DeactivationNotes,
				[DeactivationTiming] = @DeactivationTiming,
				[DeactivatedAt] = GETDATE()
		WHERE	[AppointmentSlotID] = @AppointmentSlotID
			AND	[Active] = 1;
			
		RETURN @@ROWCOUNT;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-03-03
Summary:			Reactivates an Appointment Service
					at the AppointmentSlotID
Last Updated By:	Hunter Jordan
Last Updated:		2026-03-03
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating sp_reactivate_appointment_service ***'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_appointment_service]
(
	@AppointmentSlotID      [nvarchar](50)
)
AS
	BEGIN
		UPDATE	[dbo].[AppointmentService]
		SET		[Active] = 1,
				[Status] = 'Available',
				[DeactivationReason] = NULL,
				[DeactivationNotes] = NULL,
				[DeactivationTiming] = NULL,
				[DeactivatedAt] = NULL,
				[UpdatedAt] = GETDATE()
		WHERE	[AppointmentSlotID] = @AppointmentSlotID
			AND	[Active] = 0;
			
		RETURN @@ROWCOUNT;
	END
GO


/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-03-23
Summary:			Returns fields used to display a 
					card about an AppointmentService with pagination
					for all providers
Last Updated By:	Hunter Jordan
Last Updated:		2026-03-31
What Was Changed:	Added ProviderID to the select statement
</Summary>
*/
print '' print '*** creating sp_select_appointment_services_paginated ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_services_paginated]
(
	@Status				[nvarchar](50) = NULL,
	@ServiceType		[nvarchar](100) = NULL,
	@PageNumber			[int] = 1,
	@PageSize			[int] = 20
)
AS
	BEGIN	
		SELECT	/*AppointmentServiceVM Fields*/
				[AppointmentService].[AppointmentSlotID],
				[AppointmentService].[ProviderID],
				[AppointmentService].[ServiceName],
				[ServiceProvider].[OrganizationName],
				[AppointmentService].[ServiceDescription],
				[AppointmentService].[SlotDate],
				[AppointmentService].[SlotTime],
				[AppointmentService].[StreetAddress],
				[AppointmentService].[City],
				[AppointmentService].[State],
				[AppointmentService].[ZipCode],
				[AppointmentService].[DurationMinutes],
				[AppointmentService].[Status],
				[AppointmentService].[Active],
				
				/*PaginatedList Components*/
				COUNT([AppointmentSlotID]) OVER() AS TotalCount,
				@PageNumber AS PageNumber, 
				@PageSize AS PageSize,
				CEILING(1.0 *  COUNT([AppointmentSlotID]) OVER() / @PageSize) AS TotalPages
				
		FROM	[AppointmentService] JOIN [ServiceProvider]
					ON [AppointmentService].[ProviderID] = [ServiceProvider].[ProviderID]
		WHERE	(@Status IS NULL OR [Status] = @Status)
			AND (@ServiceType IS NULL OR [AppointmentService].[ServiceType] = @ServiceType)

		/*Pagination*/
		ORDER BY [SlotDate] DESC
		OFFSET	@PageSize * (@PageNumber - 1) ROWS
		FETCH NEXT @PageSize ROWS ONLY;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-04-01
Summary:			Returns fields from the ItemLocation
					table where the ids match
Last Updated By:	Hunter Jordan
Last Updated:		2026-04-01
What Was Changed:	Inital Creation
</Summary>
*/
print '' print '*** creating sp_select_item_location_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_item_location_by_id]
(
	@ItemLocationID		[int]
)
AS
	BEGIN
			SELECT	[ItemLocation].[ItemLocationID],[ItemLocation].[ItemLocationTypeID],
					[ItemLocation].[IsFull],[ItemLocation].[StorageSize],
					[ItemLocation].[MaxWeight],[ItemLocation].[Active],
					
					[Item].[ItemID],[Item].[Weight],[Item].[QtyOnHand]
					
			FROM	[ItemLocation] LEFT JOIN [Item] ON [ItemLocation].[ItemLocationID] =  [Item].[ItemLocationID]
			WHERE	[ItemLocation].[ItemLocationID] = @ItemLocationID
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-04-01
Summary:			Returns fields from the PerishableLocation
					table where the ids match
Last Updated By:	Edward McKeown
Last Updated:		04/30/2026
What Was Changed:	Fixed duplicate temperature log entries on the Details page
					for locations with multiple PerishableBatch rows. The previous
					version produced a Cartesian product of (batches x templogs)
					in a single result set, causing the C# accessor to add each
					temp log once per batch. Now returns two separate result sets:
					(1) location and batch info, (2) temp log history. No tables,
					no columns, and no parameters were changed.
</Summary>
*/
print '' print '*** creating sp_select_perishable_location_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_location_by_id]
(
	@PerishableLocationID		[int]
)
AS
	BEGIN
			-- Result set 1: location info + batch info
			SELECT	[PerishableLocation].[PerishableLocationID],[PerishableLocation].[PerishableLocationTypeID],
					[PerishableLocation].[IsFull],[PerishableLocation].[MaxWeight],
					[PerishableLocation].[StorageSize],[PerishableLocation].[Active],
					
					[PerishableBatch].[PerishableItemTypeID],[PerishableBatch].[ItemCount],
					[PerishableBatch].[Weight],[PerishableBatch].[ExpirationDate]
					
			FROM	[PerishableLocation] LEFT JOIN [PerishableBatch] ON 
							[PerishableLocation].[PerishableLocationID] = [PerishableBatch].[PerishableLocationID]
			WHERE	[PerishableLocation].[PerishableLocationID] = @PerishableLocationID
 
			-- Result set 2: temp log history (independent of batches)
			SELECT	[TempLog].[Temperature]
			FROM	[TempLog]
			WHERE	[TempLog].[PerishableLocationID] = @PerishableLocationID
			ORDER BY [TempLog].[LoggedTime] ASC
	END
GO
 

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-04-10
Summary:			Returns all fields for a PerishableBatch
Last Updated By:	Hunter Jordan
Last Updated:		2026-04-10
What Was Changed:	Inital Creation
</Summary>
*/
print '' print '*** creating sp_select_perishable_batch_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_batch_by_id]
(
	@PerishableBatchID			[int]
)
AS
	BEGIN
			SELECT	[PerishableBatch].[PerishableBatchID],[PerishableBatch].[PerishableItemTypeID],
					[PerishableLocationID],[ItemCount],[PerishableBatch].[Description],[ExpirationDate],
					[DateObtained],[Weight],[Fragile],[Active],
					
					[CorrectTemperature],[PerishableItemTypeImage],
					[NutritionLabelImage]

			FROM	[PerishableBatch] JOIN [PerishableItemType]
				ON [PerishableBatch].[PerishableItemTypeID] = [PerishableItemType].[PerishableItemTypeID]
			WHERE	[PerishableBatch].[PerishableBatchID] = @PerishableBatchID;
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-04-10
Summary:			Insert a new record for PerishableBatch
Last Updated By:	Hunter Jordan
Last Updated:		2026-04-10
What Was Changed:	Inital Creation
<Summary>
*/
print '' print '*** creating sp_insert_perishable_batch ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_perishable_batch]
	(
		@PerishableLocationID	[int],	
		@PerishableItemTypeID	[nvarchar](100),
		@ItemCount				[int],			
		@Description			[nvarchar](100),	
		@ExpirationDate			[datetime],		
		@Weight					[decimal](9,2),	
		@Fragile				[bit]			
	)
AS
	BEGIN
		INSERT INTO [dbo].[PerishableBatch]
			([PerishableLocationID],[ItemCount],[Description],
			[PerishableItemTypeID],[ExpirationDate],[Weight],[Fragile])
		VALUES
			(@PerishableLocationID,@ItemCount,@Description,
			 @PerishableItemTypeID,@ExpirationDate,@Weight,@Fragile)
		SELECT SCOPE_IDENTITY();
	END
GO

/*
<Summary>
Creator: 			Hunter Jordan
Created:			2026-02-02
Summary:			Update a record a PerishableBatch at PerishableBatchID
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-03
What Was Changed:	Added Active parameter		
</Summary>
*/
print '' print '*** creating sp_update_perishable_batch ***'
GO
CREATE PROCEDURE [dbo].[sp_update_perishable_batch]
(
	@PerishableBatchID			[int],			
	@PerishableItemTypeID		[nvarchar](100),	
	@PerishableLocationID		[int],			
	@ItemCount					[int],			
	@Description				[nvarchar](100),	
	@ExpirationDate				[datetime],		
	@DateObtained				[datetime],		
	@Weight						[decimal](9,2),	
	@Fragile					[bit],			
	@Active						[bit]			
)
AS
	BEGIN
		UPDATE 	[dbo].[PerishableBatch]
		SET 	[PerishableItemTypeID] = @PerishableItemTypeID,
				[PerishableLocationID] = @PerishableLocationID,
				[ItemCount] = @ItemCount,
				[Description] = @Description,
				[ExpirationDate] = @ExpirationDate,
				[DateObtained] = @DateObtained,
				[Weight] = @Weight,
				[Fragile] = @Fragile,
				[Active] = @Active
				
		WHERE 	[PerishableBatchID] = @PerishableBatchID
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-04-13
Summary:			Returns all PerishableItemTypeIDs
Last Updated By:	Hunter Jordan
Last Updated:		2026-04-13
What Was Changed:	Inital Creation
</Summary>
*/
print '' print '*** creating sp_select_perishable_item_type_ids ***'
GO
CREATE PROCEDURE [dbo].[sp_select_perishable_item_type_ids]
AS
	BEGIN
			SELECT	[PerishableItemTypeID]
			FROM	[PerishableItemType]
	END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			2026-04-24
Summary:			Deactivates a PerishableBatch 
Last Updated By:	Ryan VandenBerg
Last Updated:		2026-04-24
What Was Changed:	Inital Creation
</Summary>
*/
print '' print '*** creating sp_deactivate_perishable_batch ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_perishable_batch]
(
	@PerishableBatchID		int
)
AS
	BEGIN
		UPDATE [dbo].[PerishableBatch]
		SET	[Active] = 0
		WHERE [PerishableBatchID] = @PerishableBatchID
		
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			2026-04-24
Summary:			Deactivates a PerishableBatch 
Last Updated By:	Ryan VandenBerg
Last Updated:		2026-04-24
What Was Changed:	Inital Creation
</Summary>
*/
print '' print '*** creating sp_reactivate_perishable_batch ***'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_perishable_batch]
(
	@PerishableBatchID		int
)
AS
	BEGIN
		UPDATE [dbo].[PerishableBatch]
		SET	[Active] = 1
		WHERE [PerishableBatchID] = @PerishableBatchID
		
		RETURN @@ROWCOUNT
	END
GO

print '' print 'End Hunter Jordan'