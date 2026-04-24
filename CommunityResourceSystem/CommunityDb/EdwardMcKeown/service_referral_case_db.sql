/*
================================================================================
    Community Resource Support (CRS) System
    Service Referral Case Module — Schema and Stored Procedures
================================================================================

    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Creates the ServiceReferralCase and ServiceReferralCaseNote
                      tables plus all stored procedures for the Employee-actor
                      case management feature.

                      The Service Referral Employee (e.g. social worker) is a
                      different actor from the civilian Recipient. Cases are
                      created by an employee for a client, can be assigned to
                      other employees / service providers / service lists, track
                      a case-closure lifecycle (Open → InProgress → Closed), and
                      carry a one-to-many child table of progress notes.

                      Optionally links back to the civilian-submitted Referral
                      that triggered the case via SourceRecipientReferralID.

    User Stories Covered:
        CRS-SYS-55: Create a Referral Entry for a Client
        CRS-SYS-56: View All Assigned Referrals and Details
        CRS-SYS-57: Update Referral Records with Progress Notes or Changes
        CRS-SYS-58: Delete/Close a Referral Case When Resolved or Withdrawn
        CRS-SYS-59: Assign Referrals to Appropriate Services or Departments
        CRS-SYS-60: Track Referral History of Each Client
        CRS-SYS-61: Generate Reports on Referrals

    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>

================================================================================
*/

print '' print '*** using communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown: Service Referral Case schema ***'
GO

