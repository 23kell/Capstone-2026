USE [communityDb]
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
1/25/2026

Summary:
	The stored procedure used to insert all non-default data into the Meeting table.

Last Updated By: Lawson Brandenburg

Last Updated:
1/29/2026

What Was Changed: Added missing fields of Limitation and MeetingCapacity to stored procedure.

<Summary>
 */
print '' print '*** Making sp_insert_meeting'
GO
CREATE PROCEDURE [dbo].[sp_insert_meeting](
@MeetingName			[NVARCHAR](50),
@MeetingType 			[NVARCHAR](50),
@MeetingDescription		[NVARCHAR](255),
@MeetingAddress 		[NVARCHAR](255),
@MeetingFrequency 		[NVARCHAR](50),
@StartTime 				[TIME],
@EndTime 				[TIME],
@MeetingCapacity		[INT],
@MeetingDay 			[NVARCHAR](20),
@Limitation				[NVARCHAR](50),
@SponsorID 				[INT],
@Notes					[NVARCHAR](255)
)
AS
BEGIN
	INSERT INTO [dbo].[Meeting]
	([MeetingName],[MeetingType], [MeetingDescription],[MeetingAddress], [MeetingFrequency], [StartTime], [EndTime], [MeetingDay], [MaxCapacity], [Limitation], [MeetingSponsorID], [Notes])
	VALUES (@MeetingName,@MeetingType, @MeetingDescription, @MeetingAddress, @MeetingFrequency, @StartTime, @EndTime, @MeetingDay, @MeetingCapacity, @Limitation, @SponsorID, @Notes)
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/6/2026

Summary:
	The stored procedure for grabbing all meeting types that currently exist.

Last Updated By: Lawson Brandenburg

Last Updated:
2/6/2026

<Summary>
 */
print '' print '*** making sp_select_all_meetingtypes'
GO
CREATE PROCEDURE [dbo].[sp_select_all_meetingtypes] 
AS 
BEGIN
	SELECT [MeetingType]
	FROM [MeetingType]
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/8/2026

Summary:
	The stored procedure for getting a specific meeting by its ID.

Last Updated By: Cooper Wilson

Last Updated:
4/10/2026
Summary: Now retrieving CreatedAt, UpdatedAt, and Active as well
<Summary>
 */
print '' print '*** making sp_select_a_meeting_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_a_meeting_by_id] (
	@MeetingID	[int]
)
AS 
BEGIN
	SELECT [MeetingID]		   , [MeetingName]		   , [MeetingDescription]		   , [MeetingAddress]		   , [MeetingFrequency]		   , [StartTime]		   , [EndTime]		   , [MeetingDay]		   , [MaxCapacity]		   , [Limitation]		   , [MeetingSponsorID]		   , [Notes]		   , [MeetingType]
		   , [CreatedAt]
		   , [UpdatedAt]
		   , [Active]
	FROM [Meeting]
	WHERE [MeetingID] = @MeetingID
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/9/2026

Summary:
	The stored procedure for deactivating a specific meeting by its ID.

Last Updated By: Lawson Brandenburg

Last Updated:
2/9/2026

<Summary>
 */
print '' print '*** making sp_deactivate_meeting_by_id'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_meeting_by_id] (
	@MeetingID	[int]
)
AS 
BEGIN
	UPDATE [dbo].[Meeting]
	SET [Active] = 0
	WHERE @MeetingID = [MeetingID]
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/22/2026

Summary:
	The stored procedure for getting all restrictions from a provider if they are active or inactive.

Last Updated By: Lawson Brandenburg

Last Updated:
2/22/2026

<Summary>
 */
