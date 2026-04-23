print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown - CRS-SP-81 / CRS-SYS-104-106 Service Provider Application ***'
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Creates the ServiceProviderApplication table for the Service
                    Provider Application & Approval workflow.
                    CRS-SP-81  — Submit Service Provider Application (applicant)
                    CRS-SYS-104 — View Pending Service Provider Applications (admin)
                    CRS-SYS-105 — View Service Provider Application Details (admin)
                    CRS-SYS-106 — Approve or Deny a Service Provider Application (admin)

                    Design notes:
                    - Applicants submit to this table; the live ServiceProvider table
                      is NOT touched until an Admin approves the application.
                    - Status column drives the workflow: Pending → Approved | Denied.
                    - On Approved, a stored procedure inserts into ServiceProvider and
                      marks the application Approved in a single transaction.
                    - ReviewNotes allows the admin to record a reason for denial.
                    - ApplicationID is an IDENTITY int for simplicity (no risk of
                      collisions with user-visible IDs; admins reference by int).

Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================

print '' print '*** Creating table ServiceProviderApplication ***'
GO
CREATE TABLE [dbo].[ServiceProviderApplication]
(
    [ApplicationID]             [int]           IDENTITY(1,1)       NOT NULL,
    [UserID]                    [nvarchar](50)                      NOT NULL,
    -- Organization Information (mirrors ServiceProvider columns)
    [OrganizationName]          [nvarchar](250)                     NOT NULL,
    [ContactName]               [nvarchar](100)                     NOT NULL,
    [Email]                     [nvarchar](250)                     NOT NULL,
    [PhoneNumber]               [nvarchar](15)                      NOT NULL,
    [Address]                   [nvarchar](500)                     NOT NULL,
    [City]                      [nvarchar](100)                     NOT NULL,
    [State]                     [nvarchar](50)                      NOT NULL,
    [ZipCode]                   [nvarchar](15)                      NOT NULL,
    [ServiceType]               [nvarchar](50)                      NOT NULL,
    [Description]               [nvarchar](max)                     NULL,
    [Website]                   [nvarchar](250)                     NULL,
    [OperatingHours]            [nvarchar](500)                     NULL,
    -- Workflow fields
    [Status]                    [nvarchar](20)      NOT NULL  DEFAULT 'Pending',
    [ReviewNotes]               [nvarchar](1000)                    NULL,
    [ReviewedByUserID]          [nvarchar](50)                      NULL,
    [ReviewedAt]                [datetime]                          NULL,
    -- Audit fields
    [SubmittedAt]               [datetime]          NOT NULL  DEFAULT GETDATE(),
    [UpdatedAt]                 [datetime]          NOT NULL  DEFAULT GETDATE(),
    CONSTRAINT [pk_serviceprovider_application]
        PRIMARY KEY CLUSTERED ([ApplicationID] ASC),
    CONSTRAINT [fk_spapp_user]
        FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
        ON UPDATE CASCADE,
    CONSTRAINT [ck_spapp_status]
        CHECK ([Status] IN ('Pending', 'Approved', 'Denied')),
    CONSTRAINT [ck_spapp_servicetype]
        CHECK ([ServiceType] IN ('Appointment', 'Walk-in', 'Emergency', 'Classroom', 'Group'))
)
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Inserts a new ServiceProviderApplication row with Status = 'Pending'.
                    Called when a prospective service provider submits their application.
                    CRS-SP-81 — Submit Service Provider Application.
                    Returns the new ApplicationID via OUTPUT.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_insert_service_provider_application ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_service_provider_application]
(
    @UserID             [nvarchar](50),
    @OrganizationName   [nvarchar](250),
    @ContactName        [nvarchar](100),
    @Email              [nvarchar](250),
    @PhoneNumber        [nvarchar](15),
    @Address            [nvarchar](500),
    @City               [nvarchar](100),
    @State              [nvarchar](50),
    @ZipCode            [nvarchar](15),
    @ServiceType        [nvarchar](50),
    @Description        [nvarchar](max)  = NULL,
    @Website            [nvarchar](250)  = NULL,
    @OperatingHours     [nvarchar](500)  = NULL
)
AS
    BEGIN
        SET NOCOUNT ON

        INSERT INTO [dbo].[ServiceProviderApplication]
               ([UserID], [OrganizationName], [ContactName], [Email], [PhoneNumber],
                [Address], [City], [State], [ZipCode], [ServiceType],
                [Description], [Website], [OperatingHours],
                [Status], [SubmittedAt], [UpdatedAt])
        VALUES (@UserID, @OrganizationName, @ContactName, @Email, @PhoneNumber,
                @Address, @City, @State, @ZipCode, @ServiceType,
                @Description, @Website, @OperatingHours,
                'Pending', GETDATE(), GETDATE())

        RETURN SCOPE_IDENTITY()
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Retrieves all ServiceProviderApplication rows with Status = 'Pending',
                    ordered by SubmittedAt ascending (oldest first for FIFO processing).
                    CRS-SYS-104 — View Pending Service Provider Applications.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_select_service_provider_applications_pending ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_provider_applications_pending]
