/*
================================================================================
<summary>
Creator:            Edward McKeown
Created:            04/05/2026
Summary:            Adds sp_insert_pickup_delivery_detail (required before
                    inserting a DonationRequest — UC-GRP-39 fix) and all
                    coordinator Group stored procedures for CRS-VT-74, CRS-VT-75,
                    and CRS-VT-76 (Create, Edit, Deactivate Coordinator Group).
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   Added [IsActive] to all Group SPs to support CRS-VT-76.
                    sp_select_groups_by_user now filters IsActive = 1.
                    sp_select_group_by_id now returns IsActive regardless of status.
                    Added sp_deactivate_group, sp_reactivate_group,
                    and sp_select_all_groups (Admin view).
                    Removed the now-unnecessary ALTER TABLE approach — [IsActive]
                    is included in the [Group] table definition in Events_db.sql.
</summary>
================================================================================
*/

print '' print '*** using database communityDb ***'
GO
USE [communityDb]
GO


-- ============================================================================
-- UC-GRP-39  —  Insert PickupDeliveryDetail
-- ============================================================================
-- The original UC-GRP-39 build required a PickupDeliveryDetailID to already
-- exist before inserting a DonationRequest, but never provided a procedure to
-- create one. This SP fills that gap: the presentation layer calls this first,
-- takes the returned ID, then calls sp_insert_donation_request.
-- ============================================================================

/*
<summary>
Creator:            Edward McKeown
Created:            04/05/2026
Summary:            Inserts a new PickupDeliveryDetail record for the given
                    user and returns the auto-generated PickupDeliveryDetailID.
                    Must be called before sp_insert_donation_request so the
                    caller has a valid FK value to pass in.
Last Updated By:    Edward McKeown
Last Updated:       04/05/2026
What Was Changed:   Initial Creation
</summary>
*/
print '' print '*** creating sp_insert_pickup_delivery_detail ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_pickup_delivery_detail]
(
    @UserID             NVARCHAR(50),
    @StatusID           NVARCHAR(50)    = 'Pending',
    @StreetAddress      NVARCHAR(150),
    @City               NVARCHAR(100),
    @State              NVARCHAR(50),
    @ZipCode            NVARCHAR(10),
    @SpecialInstruction NVARCHAR(500)   = ''
)
AS
BEGIN
    INSERT INTO [dbo].[PickupDeliveryDetail]
        ([UserID], [StatusID], [StreetAddress], [City], [State],
         [ZipCode], [SpecialInstruction])
    VALUES
        (@UserID, @StatusID, @StreetAddress, @City, @State,
         @ZipCode, @SpecialInstruction)

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [NewPickupDeliveryDetailID]
END
GO


-- ============================================================================
-- CRS-VT-74  —  Create Coordinator Group
-- ============================================================================

/*
<summary>
Creator:            Edward McKeown
Created:            04/05/2026
Summary:            Inserts a new coordinator Group record for the given user
                    and returns the auto-generated GroupID.
                    [IsActive] defaults to 1 (active) at the table level.
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   No SP change needed — IsActive defaults at table level.
                    Summary updated to reflect IsActive column existence.
</summary>
*/
print '' print '*** creating sp_insert_group ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_group]
(
    @UserID     NVARCHAR(50),
    @GroupName  NVARCHAR(50)
)
AS
BEGIN
    INSERT INTO [dbo].[Group]
        ([UserID], [GroupName])
    VALUES
        (@UserID, @GroupName)

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [NewGroupID]
END
GO


-- ============================================================================
-- CRS-VT-75  —  Edit Coordinator Group
-- ============================================================================

/*
<summary>
Creator:            Edward McKeown
Created:            04/05/2026
Summary:            Updates the GroupName for an existing Group record.
                    Uses optimistic concurrency: matches on both GroupID and
                    the old GroupName value to detect mid-air edits.
                    Returns @@ROWCOUNT (1 = success, 0 = concurrency conflict).
Last Updated By:    Edward McKeown
Last Updated:       04/05/2026
What Was Changed:   Initial Creation
</summary>
*/
print '' print '*** creating sp_update_group ***'
GO
CREATE PROCEDURE [dbo].[sp_update_group]
(
    @GroupID        INT,
    @NewGroupName   NVARCHAR(50),
    @OldGroupName   NVARCHAR(50)
)
AS
BEGIN
    UPDATE [dbo].[Group]
    SET    [GroupName] = @NewGroupName
    WHERE  [GroupID]   = @GroupID
    AND    [GroupName] = @OldGroupName

    RETURN @@ROWCOUNT