print '' print '*** making sp_select_all_restrictions_by_active'
GO
CREATE PROCEDURE [dbo].[sp_select_all_restrictions_by_active](
	@ProviderID		[nvarchar](50),
	@Active			[bit]
)
AS
BEGIN
	SELECT [RestrictionID], [GivenName], [FamilyName], [Restriction].[UserID], [RestrictionType], [RestrictionReason], [RestrictionDuration], [Restriction].[CreatedAt], [Active], [AdditionalNotes]
	FROM [Restriction] JOIN [User] ON [User].[UserID] = [Restriction].[UserID]
	WHERE [Active] = @Active
	AND [ProviderID] = @ProviderID
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/24/2026

Summary:
	The stored procedure for selecting a specific restriction by its id.

Last Updated By: Lawson Brandenburg

Last Updated:
2/24/2026

<Summary>
 */
print '' print '*** making sp_select_a_restriction_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_a_restriction_by_id](
	@RestrictionID		[int]
)
AS
BEGIN
	SELECT [GivenName], [FamilyName], [Restriction].[UserID], [OrganizationName], [RestrictionType], [RestrictionReason], [RestrictionDuration], [Restriction].[CreatedAt], [Restriction].[Active], [AdditionalNotes]
	FROM [Restriction] JOIN [User] ON [User].[UserID] = [Restriction].[UserID] JOIN [ServiceProvider] ON [ServiceProvider].[ProviderID] = [Restriction].[ProviderID]
	WHERE [RestrictionID] = @RestrictionID
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/26/2026

Summary:
	The stored procedure for selecting all restrictions on a given user.

Last Updated By: Lawson Brandenburg

Last Updated:
2/26/2026

<Summary>
 */
print '' print '*** making sp_select_all_restrictions_by_user'
GO
CREATE PROCEDURE [dbo].[sp_select_all_restrictions_by_user](
	@UserID		[nvarchar](50),
	@Active		[bit]
)
AS
BEGIN
	SELECT [ProviderID], [RestrictionType]
	FROM [Restriction] JOIN [User] ON [User].[UserID] = [Restriction].[UserID]
	WHERE [Restriction].[UserID] = @UserID
	AND [Restriction].[Active] = @Active
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/28/2026

Summary:
	The stored procedure for creating a new restriction record.

Last Updated By: Lawson Brandenburg

Last Updated:
2/28/2026

<Summary>
 */
print '' print '*** making sp_create_new_provider_restriction'
GO
CREATE PROCEDURE [dbo].[sp_create_new_provider_restriction](
	@ProviderID				[nvarchar](50),
	@UserID					[nvarchar](50),
	@RestrictionType		[nvarchar](50),
	@RestrictionReason		[text],
	@RestrictionDuration	[datetime],
	@AdditionalNotes		[text]
)
AS
BEGIN
	INSERT INTO [dbo].[Restriction]
	([ProviderID],[UserID],[RestrictionType],[RestrictionReason],[RestrictionDuration],[AdditionalNotes])
	VALUES (@ProviderID, @UserID, @RestrictionType, @RestrictionReason, @RestrictionDuration, @AdditionalNotes)
	RETURN SCOPE_IDENTITY()
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
3/01/2026

Summary:
	The stored procedure for modifying a given restriction.

Last Updated By: Lawson Brandenburg

Last Updated:
3/01/2026

<Summary>
 */
print '' print '*** making sp_update_provider_restriction'
GO
	CREATE PROCEDURE [dbo].[sp_update_provider_restriction](
	@RestrictionID			[int],
	@RestrictionType		[nvarchar](50),
	@RestrictionReason		[text],
	@RestrictionDuration	[datetime],
	@AdditionalNotes		[text]
)
AS
BEGIN
	UPDATE [dbo].[Restriction]
	SET
	[RestrictionType] = @RestrictionType,
	[RestrictionReason] = @RestrictionReason,
	[RestrictionDuration] = @RestrictionDuration,
	[AdditionalNotes] = @AdditionalNotes,
	[UpdatedAt] = GETDATE()
	WHERE
	[RestrictionID] = @RestrictionID
	
	RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
3/01/2026

Summary:
	The stored procedure for deactivating a given provider restriction.

Last Updated By: Lawson Brandenburg

Last Updated:
3/01/2026

