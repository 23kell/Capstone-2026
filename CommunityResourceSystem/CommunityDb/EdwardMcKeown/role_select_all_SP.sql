/*
================================================================================
    Community Resource Support (CRS) System
    Role Module - Select All System Roles Stored Procedure
================================================================================

    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Adds sp_select_all_system_roles to the Role module.
             The existing sp_select_roles (GD_StoredProcedures.sql) returns
             only RoleID. This procedure returns the full Role record
             (RoleID, RoleDescription, IsAdmin, Active) needed for the
             filter and search views.

    User Stories Covered:
        CRS-SYS-64: Filter Applications by Role and Status
        CRS-SYS-80: Filter List of User Roles
        CRS-SYS-81: Search List of User Roles

    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>

================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown: Role Select All Procedure ***'
GO

-- ============================================================================
-- CRS-SYS-64 / 80 / 81: SELECT ALL SYSTEM ROLES
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves all system roles with full details ordered
             alphabetically by RoleID. Returns both active and inactive
             roles so the filter/search views can show full role lists.
             The existing sp_select_roles only returns RoleID — this
             procedure returns the full Role record needed for display.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_all_system_roles ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_system_roles]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [RoleID],
            [RoleDescription],
            [IsAdmin],
            [Active]
    FROM    [dbo].[Role]
    ORDER BY [RoleID] ASC;
END
GO

print '' print '*** End of Edward McKeown: Role Select All Procedure ***'
GO