AS
    BEGIN
        SELECT  [ApplicationID],
                [UserID],
                [OrganizationName],
                [ContactName],
                [Email],
                [PhoneNumber],
                [Address],
                [City],
                [State],
                [ZipCode],
                [ServiceType],
                [Description],
                [Website],
                [OperatingHours],
                [Status],
                [ReviewNotes],
                [ReviewedByUserID],
                [ReviewedAt],
                [SubmittedAt],
                [UpdatedAt]
        FROM    [dbo].[ServiceProviderApplication]
        WHERE   [Status] = 'Pending'
        ORDER BY [SubmittedAt] ASC
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Retrieves all ServiceProviderApplication rows filtered by Status.
                    Passing NULL for @Status returns all rows regardless of status.
                    Used by the filter dropdown on the admin application list page.
                    CRS-SYS-104 / CRS-SYS-107 — View and Filter Applications.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_select_service_provider_applications_by_status ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_provider_applications_by_status]
(
    @Status  [nvarchar](20) = NULL
)
AS
    BEGIN
        SELECT  [ApplicationID],
                [UserID],
                [OrganizationName],
                [ContactName],
                [Email],
                [PhoneNumber],
                [Address],
                [City],
                [State],
                [ZipCode],
                [ServiceType],
                [Description],
                [Website],
                [OperatingHours],
                [Status],
                [ReviewNotes],
                [ReviewedByUserID],
                [ReviewedAt],
                [SubmittedAt],
                [UpdatedAt]
        FROM    [dbo].[ServiceProviderApplication]
        WHERE   (@Status IS NULL OR [Status] = @Status)
        ORDER BY [SubmittedAt] ASC
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Retrieves a single ServiceProviderApplication by ApplicationID.
                    CRS-SYS-105 — View Service Provider Application Details.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_select_service_provider_application_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_service_provider_application_by_id]
(
    @ApplicationID  [int]
)
AS
    BEGIN
        SELECT  [ApplicationID],
                [UserID],
                [OrganizationName],
                [ContactName],
                [Email],
                [PhoneNumber],
                [Address],
                [City],
                [State],
                [ZipCode],
                [ServiceType],
                [Description],
                [Website],
                [OperatingHours],
                [Status],
                [ReviewNotes],
                [ReviewedByUserID],
                [ReviewedAt],
                [SubmittedAt],
                [UpdatedAt]
        FROM    [dbo].[ServiceProviderApplication]
        WHERE   [ApplicationID] = @ApplicationID
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Approves a ServiceProviderApplication and inserts the applicant's
                    organization into the live ServiceProvider table in a single
                    transaction. Sets application Status to 'Approved' and records
                    which admin reviewed it and when.
                    CRS-SYS-106 — Approve a Service Provider Application.

                    Transaction safety: if the ServiceProvider insert fails (e.g.,
                    duplicate org/city/state), the status update is rolled back and
                    the application remains Pending so the admin can correct and retry.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_approve_service_provider_application ***'