-- ============================================================================
-- TABLE: ServiceReferralCase
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          The case record managed by a Service Referral Employee.
                      Represents an active case opened on behalf of a client.
                      Assignment is optional at creation — cases start in
                      status "Open" and move to "InProgress" when assigned,
                      "Closed" when resolved or withdrawn.
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating ServiceReferralCase table ***'
GO
CREATE TABLE [dbo].[ServiceReferralCase](
    [CaseID]                     [int] IDENTITY(1,1)  NOT NULL,
    [ClientUserID]               [nvarchar](50)       NOT NULL,
    [CreatedByEmployeeID]        [nvarchar](50)       NOT NULL,
    [AssignedEmployeeID]         [nvarchar](50)       NULL,
    [AssignedServiceProviderID]  [nvarchar](50)       NULL,
    [AssignedServiceListID]      [int]                NULL,
    [CaseTitle]                  [nvarchar](200)      NOT NULL,
    [CaseDescription]            [nvarchar](1000)     NOT NULL DEFAULT '',
    [ReferralType]               [nvarchar](50)       NOT NULL DEFAULT 'General',
    [Priority]                   [nvarchar](15)       NOT NULL DEFAULT 'Normal',
    [Status]                     [nvarchar](15)       NOT NULL DEFAULT 'Open',
    [OpenedDate]                 [datetime]           NOT NULL DEFAULT GETDATE(),
    [ClosedDate]                 [datetime]           NULL,
    [ClosureReason]              [nvarchar](500)      NULL,
    [ClosedByEmployeeID]         [nvarchar](50)       NULL,
    [SourceRecipientReferralID]  [int]                NULL,
    CONSTRAINT [pk_serviceReferralCaseId] PRIMARY KEY ([CaseID]),
    CONSTRAINT [fk_src_client_userId] FOREIGN KEY ([ClientUserID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_src_createdBy_userId] FOREIGN KEY ([CreatedByEmployeeID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_src_assigned_userId] FOREIGN KEY ([AssignedEmployeeID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_src_closedBy_userId] FOREIGN KEY ([ClosedByEmployeeID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_src_providerId] FOREIGN KEY ([AssignedServiceProviderID])
        REFERENCES [dbo].[ServiceProvider]([ProviderID]),
    CONSTRAINT [fk_src_sourceReferralId] FOREIGN KEY ([SourceRecipientReferralID])
        REFERENCES [dbo].[Referral]([ReferralID])
)
GO

-- ============================================================================
-- TABLE: ServiceReferralCaseNote  (child of ServiceReferralCase — CRS-SYS-57)
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Progress notes attached to a case. One case can have many
                      notes. Each note records the authoring employee and the
                      timestamp. Used by CRS-SYS-57 (Update Referral Records
                      with Progress Notes).
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating ServiceReferralCaseNote table ***'
GO
CREATE TABLE [dbo].[ServiceReferralCaseNote](
    [NoteID]              [int] IDENTITY(1,1)  NOT NULL,
    [CaseID]              [int]                NOT NULL,
    [AuthorEmployeeID]    [nvarchar](50)       NOT NULL,
    [NoteText]            [nvarchar](2000)     NOT NULL,
    [CreatedDate]         [datetime]           NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [pk_serviceReferralCaseNoteId] PRIMARY KEY ([NoteID]),
    CONSTRAINT [fk_srcNote_caseId] FOREIGN KEY ([CaseID])
        REFERENCES [dbo].[ServiceReferralCase]([CaseID]),
    CONSTRAINT [fk_srcNote_authorId] FOREIGN KEY ([AuthorEmployeeID])
        REFERENCES [dbo].[User]([UserID])
)
GO

-- ============================================================================
-- CRS-SYS-55: INSERT a new case
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Inserts a new ServiceReferralCase and returns the new
                      CaseID via OUTPUT. Used by CRS-SYS-55 (Employee: Create
                      a Referral Entry for a Client). The CreatedByEmployeeID
                      parameter is the logged-in employee's UserID from the
                      auth token. AssignedEmployeeID, AssignedServiceProviderID,
                      AssignedServiceListID, and SourceRecipientReferralID are
                      all nullable — allowing the case to be created
                      standalone, promoted from a civilian referral, or
                      pre-assigned on creation.
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_insert_service_referral_case ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_service_referral_case]
(
    @ClientUserID              [nvarchar](50),
    @CreatedByEmployeeID       [nvarchar](50),
    @AssignedEmployeeID        [nvarchar](50)  = NULL,
    @AssignedServiceProviderID [nvarchar](50)  = NULL,
    @AssignedServiceListID     [int]           = NULL,
    @CaseTitle                 [nvarchar](200),
    @CaseDescription           [nvarchar](1000),
    @ReferralType              [nvarchar](50),
    @Priority                  [nvarchar](15),
    @SourceRecipientReferralID [int]           = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[ServiceReferralCase]
        ([ClientUserID],
         [CreatedByEmployeeID],
         [AssignedEmployeeID],
         [AssignedServiceProviderID],
         [AssignedServiceListID],
         [CaseTitle],
         [CaseDescription],
         [ReferralType],
         [Priority],
         [Status],
         [SourceRecipientReferralID])
    OUTPUT INSERTED.CaseID
    VALUES
        (@ClientUserID,
         @CreatedByEmployeeID,
         @AssignedEmployeeID,
         @AssignedServiceProviderID,
         @AssignedServiceListID,
         @CaseTitle,
         @CaseDescription,
         @ReferralType,
         @Priority,
         CASE WHEN @AssignedEmployeeID IS NULL THEN 'Open'
              ELSE 'InProgress' END,
         @SourceRecipientReferralID);
END
GO

-- ============================================================================
-- CRS-SYS-57: UPDATE case fields (progress notes are a separate SP)
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Updates a ServiceReferralCase record by CaseID. Used
                      by CRS-SYS-57 (Update Referral Records). Does not
                      touch ClosedDate / ClosureReason / ClosedByEmployeeID
                      — use sp_close_service_referral_case for closures.
                      Does not change Status automatically — caller is
                      responsible for moving Open → InProgress on
                      assignment, which sp_assign_service_referral_case
                      also handles.
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_update_service_referral_case ***'
GO
CREATE PROCEDURE [dbo].[sp_update_service_referral_case]
(
    @CaseID                    [int],
    @CaseTitle                 [nvarchar](200),
    @CaseDescription           [nvarchar](1000),
    @ReferralType              [nvarchar](50),
    @Priority                  [nvarchar](15),
    @Status                    [nvarchar](15)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[ServiceReferralCase]
    SET [CaseTitle]       = @CaseTitle,
        [CaseDescription] = @CaseDescription,
        [ReferralType]    = @ReferralType,
        [Priority]        = @Priority,
        [Status]          = @Status
    WHERE [CaseID] = @CaseID;

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
-- CRS-SYS-59: ASSIGN a case to an employee / provider / service list
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Assigns (or re-assigns) a case. Automatically promotes
                      Status from 'Open' to 'InProgress' when an employee
                      assignment is recorded. Used by CRS-SYS-59 (Assign
                      Referrals to Appropriate Services or Departments).
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_assign_service_referral_case ***'
GO
CREATE PROCEDURE [dbo].[sp_assign_service_referral_case]
(
    @CaseID                    [int],
    @AssignedEmployeeID        [nvarchar](50)  = NULL,
    @AssignedServiceProviderID [nvarchar](50)  = NULL,
    @AssignedServiceListID     [int]           = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[ServiceReferralCase]
    SET [AssignedEmployeeID]        = @AssignedEmployeeID,
        [AssignedServiceProviderID] = @AssignedServiceProviderID,
        [AssignedServiceListID]     = @AssignedServiceListID,
        [Status] = CASE
            WHEN [Status] = 'Open' AND @AssignedEmployeeID IS NOT NULL
                THEN 'InProgress'
            ELSE [Status]
        END
    WHERE [CaseID] = @CaseID;

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
-- CRS-SYS-58: CLOSE a case
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Closes a case. Sets Status to 'Closed', records the
                      ClosedDate (now), ClosureReason, and the employee
                      performing the closure. Used by CRS-SYS-58 (Delete/
                      Close a Referral Case When Resolved or Withdrawn).
                      We do not hard-delete case records to preserve client
                      history (CRS-SYS-60).
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_close_service_referral_case ***'
GO
CREATE PROCEDURE [dbo].[sp_close_service_referral_case]
(
    @CaseID                [int],
    @ClosureReason         [nvarchar](500),
    @ClosedByEmployeeID    [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[ServiceReferralCase]
    SET [Status]             = 'Closed',
        [ClosedDate]         = GETDATE(),
        [ClosureReason]      = @ClosureReason,
        [ClosedByEmployeeID] = @ClosedByEmployeeID
    WHERE [CaseID] = @CaseID
      AND [Status] <> 'Closed';

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
-- CRS-SYS-56: SELECT single case by ID
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Retrieves a single case record by CaseID. Used by
                      CRS-SYS-56 (View Case Detail), CRS-SYS-57 (Update),
                      CRS-SYS-58 (Close).
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_select_service_referral_case_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_referral_case_by_id]
(
    @CaseID    [int]
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [CaseID],
            [ClientUserID],
            [CreatedByEmployeeID],
            [AssignedEmployeeID],
            [AssignedServiceProviderID],
            [AssignedServiceListID],
            [CaseTitle],
            [CaseDescription],
            [ReferralType],
            [Priority],
            [Status],
            [OpenedDate],
            [ClosedDate],
            [ClosureReason],
            [ClosedByEmployeeID],
            [SourceRecipientReferralID]
    FROM    [dbo].[ServiceReferralCase]
    WHERE   [CaseID] = @CaseID;
END
GO

-- ============================================================================
-- CRS-SYS-56: SELECT all cases assigned to a specific employee
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Retrieves all non-closed cases assigned to a specific
                      employee, newest first. Used by CRS-SYS-56 (Employee:
                      View All Assigned Referrals and Details). This is the
                      method that actually returns an employee's active
                      caseload — unlike the Recipient table's by-user query,
                      this filter operates on AssignedEmployeeID rather than
                      CreatedByEmployeeID.
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_select_service_referral_cases_by_assigned_employee ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_referral_cases_by_assigned_employee]
(
    @AssignedEmployeeID    [nvarchar](50),
    @IncludeClosed         [bit]              = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [CaseID],
            [ClientUserID],
            [CreatedByEmployeeID],
            [AssignedEmployeeID],
            [AssignedServiceProviderID],
            [AssignedServiceListID],
            [CaseTitle],
            [CaseDescription],
            [ReferralType],
            [Priority],
            [Status],
            [OpenedDate],
            [ClosedDate],
            [ClosureReason],
            [ClosedByEmployeeID],
            [SourceRecipientReferralID]
    FROM    [dbo].[ServiceReferralCase]
    WHERE   [AssignedEmployeeID] = @AssignedEmployeeID
      AND   (@IncludeClosed = 1 OR [Status] <> 'Closed')
    ORDER BY [OpenedDate] DESC;
END
GO

-- ============================================================================
-- CRS-SYS-60: SELECT all cases for a specific client (referral history)
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Retrieves every case (including closed) for a given
                      client, newest first. Used by CRS-SYS-60 (Track
                      Referral History of Each Client). Returns closed cases
                      too — that is the point of client history.
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_select_service_referral_cases_by_client ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_referral_cases_by_client]
(
    @ClientUserID    [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [CaseID],
            [ClientUserID],
            [CreatedByEmployeeID],
            [AssignedEmployeeID],
            [AssignedServiceProviderID],
            [AssignedServiceListID],
            [CaseTitle],
            [CaseDescription],
            [ReferralType],
            [Priority],
            [Status],
            [OpenedDate],
            [ClosedDate],
            [ClosureReason],
            [ClosedByEmployeeID],
            [SourceRecipientReferralID]
    FROM    [dbo].[ServiceReferralCase]
    WHERE   [ClientUserID] = @ClientUserID
    ORDER BY [OpenedDate] DESC;
END
GO

-- ============================================================================
-- CRS-SYS-56 (supervisor view): SELECT all cases (for Manager/Admin oversight)
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Retrieves all cases regardless of assignment, newest
                      first. Restricted at the manager-layer level to
                      Admin/Manager roles — supports CRS-SYS-56 (supervisor
                      variant) and CRS-SYS-61 (report source).
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_select_all_service_referral_cases ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_service_referral_cases]
(
    @IncludeClosed    [bit]    = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [CaseID],
            [ClientUserID],
            [CreatedByEmployeeID],
            [AssignedEmployeeID],
            [AssignedServiceProviderID],
            [AssignedServiceListID],
            [CaseTitle],
            [CaseDescription],
            [ReferralType],
            [Priority],
            [Status],
            [OpenedDate],
            [ClosedDate],
            [ClosureReason],
            [ClosedByEmployeeID],
            [SourceRecipientReferralID]
    FROM    [dbo].[ServiceReferralCase]
    WHERE   (@IncludeClosed = 1 OR [Status] <> 'Closed')
    ORDER BY [OpenedDate] DESC;
END
GO

-- ============================================================================
-- CRS-SYS-61: SELECT report — grouped case counts
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Returns summary counts of cases grouped by ReferralType,
                      Status, and Priority. Used by CRS-SYS-61 (Generate
                      Reports on Referrals). Demographics aggregates (veteran
                      / senior / disability) are not represented here — the
                      ServiceReferralCase table does not store that metadata
                      directly (it lives on the linked Recipient Referral
                      via SourceRecipientReferralID or on the Client's User
                      record). A future extension can join through to those
                      fields.
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_select_service_referral_case_report ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_referral_case_report]
(
    @StartDate    [datetime]    = NULL,
    @EndDate      [datetime]    = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [ReferralType],
            [Status],
            [Priority],
            COUNT(*)         AS [CaseCount]
    FROM    [dbo].[ServiceReferralCase]
    WHERE   (@StartDate IS NULL OR [OpenedDate] >= @StartDate)
      AND   (@EndDate   IS NULL OR [OpenedDate] <= @EndDate)
    GROUP BY [ReferralType], [Status], [Priority]
    ORDER BY [ReferralType], [Status], [Priority];
END
GO

-- ============================================================================
-- CRS-SYS-57: INSERT a progress note
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Adds a progress note to a case. Returns the new NoteID.
                      Used by CRS-SYS-57 (Update Referral Records with
                      Progress Notes or Changes).
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_insert_service_referral_case_note ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_service_referral_case_note]
(
    @CaseID              [int],
    @AuthorEmployeeID    [nvarchar](50),
    @NoteText            [nvarchar](2000)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[ServiceReferralCaseNote]
        ([CaseID], [AuthorEmployeeID], [NoteText])
    OUTPUT INSERTED.NoteID
    VALUES
        (@CaseID, @AuthorEmployeeID, @NoteText);
END
GO

-- ============================================================================
-- CRS-SYS-57: SELECT progress notes for a case
-- ============================================================================
/*
    <summary>
    Creator:          Edward McKeown
    Created:          04/18/2026
    Summary:          Retrieves all progress notes for a case, newest first.
                      Used by CRS-SYS-57 and the case detail page.
    Last Updated By:  Edward McKeown
    Last Updated:     04/18/2026
    What was changed: Initial creation.
    </summary>
*/
print '' print '*** Creating sp_select_service_referral_case_notes_by_case ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_referral_case_notes_by_case]
(
    @CaseID    [int]
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [NoteID],
            [CaseID],
            [AuthorEmployeeID],
            [NoteText],
            [CreatedDate]
    FROM    [dbo].[ServiceReferralCaseNote]
    WHERE   [CaseID] = @CaseID
    ORDER BY [CreatedDate] DESC;
END
GO

print '' print '*** End of Edward McKeown: Service Referral Case schema ***'
GO


/*
<Summary>
Creator:			Edward McKeown
Created:			2026-04-19
Summary:			Sample seed data for the Referral table. Added because the
					ServiceReferralCase feature has an optional FK
					(SourceRecipientReferralID -> Referral.ReferralID) and the
					Case-create form's "Link to civilian referral (optional)"
					input fails the FK check when no Referral rows exist.
					Seeds 5 illustrative civilian-submitted referrals using
					dynamic SELECT TOP subqueries so values survive a database
					rebuild regardless of which UserID/ProviderID sample rows
					land first in alphabetical order.
Last Updated By:	Edward McKeown
Last Updated:		2026-04-19
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the Referral Table ***'
GO

-- Row 1: Housing referral - high priority, veteran flag
INSERT INTO [dbo].[Referral]
	([UserID], [ProviderID], [Title], [Description], [Status], [Priority],
	 [ReferredGivenName], [ReferredFamilyName], [ReferredEmail], [ReferredPhone],
	 [PreferredContactMethod], [Considerations],
	 [IsVeteran], [HasDisability], [IsSenior])
SELECT
	(SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID]),
	(SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
	'Housing assistance referral',
	'Client needs immediate help securing transitional housing after eviction notice.',
	'Resolved', 'High',
	'Maria', 'Hernandez',
	'maria.h@example.org', '(319) 555-0101',
	'Phone', 'Has two school-age children; prefers shelters near Linn-Mar district.',
	1, 0, 0
GO

-- Row 2: Legal aid referral - normal priority
INSERT INTO [dbo].[Referral]
	([UserID], [ProviderID], [Title], [Description], [Status], [Priority],
	 [ReferredGivenName], [ReferredFamilyName], [ReferredEmail], [ReferredPhone],
	 [PreferredContactMethod], [Considerations],
	 [IsVeteran], [HasDisability], [IsSenior])
SELECT
	(SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID]),
	(SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
	'Legal aid - wage dispute',
	'Client was denied final paycheck; needs legal guidance on wage recovery.',
	'Assigned', 'Normal',
	'James', 'Nguyen',
	'jnguyen@example.org', '(319) 555-0102',
	'Email', 'Bilingual preference (English/Vietnamese).',
	0, 0, 0
GO

-- Row 3: Food assistance - closed status for filter testing
INSERT INTO [dbo].[Referral]
	([UserID], [ProviderID], [Title], [Description], [Status], [Priority],
	 [ReferredGivenName], [ReferredFamilyName], [ReferredEmail], [ReferredPhone],
	 [PreferredContactMethod], [Considerations],
	 [IsVeteran], [HasDisability], [IsSenior])
SELECT
	(SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID]),
	(SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
	'Food pantry intake - senior household',
	'Senior-only household requesting regular food pantry delivery.',
	'Closed', 'Normal',
	'Eleanor', 'Whitfield',
	'', '(319) 555-0103',
	'Phone', 'Mobility impaired; cannot transport groceries without assistance.',
	0, 1, 1
GO

-- Row 4: Mental health referral - in progress
INSERT INTO [dbo].[Referral]
	([UserID], [ProviderID], [Title], [Description], [Status], [Priority],
	 [ReferredGivenName], [ReferredFamilyName], [ReferredEmail], [ReferredPhone],
	 [PreferredContactMethod], [Considerations],
	 [IsVeteran], [HasDisability], [IsSenior])
SELECT
	(SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID]),
	(SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
	'Counseling services request',
	'Veteran requesting VA-adjacent mental health counseling.',
	'InProgress', 'High',
	'Derrick', 'Boone',
	'dboone@example.org', '(319) 555-0104',
	'Phone', 'Combat-related PTSD considerations; prefers male counselor if available.',
	1, 1, 0
GO

-- Row 5: Transportation assistance - low priority
INSERT INTO [dbo].[Referral]
	([UserID], [ProviderID], [Title], [Description], [Status], [Priority],
	 [ReferredGivenName], [ReferredFamilyName], [ReferredEmail], [ReferredPhone],
	 [PreferredContactMethod], [Considerations],
	 [IsVeteran], [HasDisability], [IsSenior])
SELECT
	(SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID]),
	(SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
	'Medical appointment transportation',
	'Senior client needs recurring rides to dialysis appointments.',
	'Submitted', 'Low',
	'Grace', 'Okoye',
	'gokoye@example.org', '(319) 555-0105',
	'Email', 'Dialysis three times per week; mid-morning preferred.',
	0, 1, 1
GO

/*
<Summary>
Creator:         Edward McKeown
Created:         2026-04-19
Summary:         Seed data for the ServiceReferralCase and
                 ServiceReferralCaseNote tables. Creates seven cases
                 covering the full lifecycle (Open / InProgress / Closed)
                 across varied priorities (Low / Normal / High) and
                 referral types (Housing, Food, Legal, Mental Health,
                 Education, Employment, Healthcare) so the caseload list,
                 filters, detail view, and reports all have meaningful
                 data for the May 1 industry presentation.

                 Uses the hard-coded UserID GUIDs established in the User
                 seed script:
                   John Smith    (Admin)          11111111-1111-...
                   Emily Johnson (Guest)          22222222-2222-...
                   Michael Brown (Volunteer)      33333333-3333-...
                   Sarah Wilson  (Shipping Clerk) 44444444-4444-...
                   David Miller  (Coordinator)    55555555-5555-...
                   Laura Anderson(Manager)        66666666-6666-...

                 Also inserts progress notes against two of the cases so
                 the Details page demonstrates the notes feature.

                 The two cases promoted from civilian referrals link to
                 Referral IDs 4 (Counseling - Derrick Boone) and 5
                 (Transportation - Grace Okoye) — these IDs come from
                 the Referral seed block run earlier in add_values.sql.
                 The ServiceProvider FK for pattern testing uses a
                 dynamic SELECT TOP 1 subquery to survive rebuilds.

Last Updated By: Edward McKeown
Last Updated:    2026-04-19
What Was Changed: Initial Creation
<Summary>
*/
print '' print '*** adding to the ServiceReferralCase Table ***'
GO

-- ============================================================================
-- Case 1 — OPEN / Unassigned / Normal priority (Housing)
-- Client: Michael Brown
-- Created by: John Smith
-- Demonstrates: new intake, not yet picked up by a coordinator
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCase]
    ([ClientUserID], [CreatedByEmployeeID],
     [AssignedEmployeeID], [AssignedServiceProviderID], [AssignedServiceListID],
     [CaseTitle], [CaseDescription],
     [ReferralType], [Priority], [Status],
     [SourceRecipientReferralID])
VALUES
    ('33333333-3333-3333-3333-333333333333',
     '11111111-1111-1111-1111-111111111111',
     NULL, NULL, NULL,
     'Housing stability intake',
     'New client walk-in. Needs intake interview and housing-stability assessment.',
     'Housing', 'Normal', 'Open',
     NULL);
GO

-- ============================================================================
-- Case 2 — INPROGRESS / Assigned to David Miller / High priority (Mental Health)
-- Client: Emily Johnson
-- Created by: Laura Anderson
-- Promoted from Referral #4 (Counseling services request - Derrick Boone)
-- Demonstrates: civilian referral being formally promoted to a case
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCase]
    ([ClientUserID], [CreatedByEmployeeID],
     [AssignedEmployeeID], [AssignedServiceProviderID], [AssignedServiceListID],
     [CaseTitle], [CaseDescription],
     [ReferralType], [Priority], [Status],
     [SourceRecipientReferralID])
SELECT
    '22222222-2222-2222-2222-222222222222',
    '66666666-6666-6666-6666-666666666666',
    '55555555-5555-5555-5555-555555555555',
    (SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
    NULL,
    'Counseling services request',
    'Veteran requesting VA-adjacent mental health counseling. Promoted from civilian referral #4.',
    'Mental Health', 'High', 'InProgress',
    4;
GO

-- ============================================================================
-- Case 3 — INPROGRESS / Assigned to David Miller / Low priority (Transportation)
-- Client: Sarah Wilson
-- Created by: Laura Anderson
-- Promoted from Referral #5 (Medical transportation - Grace Okoye)
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCase]
    ([ClientUserID], [CreatedByEmployeeID],
     [AssignedEmployeeID], [AssignedServiceProviderID], [AssignedServiceListID],
     [CaseTitle], [CaseDescription],
     [ReferralType], [Priority], [Status],
     [SourceRecipientReferralID])
SELECT
    '44444444-4444-4444-4444-444444444444',
    '66666666-6666-6666-6666-666666666666',
    '55555555-5555-5555-5555-555555555555',
    (SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
    NULL,
    'Medical appointment transportation',
    'Senior client needs recurring rides to dialysis appointments. Three times weekly, mid-morning preferred.',
    'Healthcare', 'Low', 'InProgress',
    5;
GO

-- ============================================================================
-- Case 4 — INPROGRESS / Assigned to David Miller / Normal priority (Food)
-- Client: Michael Brown
-- Created by: David Miller (self-opened a case)
-- Demonstrates: case opened without a prior civilian referral
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCase]
    ([ClientUserID], [CreatedByEmployeeID],
     [AssignedEmployeeID], [AssignedServiceProviderID], [AssignedServiceListID],
     [CaseTitle], [CaseDescription],
     [ReferralType], [Priority], [Status],
     [SourceRecipientReferralID])
SELECT
    '33333333-3333-3333-3333-333333333333',
    '55555555-5555-5555-5555-555555555555',
    '55555555-5555-5555-5555-555555555555',
    (SELECT TOP 1 [ProviderID] FROM [dbo].[ServiceProvider] ORDER BY [ProviderID]),
    NULL,
    'Food pantry enrollment',
    'Client needs ongoing weekly pantry box enrollment. Two household members.',
    'Food', 'Normal', 'InProgress',
    NULL;
GO

-- ============================================================================
-- Case 5 — INPROGRESS / Assigned to Laura Anderson / High priority (Legal)
-- Client: Emily Johnson
-- Created by: John Smith
-- Demonstrates: a second staff member (Laura) with assigned cases
--               so the Assigned Employee dropdown shows variety
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCase]
    ([ClientUserID], [CreatedByEmployeeID],
     [AssignedEmployeeID], [AssignedServiceProviderID], [AssignedServiceListID],
     [CaseTitle], [CaseDescription],
     [ReferralType], [Priority], [Status],
     [SourceRecipientReferralID])
VALUES
    ('22222222-2222-2222-2222-222222222222',
     '11111111-1111-1111-1111-111111111111',
     '66666666-6666-6666-6666-666666666666',
     NULL, NULL,
     'Tenant rights consultation',
     'Client facing potentially unlawful eviction. Needs referral to legal aid clinic and documentation review.',
     'Legal', 'High', 'InProgress',
     NULL);
GO

-- ============================================================================
-- Case 6 — CLOSED / resolved / Normal priority (Education)
-- Client: Sarah Wilson
-- Created by: David Miller
-- Closed by: David Miller
-- Demonstrates: happy-path closure, full closure metadata populated
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCase]
    ([ClientUserID], [CreatedByEmployeeID],
     [AssignedEmployeeID], [AssignedServiceProviderID], [AssignedServiceListID],
     [CaseTitle], [CaseDescription],
     [ReferralType], [Priority], [Status],
     [OpenedDate], [ClosedDate],
     [ClosureReason], [ClosedByEmployeeID],
     [SourceRecipientReferralID])
VALUES
    ('44444444-4444-4444-4444-444444444444',
     '55555555-5555-5555-5555-555555555555',
     '55555555-5555-5555-5555-555555555555',
     NULL, NULL,
     'Adult education enrollment',
     'Client wants to enroll in GED-prep program at Kirkwood.',
     'Education', 'Normal', 'Closed',
     DATEADD(day, -35, GETDATE()),
     DATEADD(day, -12, GETDATE()),
     'Client successfully enrolled at Kirkwood GED program. Case resolved.',
     '55555555-5555-5555-5555-555555555555',
     NULL);
GO

-- ============================================================================
-- Case 7 — CLOSED / withdrawn / Low priority (Employment)
-- Client: Michael Brown
-- Created by: John Smith
-- Closed by: Laura Anderson
-- Demonstrates: not-resolved closure (client withdrew) — important
-- variation from the happy-path Case 6
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCase]
    ([ClientUserID], [CreatedByEmployeeID],
     [AssignedEmployeeID], [AssignedServiceProviderID], [AssignedServiceListID],
     [CaseTitle], [CaseDescription],
     [ReferralType], [Priority], [Status],
     [OpenedDate], [ClosedDate],
     [ClosureReason], [ClosedByEmployeeID],
     [SourceRecipientReferralID])
VALUES
    ('33333333-3333-3333-3333-333333333333',
     '11111111-1111-1111-1111-111111111111',
     '55555555-5555-5555-5555-555555555555',
     NULL, NULL,
     'Job placement services',
     'Client interested in workforce reentry after a six-month gap.',
     'Employment', 'Low', 'Closed',
     DATEADD(day, -60, GETDATE()),
     DATEADD(day, -45, GETDATE()),
     'Client withdrew from the program citing transportation barriers. Referred to Case 3 (medical transportation) for support first.',
     '66666666-6666-6666-6666-666666666666',
     NULL);
GO

print '' print '*** adding to the ServiceReferralCaseNote Table ***'
GO

-- ============================================================================
-- Progress notes for Case 2 (Counseling - InProgress)
-- Demonstrates multiple notes from multiple authors on an active case
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCaseNote]
    ([CaseID], [AuthorEmployeeID], [NoteText], [CreatedDate])
SELECT
    (SELECT [CaseID] FROM [dbo].[ServiceReferralCase]
      WHERE [CaseTitle] = 'Counseling services request'),
    '66666666-6666-6666-6666-666666666666',
    'Initial intake complete. Client consented to VA records release. Following up with VA counselor intake coordinator.',
    DATEADD(day, -7, GETDATE())
GO

INSERT INTO [dbo].[ServiceReferralCaseNote]
    ([CaseID], [AuthorEmployeeID], [NoteText], [CreatedDate])
SELECT
    (SELECT [CaseID] FROM [dbo].[ServiceReferralCase]
      WHERE [CaseTitle] = 'Counseling services request'),
    '55555555-5555-5555-5555-555555555555',
    'VA coordinator confirmed availability for next week. Scheduled first appointment for Tuesday 10am.',
    DATEADD(day, -3, GETDATE())
GO

INSERT INTO [dbo].[ServiceReferralCaseNote]
    ([CaseID], [AuthorEmployeeID], [NoteText], [CreatedDate])
SELECT
    (SELECT [CaseID] FROM [dbo].[ServiceReferralCase]
      WHERE [CaseTitle] = 'Counseling services request'),
    '55555555-5555-5555-5555-555555555555',
    'Client attended first session. Reports positive rapport with counselor. Next session in two weeks.',
    DATEADD(day, -1, GETDATE())
GO

-- ============================================================================
-- Progress notes for Case 6 (Education - Closed)
-- Demonstrates notes on a closed case (history view)
-- ============================================================================
INSERT INTO [dbo].[ServiceReferralCaseNote]
    ([CaseID], [AuthorEmployeeID], [NoteText], [CreatedDate])
SELECT
    (SELECT [CaseID] FROM [dbo].[ServiceReferralCase]
      WHERE [CaseTitle] = 'Adult education enrollment'),
    '55555555-5555-5555-5555-555555555555',
    'Walked client through Kirkwood online application. All fields completed. Waiting on placement test scheduling.',
    DATEADD(day, -28, GETDATE())
GO

INSERT INTO [dbo].[ServiceReferralCaseNote]
    ([CaseID], [AuthorEmployeeID], [NoteText], [CreatedDate])
SELECT
    (SELECT [CaseID] FROM [dbo].[ServiceReferralCase]
      WHERE [CaseTitle] = 'Adult education enrollment'),
    '55555555-5555-5555-5555-555555555555',
    'Placement test completed 8/14. Class start confirmed for 8/20. Closing case.',
    DATEADD(day, -12, GETDATE())
GO