END
GO


-- ============================================================================
-- CRS-VT-76  —  Deactivate / Reactivate Coordinator Group (Admin only)
-- ============================================================================

/*
<summary>
Creator:            Edward McKeown
Created:            04/08/2026
Summary:            Soft-deletes a coordinator Group by setting IsActive = 0.
                    Admin-only operation. Returns @@ROWCOUNT (1 = success,
                    0 = GroupID not found).
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   Initial Creation
</summary>
*/
print '' print '*** creating sp_deactivate_group ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_group]
(
    @GroupID INT
)
AS
BEGIN
    UPDATE [dbo].[Group]
    SET    [IsActive] = 0
    WHERE  [GroupID]  = @GroupID

    RETURN @@ROWCOUNT
END
GO

/*
<summary>
Creator:            Edward McKeown
Created:            04/08/2026
Summary:            Reactivates a previously deactivated coordinator Group by
                    setting IsActive = 1. Returns @@ROWCOUNT.
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   Initial Creation
</summary>
*/
print '' print '*** creating sp_reactivate_group ***'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_group]
(
    @GroupID INT
)
AS
BEGIN
    UPDATE [dbo].[Group]
    SET    [IsActive] = 1
    WHERE  [GroupID]  = @GroupID

    RETURN @@ROWCOUNT
END
GO


-- ============================================================================
-- SELECT procedures — coordinator view and admin view
-- ============================================================================

/*
<summary>
Creator:            Edward McKeown
Created:            04/05/2026
Summary:            Selects all ACTIVE Groups created by the given UserID,
                    ordered by GroupID ascending. Filters IsActive = 1 so
                    deactivated groups are hidden from the coordinator's own view.
                    Returns [IsActive] in the result set for the C# accessor.
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   Added [IsActive] to SELECT list. Added WHERE IsActive = 1
                    filter to hide deactivated groups from coordinator view.
</summary>
*/
print '' print '*** creating sp_select_groups_by_user ***'
GO
CREATE PROCEDURE [dbo].[sp_select_groups_by_user]
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SELECT
        [GroupID],
        [UserID],
        [GroupName],
        [IsActive]
    FROM  [dbo].[Group]
    WHERE [UserID]   = @UserID
    AND   [IsActive] = 1
    ORDER BY [GroupID] ASC
END
GO

/*
<summary>
Creator:            Edward McKeown
Created:            04/05/2026
Summary:            Selects a single Group record by its GroupID regardless of
                    IsActive status — Admin and the Edit page both need to
                    retrieve deactivated groups. Returns [IsActive] in the
                    result set for the C# accessor.
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   Added [IsActive] to SELECT list. No IsActive filter —
                    callers need full access regardless of status.
</summary>
*/
print '' print '*** creating sp_select_group_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_group_by_id]
(
    @GroupID INT
)
AS
BEGIN
    SELECT
        [GroupID],
        [UserID],
        [GroupName],
        [IsActive]
    FROM  [dbo].[Group]
    WHERE [GroupID] = @GroupID
END
GO

/*
<summary>
Creator:            Edward McKeown
Created:            04/08/2026
Summary:            Returns ALL Group records across all users (active and
                    inactive), ordered by IsActive DESC (active first) then
                    GroupID ASC. Used by the Admin Panel Manage Groups page
                    (CRS-VT-76) to display the full group list with
                    deactivate / reactivate controls.
Last Updated By:    Edward McKeown
Last Updated:       04/08/2026
What Was Changed:   Initial Creation
</summary>
*/
print '' print '*** creating sp_select_all_groups ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_groups]
AS
BEGIN
    SELECT
        [GroupID],
        [UserID],
        [GroupName],
        [IsActive]
    FROM  [dbo].[Group]
    ORDER BY [IsActive] DESC, [GroupID] ASC
END
GO