GO
CREATE PROCEDURE [dbo].[sp_approve_service_provider_application]
(
    @ApplicationID      [int],
    @ReviewedByUserID   [nvarchar](50),
    @ReviewNotes        [nvarchar](1000) = NULL,
    @NewProviderID      [nvarchar](50)
)
AS
    BEGIN
        SET NOCOUNT ON

        BEGIN TRANSACTION

        BEGIN TRY

            -- Mark the application as Approved
            UPDATE  [dbo].[ServiceProviderApplication]
            SET     [Status]            = 'Approved',
                    [ReviewNotes]       = @ReviewNotes,
                    [ReviewedByUserID]  = @ReviewedByUserID,
                    [ReviewedAt]        = GETDATE(),
                    [UpdatedAt]         = GETDATE()
            WHERE   [ApplicationID] = @ApplicationID
                    AND [Status] = 'Pending'

            IF @@ROWCOUNT = 0
            BEGIN
                ROLLBACK TRANSACTION
                RETURN 0
            END

            -- Insert into live ServiceProvider table
            INSERT INTO [dbo].[ServiceProvider]
                   ([ProviderID], [UserID], [OrganizationName], [ContactName],
                    [Email], [PhoneNumber], [Address], [City], [State], [ZipCode],
                    [ServiceType], [Description], [Website], [OperatingHours],
                    [Active], [CreatedAt], [UpdatedAt])
            SELECT  @NewProviderID,
                    [UserID],
                    [OrganizationName],
                    [ContactName],
                    [Email],
                    [PhoneNumber],
                    [Address],
                    [City],
                    [State],
                    [ZipCode],
                    [ServiceType],
                    [Description],
                    [Website],
                    [OperatingHours],
                    1,
                    GETDATE(),
                    GETDATE()
            FROM    [dbo].[ServiceProviderApplication]
            WHERE   [ApplicationID] = @ApplicationID

            COMMIT TRANSACTION
            RETURN 1

        END TRY
        BEGIN CATCH
            ROLLBACK TRANSACTION
            RETURN -1
        END CATCH
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Denies a ServiceProviderApplication. Sets Status to 'Denied',
                    records the reviewing admin and optional denial notes.
                    Does NOT insert into ServiceProvider table.
                    CRS-SYS-106 — Deny a Service Provider Application.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_deny_service_provider_application ***'
GO
CREATE PROCEDURE [dbo].[sp_deny_service_provider_application]
(
    @ApplicationID      [int],
    @ReviewedByUserID   [nvarchar](50),
    @ReviewNotes        [nvarchar](1000) = NULL
)
AS
    BEGIN
        SET NOCOUNT ON

        UPDATE  [dbo].[ServiceProviderApplication]
        SET     [Status]            = 'Denied',
                [ReviewNotes]       = @ReviewNotes,
                [ReviewedByUserID]  = @ReviewedByUserID,
                [ReviewedAt]        = GETDATE(),
                [UpdatedAt]         = GETDATE()
        WHERE   [ApplicationID] = @ApplicationID
                AND [Status] = 'Pending'

        RETURN @@ROWCOUNT
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Sample data — three ServiceProviderApplication rows covering all
                    three workflow states (Pending, Approved, Denied) for dev/test use.
                    Uses SELECT TOP subqueries against the User table to pull real UserIDs
                    rather than hardcoded values.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Inserting sample ServiceProviderApplication records ***'
GO
INSERT INTO [dbo].[ServiceProviderApplication]
       ([UserID], [OrganizationName], [ContactName], [Email], [PhoneNumber],
        [Address], [City], [State], [ZipCode], [ServiceType],
        [Description], [Website], [OperatingHours],
        [Status], [SubmittedAt], [UpdatedAt])
VALUES
(
    (SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID] ASC),
    'Linn County Mental Health Alliance',
    'Patricia Norwood',
    'p.norwood@lcmha.org',
    '(319) 555-0411',
    '800 Blairs Ferry Rd',
    'Cedar Rapids',
    'Iowa',
    '52402',
    'Appointment',
    'Free and low-cost mental health counseling for adults and families in Linn County.',
    'https://www.lcmha.org',
    'Mon-Fri 8am-6pm, Sat 9am-1pm',
    'Pending',
    GETDATE(),
    GETDATE()
),
(
    (SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID] DESC),
    'Marion Community Kitchen',
    'James Tillman',
    'j.tillman@marioncooks.org',
    '(319) 555-0522',
    '1100 7th Ave',
    'Marion',
    'Iowa',
    '52302',
    'Walk-in',
    'Hot meals served daily for anyone in need. No ID or proof of income required.',
    'https://www.marioncooks.org',
    'Daily 11am-1pm',
    'Pending',
    DATEADD(DAY, -3, GETDATE()),
    DATEADD(DAY, -3, GETDATE())
),
(
    (SELECT TOP 1 [UserID] FROM [dbo].[User] ORDER BY [UserID] ASC),
    'Cedar Valley Tutoring Network',
    'Susan Park',
    's.park@cvtn.org',
    '(319) 555-0633',
    '2200 College Dr',
    'Cedar Rapids',
    'Iowa',
    '52403',
    'Classroom',
    'Free tutoring and GED preparation classes for adults.',
    'https://www.cvtn.org',
    'Tue and Thu 5pm-8pm',
    'Denied',
    DATEADD(DAY, -10, GETDATE()),
    DATEADD(DAY, -8, GETDATE())
)
GO

print '' print '*** Ending Edward McKeown - CRS-SP-81 / CRS-SYS-104-106 Service Provider Application ***'
GO