<Summary>
 */
print '' print '*** making sp_deactivate_provider_restriction'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_provider_restriction](
	@RestrictionID	[int]
)
AS
BEGIN
	UPDATE [dbo].[Restriction]
	SET [Active] = 0,
	[UpdatedAt] = GETDATE()
	WHERE
	[RestrictionID] = @RestrictionID
	
	RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
3/02/2026

Summary:
	The stored procedure for selecting a filtered list of provider restrictions.

Last Updated By: Lawson Brandenburg

Last Updated:
3/02/2026

<Summary>
 */
print '' print '*** making sp_get_filtered_list_of_provider_restrictions'
GO
CREATE PROCEDURE [dbo].[sp_get_filtered_list_of_provider_restrictions](
	@RestrictionType	[nvarchar](50),
	@Active				[bit],
	@StartDate			[datetime],
	@EndDate			[datetime],
	@ProviderID			[nvarchar](50)
)
AS
BEGIN
	SELECT [RestrictionID], [GivenName], [FamilyName], [Restriction].[UserID], [RestrictionType], [RestrictionReason], [RestrictionDuration], [Restriction].[CreatedAt], [Active], [AdditionalNotes]
	FROM [Restriction] JOIN [User] ON [User].[UserID] = [Restriction].[UserID]
	WHERE (@Active IS NULL OR [Active] = @Active)
	AND [ProviderID] = @ProviderID
	AND (@RestrictionType IS NULL OR [RestrictionType] = @RestrictionType)
	AND (@StartDate IS NULL OR [RestrictionDuration] >= @StartDate)
	AND (@EndDate IS NULL OR [RestrictionDuration] <= @EndDate)
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
3/03/2026

Summary:
	The stored procedure for selecting a filtered list of provider restrictions.

Last Updated By: Lawson Brandenburg

Last Updated:
3/03/2026

<Summary>
 */
print '' print '*** making sp_get_all_expired_restrictions'
GO
CREATE PROCEDURE [dbo].[sp_get_all_expired_restrictions]
AS
BEGIN
	SELECT [RestrictionID]
	FROM [Restriction]
	WHERE [Active] = 1
	AND [RestrictionDuration] <= GETDATE()
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/23/2026

Summary:
	The stored procedure for selecting all restriction types.

Last Updated By: Lawson Brandenburg

Last Updated:
2/23/2026

<Summary>
 */
print '' print '*** making sp_select_all_restriction_types'
GO
CREATE PROCEDURE [dbo].[sp_select_all_restriction_types]
AS
BEGIN
	SELECT [RestrictionType]
	FROM [RestrictionType]
END
GO

/*
Summary:
	The stored procedure for selecting all active requests

Last Updated By: Lawson Brandenburg

Last Updated:
4/15/2026

<Summary>
 */
PRINT '*** Creating sp_select_active_requests ***'
GO
CREATE PROCEDURE [dbo].[sp_select_active_requests]
AS
BEGIN
    SELECT
        [RequestID],
		[GivenName],
		[FamilyName],
        [Request].[UserID],
        [RequestTypeID],
        [RequestDescription],
        [StartDateTime],
        [StartAddress],
        [EndDateTime],
        [EndAddress],
        [Active]
    FROM [Request] JOIN [User] ON [User].[UserID] = [Request].[UserID]
    WHERE [Active] = 1
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
4/17/2026

Summary:
	The stored procedure for reactivating a given provider restriction.

Last Updated By: Lawson Brandenburg

Last Updated:
4/17/2026

<Summary>
 */
print '' print '*** making sp_reactivate_provider_restriction'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_provider_restriction](
	@RestrictionID	[int]
)
AS
BEGIN
	UPDATE [dbo].[Restriction]
	SET [Active] = 1,
	[UpdatedAt] = GETDATE()
	WHERE
	[RestrictionID] = @RestrictionID
	
	RETURN @@ROWCOUNT
END
GO

print '' print '*** Ending Lawson Brandenburg '
GO