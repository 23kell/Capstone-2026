/*
================================================================================
    Community Resource Support (CRS) System
    Walk-in Service Period Module - Complete Database Script
================================================================================
    
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Creates WalkInPeriod table and all associated stored procedures
             for managing walk-in service availability periods in the CRS system.
             Includes table creation, indexes, sample data, and stored procedures
             following sp_operation_table_criterion naming convention.
             USES NVARCHAR IDs: All ID fields use NVARCHAR for security and flexibility
             
    User Stories Covered:
        CRS-SP-13: Create Walk-in Service Periods
        CRS-SP-14: View All Walk-in Availability Periods
        CRS-SP-15: Filter Walk-in Availability by criteria
        CRS-SP-16: View Detailed Walk-in Period Information
        CRS-SP-17: Modify Walk-in Availability Periods
        CRS-SP-18: Deactivate Walk-in Periods
        
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
    
================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown: Walk-in Services ***'
GO

-- ============================================================================
-- TABLE CREATION
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: WalkInPeriod table stores walk-in service availability periods
             including schedule, capacity, location, eligibility, and access details.
             Links to ServiceProvider table via ProviderID foreign key.
             PeriodID uses NVARCHAR with NEWID() default for flexibility.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating WalkInPeriod Table ***'
GO
CREATE TABLE [dbo].[WalkInPeriod]
(
    [PeriodID]                  [nvarchar](50)      DEFAULT (NEWID())   NOT NULL,
    [ProviderID]                [nvarchar](50)                          NOT NULL,
    [WalkInServiceType]         [nvarchar](100)                         NOT NULL,
    [ServiceName]               [nvarchar](250)                         NOT NULL,
    [ServiceDescription]        [nvarchar](2000)                        NULL,
    [ServiceDate]               [date]                                  NOT NULL,
    [StartTime]                 [time](7)                               NOT NULL,
    [EndTime]                   [time](7)                               NOT NULL,
    [RecurringSchedule]         [nvarchar](100)                         NULL,
    [MaxCapacity]               [int]                                   NOT NULL,
    [CurrentClients]            [int]              DEFAULT 0            NOT NULL,
    [SimultaneousClients]       [int]              DEFAULT 5            NOT NULL,
    [UrgencyLevel]              [nvarchar](50)     DEFAULT 'Standard'   NOT NULL,
    [AppointmentLocation]       [nvarchar](500)                         NOT NULL,
    [City]                      [nvarchar](100)                         NOT NULL,
    [State]                     [nvarchar](50)                          NOT NULL,
    [ZipCode]                   [nvarchar](15)                          NOT NULL,
    [Phone]                     [nvarchar](15)                          NULL,
    [Email]                     [nvarchar](250)                         NULL,
    [Website]                   [nvarchar](250)                         NULL,
    [ServiceAreas]              [nvarchar](2000)                        NULL,
    [EligibilityRequirements]   [nvarchar](2000)                        NULL,
    [BeforeInstructions]        [nvarchar](2000)                        NULL,
    [DuringInstructions]        [nvarchar](2000)                        NULL,
    [AfterInstructions]         [nvarchar](2000)                        NULL,
    [OnlineBooking]             [bit]              DEFAULT 0            NOT NULL,
    [PhoneCheckIn]              [bit]              DEFAULT 0            NOT NULL,
    [OnlineQueueSystem]         [bit]              DEFAULT 0            NOT NULL,
    [RecommendedArrivalWindow]  [nvarchar](500)                         NULL,
    [SpecialRequirements]       [nvarchar](2000)                        NULL,
    [DeactivationReason]        [nvarchar](100)                         NULL,
    [DeactivationNotes]         [nvarchar](2000)                        NULL,
    [DeactivationTiming]        [nvarchar](50)                          NULL,
    [ModificationReason]        [nvarchar](2000)                        NULL,
    [TotalClientsServed]        [int]              DEFAULT 0            NOT NULL,
    [Active]                    [bit]              DEFAULT 1            NOT NULL,
    [CreatedAt]                 [datetime]         DEFAULT GETDATE()    NOT NULL,
    [UpdatedAt]                 [datetime]         DEFAULT GETDATE()    NOT NULL,

    CONSTRAINT [pk_walkinperiod] PRIMARY KEY ([PeriodID] ASC),
    CONSTRAINT [fk_walkinperiod_serviceprovider] FOREIGN KEY ([ProviderID])
        REFERENCES [dbo].[ServiceProvider]([ProviderID]),
    CONSTRAINT [chk_walkinperiod_endtime] CHECK ([EndTime] > [StartTime]),
    CONSTRAINT [chk_walkinperiod_maxcapacity] CHECK ([MaxCapacity] > 0 AND [MaxCapacity] <= 999),
    CONSTRAINT [chk_walkinperiod_currentclients] CHECK ([CurrentClients] >= 0),
    CONSTRAINT [chk_walkinperiod_simultaneousclients] CHECK ([SimultaneousClients] > 0 AND [SimultaneousClients] <= 99),
    CONSTRAINT [chk_walkinperiod_urgencylevel] CHECK ([UrgencyLevel] IN ('Standard', 'Urgent', 'Emergency'))
)
GO

-- ============================================================================
-- INDEXES
-- ============================================================================

print '' print '*** Creating WalkInPeriod Indexes ***'
GO

CREATE NONCLUSTERED INDEX [idx_walkinperiod_providerid]
    ON [dbo].[WalkInPeriod]([ProviderID] ASC)
GO

CREATE NONCLUSTERED INDEX [idx_walkinperiod_servicedate]
    ON [dbo].[WalkInPeriod]([ServiceDate] ASC)
GO

CREATE NONCLUSTERED INDEX [idx_walkinperiod_active]
    ON [dbo].[WalkInPeriod]([Active] ASC)
GO

CREATE NONCLUSTERED INDEX [idx_walkinperiod_servicetype]
    ON [dbo].[WalkInPeriod]([WalkInServiceType] ASC)
GO

CREATE NONCLUSTERED INDEX [idx_walkinperiod_urgencylevel]
    ON [dbo].[WalkInPeriod]([UrgencyLevel] ASC)
GO

-- ============================================================================
-- SAMPLE DATA
-- ============================================================================

print '' print '*** Inserting WalkInPeriod Sample Data ***'
GO

-- Note: ProviderIDs must match existing ServiceProvider records
-- Using ProviderID from Cedar Rapids Food Pantry (Walk-in provider)
INSERT INTO [dbo].[WalkInPeriod]
    ([PeriodID], [ProviderID], [WalkInServiceType], [ServiceName], [ServiceDescription],
     [ServiceDate], [StartTime], [EndTime], [RecurringSchedule],
     [MaxCapacity], [CurrentClients], [SimultaneousClients], [UrgencyLevel],
     [AppointmentLocation], [City], [State], [ZipCode],
     [Phone], [Email], [Website],
     [ServiceAreas], [EligibilityRequirements],
     [BeforeInstructions], [DuringInstructions], [AfterInstructions],
     [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
     [RecommendedArrivalWindow], [SpecialRequirements],
     [TotalClientsServed], [Active])
VALUES
    ('WI-2025-0342',
     '47474747-4747-4747-4747-474747474747',
     'General Medical Consultation',
     'Tuesday Afternoon Walk-in',
     'General medical consultation walk-in service. Primary care, minor injuries, and health screenings available.',
     '2025-10-08', '13:00:00', '17:00:00', 'Every Tuesday',
     20, 17, 5, 'Standard',
     'Community Health Center - Building A', 'Cedar Rapids', 'IA', '52401',
     '(319) 555-0198', 'walkin@healthcenter.org', 'www.communityhealthcenter.org',
     'General Check-ups,Minor Injuries,Prescription Refills,Health Screenings',
     'Valid ID,Proof of residency or need,No appointment necessary',
     'Arrive early if possible,Bring required documents,Check current wait times online',
     'Check in at front desk,Wait time varies by demand,Urgent cases prioritized',
     'Receive follow-up instructions,Schedule appointment if needed,Complete confidentiality maintained',
     1, 1, 0,
     'Arrive 15-30 minutes before desired service time',
     'Please arrive early if possible as wait times may vary. Urgent cases will be prioritized. If you''re experiencing a medical emergency, please call 911 or visit the nearest emergency room. Bring any current medications or medical records if available.',
     348, 1)
GO

INSERT INTO [dbo].[WalkInPeriod]
    ([PeriodID], [ProviderID], [WalkInServiceType], [ServiceName], [ServiceDescription],
     [ServiceDate], [StartTime], [EndTime], [RecurringSchedule],
     [MaxCapacity], [CurrentClients], [SimultaneousClients], [UrgencyLevel],
     [AppointmentLocation], [City], [State], [ZipCode],
     [Phone], [Email],
     [ServiceAreas], [EligibilityRequirements],
     [BeforeInstructions], [DuringInstructions], [AfterInstructions],
     [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
     [RecommendedArrivalWindow],
     [TotalClientsServed], [Active])
VALUES
    ('WI-2025-0343',
     '47474747-4747-4747-4747-474747474747',
     'Primary Care Service',
     'Morning Medical Clinic Walk-ins',
     'Morning walk-in clinic for primary care services.',
     '2025-10-04', '08:00:00', '12:00:00', 'Every Monday, Wednesday, Friday',
     15, 15, 3, 'Standard',
     'Health Center, 789 Elm Ave', 'Cedar Rapids', 'IA', '52401',
     '(319) 555-0198', 'walkin@healthcenter.org',
     'General Check-ups,Minor Injuries,Prescription Refills',
     'Valid ID,Proof of residency or need',
     'Arrive early if possible,Bring required documents',
     'Check in at front desk,Wait time varies by demand',
     'Receive follow-up instructions,Schedule appointment if needed',
     0, 0, 1,
     'Arrive by 7:30 AM for morning session',
     210, 1)
GO

INSERT INTO [dbo].[WalkInPeriod]
    ([PeriodID], [ProviderID], [WalkInServiceType], [ServiceName], [ServiceDescription],
     [ServiceDate], [StartTime], [EndTime],
     [MaxCapacity], [CurrentClients], [SimultaneousClients], [UrgencyLevel],
     [AppointmentLocation], [City], [State], [ZipCode],
     [Phone],
     [ServiceAreas], [EligibilityRequirements],
     [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
     [TotalClientsServed], [Active])
VALUES
    ('WI-2025-0344',
     '47474747-4747-4747-4747-474747474747',
     'Primary Care Services',
     'Tomorrow Morning Walk-in',
     'Walk-in clinic for primary care services - upcoming session.',
     '2025-10-05', '08:00:00', '12:00:00',
     12, 0, 3, 'Standard',
     'Health Center, 789 Elm Ave', 'Cedar Rapids', 'IA', '52401',
     '(319) 555-0198',
     'General Check-ups,Minor Injuries',
     'Valid ID',
     0, 0, 0,
     0, 1)
GO

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

-- ============================================================================
-- CRS-SP-13: CREATE Walk-in Service Period
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Inserts a new walk-in service period record.
             PeriodID is auto-generated by NEWID() default if not provided.
             Returns the new PeriodID via OUTPUT parameter.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_walk_in_period ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_walk_in_period]
(
    @ProviderID                 [nvarchar](50),
    @WalkInServiceType          [nvarchar](100),
    @ServiceName                [nvarchar](250),
    @ServiceDescription         [nvarchar](2000)    = NULL,
    @ServiceDate                [date],
    @StartTime                  [time](7),
    @EndTime                    [time](7),
    @RecurringSchedule          [nvarchar](100)     = NULL,
    @MaxCapacity                [int],
    @SimultaneousClients        [int]               = 5,
    @UrgencyLevel               [nvarchar](50)      = 'Standard',
    @AppointmentLocation        [nvarchar](500),
    @City                       [nvarchar](100),
    @State                      [nvarchar](50),
    @ZipCode                    [nvarchar](15),
    @Phone                      [nvarchar](15)      = NULL,
    @Email                      [nvarchar](250)     = NULL,
    @Website                    [nvarchar](250)     = NULL,
    @ServiceAreas               [nvarchar](2000)    = NULL,
    @EligibilityRequirements    [nvarchar](2000)    = NULL,
    @BeforeInstructions         [nvarchar](2000)    = NULL,
    @DuringInstructions         [nvarchar](2000)    = NULL,
    @AfterInstructions          [nvarchar](2000)    = NULL,
    @OnlineBooking              [bit]               = 0,
    @PhoneCheckIn               [bit]               = 0,
    @OnlineQueueSystem          [bit]               = 0,
    @RecommendedArrivalWindow   [nvarchar](500)     = NULL,
    @SpecialRequirements        [nvarchar](2000)    = NULL,
    @NewPeriodID                [nvarchar](50)      OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Let SQL Server generate PeriodID via DEFAULT (NEWID())
    INSERT INTO [dbo].[WalkInPeriod]
        ([ProviderID], [WalkInServiceType], [ServiceName], [ServiceDescription],
         [ServiceDate], [StartTime], [EndTime], [RecurringSchedule],
         [MaxCapacity], [SimultaneousClients], [UrgencyLevel],
         [AppointmentLocation], [City], [State], [ZipCode],
         [Phone], [Email], [Website],
         [ServiceAreas], [EligibilityRequirements],
         [BeforeInstructions], [DuringInstructions], [AfterInstructions],
         [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
         [RecommendedArrivalWindow], [SpecialRequirements])
    VALUES
        (@ProviderID, @WalkInServiceType, @ServiceName, @ServiceDescription,
         @ServiceDate, @StartTime, @EndTime, @RecurringSchedule,
         @MaxCapacity, @SimultaneousClients, @UrgencyLevel,
         @AppointmentLocation, @City, @State, @ZipCode,
         @Phone, @Email, @Website,
         @ServiceAreas, @EligibilityRequirements,
         @BeforeInstructions, @DuringInstructions, @AfterInstructions,
         @OnlineBooking, @PhoneCheckIn, @OnlineQueueSystem,
         @RecommendedArrivalWindow, @SpecialRequirements);

    -- Retrieve the auto-generated PeriodID
    SET @NewPeriodID = (SELECT TOP 1 [PeriodID]
                        FROM [dbo].[WalkInPeriod]
                        WHERE [ProviderID] = @ProviderID
                          AND [ServiceName] = @ServiceName
                          AND [ServiceDate] = @ServiceDate
                          AND [StartTime] = @StartTime
                        ORDER BY [CreatedAt] DESC);
END
GO

-- ============================================================================
-- CRS-SP-14: VIEW ALL Walk-in Availability Periods (by Provider)
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Retrieves all walk-in periods for a given provider.
             Returns both active and inactive periods for complete schedule view.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_walk_in_period_all_by_provider ***'
GO
CREATE PROCEDURE [dbo].[sp_select_walk_in_period_all_by_provider]
(
    @ProviderID     [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [PeriodID], [ProviderID], [WalkInServiceType], [ServiceName],
            [ServiceDescription], [ServiceDate], [StartTime], [EndTime],
            [RecurringSchedule], [MaxCapacity], [CurrentClients],
            [SimultaneousClients], [UrgencyLevel],
            [AppointmentLocation], [City], [State], [ZipCode],
            [Phone], [Email], [Website],
            [ServiceAreas], [EligibilityRequirements],
            [BeforeInstructions], [DuringInstructions], [AfterInstructions],
            [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
            [RecommendedArrivalWindow], [SpecialRequirements],
            [DeactivationReason], [DeactivationNotes], [DeactivationTiming],
            [ModificationReason], [TotalClientsServed],
            [Active], [CreatedAt], [UpdatedAt]
    FROM    [dbo].[WalkInPeriod]
    WHERE   [ProviderID] = @ProviderID
    ORDER BY [ServiceDate] ASC, [StartTime] ASC;
END
GO

-- ============================================================================
-- CRS-SP-15: VIEW FILTERED Walk-in Availability Periods
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Retrieves walk-in periods matching filter criteria.
             All filter parameters are optional - NULL means no filter.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_walk_in_period_filtered ***'
GO
CREATE PROCEDURE [dbo].[sp_select_walk_in_period_filtered]
(
    @ProviderID         [nvarchar](50),
    @WalkInServiceType  [nvarchar](100)     = NULL,
    @UrgencyLevel       [nvarchar](50)      = NULL,
    @ServiceDate        [date]              = NULL,
    @Active             [bit]               = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [PeriodID], [ProviderID], [WalkInServiceType], [ServiceName],
            [ServiceDescription], [ServiceDate], [StartTime], [EndTime],
            [RecurringSchedule], [MaxCapacity], [CurrentClients],
            [SimultaneousClients], [UrgencyLevel],
            [AppointmentLocation], [City], [State], [ZipCode],
            [Phone], [Email], [Website],
            [ServiceAreas], [EligibilityRequirements],
            [BeforeInstructions], [DuringInstructions], [AfterInstructions],
            [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
            [RecommendedArrivalWindow], [SpecialRequirements],
            [DeactivationReason], [DeactivationNotes], [DeactivationTiming],
            [ModificationReason], [TotalClientsServed],
            [Active], [CreatedAt], [UpdatedAt]
    FROM    [dbo].[WalkInPeriod]
    WHERE   [ProviderID] = @ProviderID
      AND   (@WalkInServiceType IS NULL OR [WalkInServiceType] = @WalkInServiceType)
      AND   (@UrgencyLevel IS NULL OR [UrgencyLevel] = @UrgencyLevel)
      AND   (@ServiceDate IS NULL OR [ServiceDate] = @ServiceDate)
      AND   (@Active IS NULL OR [Active] = @Active)
    ORDER BY [ServiceDate] ASC, [StartTime] ASC;
END
GO

-- ============================================================================
-- CRS-SP-16: VIEW DETAIL Walk-in Period (by PeriodID)
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Retrieves a single walk-in period by PeriodID with full details.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_walk_in_period_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_walk_in_period_by_id]
(
    @PeriodID       [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [PeriodID], [ProviderID], [WalkInServiceType], [ServiceName],
            [ServiceDescription], [ServiceDate], [StartTime], [EndTime],
            [RecurringSchedule], [MaxCapacity], [CurrentClients],
            [SimultaneousClients], [UrgencyLevel],
            [AppointmentLocation], [City], [State], [ZipCode],
            [Phone], [Email], [Website],
            [ServiceAreas], [EligibilityRequirements],
            [BeforeInstructions], [DuringInstructions], [AfterInstructions],
            [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
            [RecommendedArrivalWindow], [SpecialRequirements],
            [DeactivationReason], [DeactivationNotes], [DeactivationTiming],
            [ModificationReason], [TotalClientsServed],
            [Active], [CreatedAt], [UpdatedAt]
    FROM    [dbo].[WalkInPeriod]
    WHERE   [PeriodID] = @PeriodID;
END
GO

-- ============================================================================
-- CRS-SP-17: UPDATE (MODIFY) Walk-in Period
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Updates an existing walk-in period with optimistic concurrency.
             Uses old values for concurrency check before applying new values.
             Requires ModificationReason for audit trail.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_update_walk_in_period ***'
GO
CREATE PROCEDURE [dbo].[sp_update_walk_in_period]
(
    -- Identifier
    @PeriodID                       [nvarchar](50),

    -- Old values for concurrency check
    @OldWalkInServiceType           [nvarchar](100),
    @OldServiceName                 [nvarchar](250),
    @OldServiceDate                 [date],
    @OldStartTime                   [time](7),
    @OldEndTime                     [time](7),
    @OldMaxCapacity                 [int],

    -- New values
    @NewWalkInServiceType           [nvarchar](100),
    @NewServiceName                 [nvarchar](250),
    @NewServiceDescription          [nvarchar](2000)    = NULL,
    @NewServiceDate                 [date],
    @NewStartTime                   [time](7),
    @NewEndTime                     [time](7),
    @NewRecurringSchedule           [nvarchar](100)     = NULL,
    @NewMaxCapacity                 [int],
    @NewSimultaneousClients         [int]               = 5,
    @NewUrgencyLevel                [nvarchar](50)      = 'Standard',
    @NewAppointmentLocation         [nvarchar](500),
    @NewCity                        [nvarchar](100),
    @NewState                       [nvarchar](50),
    @NewZipCode                     [nvarchar](15),
    @NewPhone                       [nvarchar](15)      = NULL,
    @NewEmail                       [nvarchar](250)     = NULL,
    @NewWebsite                     [nvarchar](250)     = NULL,
    @NewServiceAreas                [nvarchar](2000)    = NULL,
    @NewEligibilityRequirements     [nvarchar](2000)    = NULL,
    @NewBeforeInstructions          [nvarchar](2000)    = NULL,
    @NewDuringInstructions          [nvarchar](2000)    = NULL,
    @NewAfterInstructions           [nvarchar](2000)    = NULL,
    @NewOnlineBooking               [bit]               = 0,
    @NewPhoneCheckIn                [bit]               = 0,
    @NewOnlineQueueSystem           [bit]               = 0,
    @NewRecommendedArrivalWindow    [nvarchar](500)     = NULL,
    @NewSpecialRequirements         [nvarchar](2000)    = NULL,
    @NewModificationReason          [nvarchar](2000)    = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  [dbo].[WalkInPeriod]
    SET     [WalkInServiceType]         = @NewWalkInServiceType,
            [ServiceName]               = @NewServiceName,
            [ServiceDescription]        = @NewServiceDescription,
            [ServiceDate]               = @NewServiceDate,
            [StartTime]                 = @NewStartTime,
            [EndTime]                   = @NewEndTime,
            [RecurringSchedule]         = @NewRecurringSchedule,
            [MaxCapacity]               = @NewMaxCapacity,
            [SimultaneousClients]       = @NewSimultaneousClients,
            [UrgencyLevel]              = @NewUrgencyLevel,
            [AppointmentLocation]       = @NewAppointmentLocation,
            [City]                      = @NewCity,
            [State]                     = @NewState,
            [ZipCode]                   = @NewZipCode,
            [Phone]                     = @NewPhone,
            [Email]                     = @NewEmail,
            [Website]                   = @NewWebsite,
            [ServiceAreas]              = @NewServiceAreas,
            [EligibilityRequirements]   = @NewEligibilityRequirements,
            [BeforeInstructions]        = @NewBeforeInstructions,
            [DuringInstructions]        = @NewDuringInstructions,
            [AfterInstructions]         = @NewAfterInstructions,
            [OnlineBooking]             = @NewOnlineBooking,
            [PhoneCheckIn]              = @NewPhoneCheckIn,
            [OnlineQueueSystem]         = @NewOnlineQueueSystem,
            [RecommendedArrivalWindow]  = @NewRecommendedArrivalWindow,
            [SpecialRequirements]       = @NewSpecialRequirements,
            [ModificationReason]        = @NewModificationReason,
            [UpdatedAt]                 = GETDATE()
    WHERE   [PeriodID] = @PeriodID
      AND   [WalkInServiceType] = @OldWalkInServiceType
      AND   [ServiceName] = @OldServiceName
      AND   [ServiceDate] = @OldServiceDate
      AND   [StartTime] = @OldStartTime
      AND   [EndTime] = @OldEndTime
      AND   [MaxCapacity] = @OldMaxCapacity;

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
-- CRS-SP-18: DEACTIVATE Walk-in Period
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Deactivates a walk-in period (soft delete).
             Preserves historical data while removing from active availability.
             Records deactivation reason, notes, and timing for audit trail.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_deactivate_walk_in_period ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_walk_in_period]
(
    @PeriodID               [nvarchar](50),
    @DeactivationReason     [nvarchar](100),
    @DeactivationNotes      [nvarchar](2000)    = NULL,
    @DeactivationTiming     [nvarchar](50)       = 'Immediate'
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  [dbo].[WalkInPeriod]
    SET     [Active] = 0,
            [DeactivationReason] = @DeactivationReason,
            [DeactivationNotes] = @DeactivationNotes,
            [DeactivationTiming] = @DeactivationTiming,
            [UpdatedAt] = GETDATE()
    WHERE   [PeriodID] = @PeriodID
      AND   [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
-- REACTIVATE Walk-in Period (future enhancement support)
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 02/14/2026
    Summary: Reactivates a previously deactivated walk-in period.
             Clears deactivation fields upon reactivation.
    Last Updated By: Edward G. McKeown
    Last Updated: 02/14/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_activate_walk_in_period ***'
GO
CREATE PROCEDURE [dbo].[sp_activate_walk_in_period]
(
    @PeriodID       [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  [dbo].[WalkInPeriod]
    SET     [Active] = 1,
            [DeactivationReason] = NULL,
            [DeactivationNotes] = NULL,
            [DeactivationTiming] = NULL,
            [UpdatedAt] = GETDATE()
    WHERE   [PeriodID] = @PeriodID
      AND   [Active] = 0;

    RETURN @@ROWCOUNT;
END
GO

print '' print '*** WalkInPeriod database objects created successfully ***'
GO

print '' print '*** Ending Edward McKeown: Walk-in Services ***'
GO
