/*
================================================================================
    Community Resource Support (CRS) System
    Appointment Booking Feature - Complete Database Script
================================================================================

    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Creates the AppointmentSlot table, appointment booking stored
             procedures, and seed data for appointment-based providers using
             the shared AppointmentService table created by Hunter Jordan.

    User Stories Covered:
        CRS-SR-UC-21:   Book an Appointment
        CRS-SR-UC-22:   Cancel an Appointment
        CRS-SR-UC-23:   View Upcoming Appointments

    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed:
        - Reordered sections: table creation, alter table, sample data, stored procedures
        - Updated to work with shared AppointmentService schema
        - Removed duplicate AppointmentService table creation
        - Kept seed data for multiple appointment providers
    </summary>

================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Mouftaou Orou Dramani ***'
GO

-- ============================================================================
-- TABLE CREATION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Stores a recipient's booking of an AppointmentService slot. Tracks
             booking status, contact info, and cancellation data. Foreign keys
             reference AppointmentService (Hunter Jordan) and the shared User table.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating AppointmentSlot table ***'
GO
CREATE TABLE [dbo].[AppointmentSlot]
(
    [BookingID]             [int]               IDENTITY(100000,1)  NOT NULL,
    [AppointmentSlotID]     [int]                                   NOT NULL,
    [UserID]                [nvarchar](50)                          NOT NULL,
    [Status]                [nvarchar](50)      DEFAULT 'Confirmed' NOT NULL,
    [BookedAt]              [datetime]          DEFAULT GETDATE()   NOT NULL,
    [CancelledAt]           [datetime]                              NULL,
    [Notes]                 [nvarchar](1000)                        NULL,
    [ContactName]           [nvarchar](200)                         NOT NULL,
    [PhoneNumber]           [nvarchar](20)                          NOT NULL,
    [Email]                 [nvarchar](250)                         NOT NULL,
    [CreatedAt]             [datetime]          DEFAULT GETDATE()   NOT NULL,
    [CancelReason]          [nvarchar](500)                         NULL,

    CONSTRAINT [pk_appointmentslot_bookingid] PRIMARY KEY ([BookingID]),
    CONSTRAINT [fk_appointmentslot_appointmentslotid]
        FOREIGN KEY ([AppointmentSlotID])
        REFERENCES [dbo].[AppointmentService]([AppointmentSlotID]),
    CONSTRAINT [fk_appointmentslot_userid]
        FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID])
)
GO

-- ============================================================================
-- SAMPLE DATA INSERTION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Inserts future-dated AppointmentService rows for three providers so
             the booking feature can be tested end-to-end. Uses DATEADD so dates
             remain in the future regardless of when the script runs.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting sample AppointmentService records ***'
GO
-- Legal Center provider
INSERT INTO dbo.[AppointmentService]
(
    [ProviderID], [ServiceName], [ServiceDescription], [SlotDate], [SlotTime],
    [DurationMinutes], [ServiceType], [Capacity], [BookedCount], [Status],
    [StreetAddress], [City], [State], [ZipCode], [Phone], [Email], [Website],
    [ServiceSpecialties], [Requirements], [BeforeInstructions], [DuringInstructions],
    [AfterInstructions], [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
    [AdvanceNotice], [SpecialRequirements], [Active]
)
VALUES
(
    '56565656-5656-5656-5656-565656565656',
    'Initial Consultation', 'Meet with a provider for an initial consultation.',
    DATEADD(DAY, 3, CAST(GETDATE() AS DATE)), '10:00:00', 60, 'Appointment',
    1, 0, 'Available', '789 Court Ave', 'Cedar Rapids', 'Iowa', '52402',
    '(319) 555-0202', 'john@legalcenter.org', 'https://www.legalcenter.org',
    'Family Law,Housing,Employment', 'Bring any needed documents.',
    'Arrive 10 minutes early.', 'Meet with provider and review needs.',
    'Receive next-step guidance.', 1, 0, 0,
    'Schedule at least 1 day in advance.', 'Please arrive on time.', 1
),
(
    '56565656-5656-5656-5656-565656565656',
    'Follow-Up Visit', 'Schedule a follow-up appointment with the provider.',
    DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), '13:00:00', 60, 'Appointment',
    1, 0, 'Available', '789 Court Ave', 'Cedar Rapids', 'Iowa', '52402',
    '(319) 555-0202', 'john@legalcenter.org', 'https://www.legalcenter.org',
    'Case Follow-Up', 'Previous appointment required.',
    'Bring updated paperwork.', 'Review progress and questions.',
    'Receive updated recommendations.', 1, 0, 0,
    'Schedule at least 1 day in advance.', 'Bring any updated information.', 1
);

-- Dental provider
INSERT INTO dbo.[AppointmentService]
(
    [ProviderID], [ServiceName], [ServiceDescription], [SlotDate], [SlotTime],
    [DurationMinutes], [ServiceType], [Capacity], [BookedCount], [Status],
    [StreetAddress], [City], [State], [ZipCode], [Phone], [Email], [Website],
    [ServiceSpecialties], [Requirements], [BeforeInstructions], [DuringInstructions],
    [AfterInstructions], [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
    [AdvanceNotice], [SpecialRequirements], [Active]
)
VALUES
(
    '62626262-6262-6262-6262-626262626262',
    'Dental Screening', 'Initial dental screening and care planning.',
    DATEADD(DAY, 4, CAST(GETDATE() AS DATE)), '09:30:00', 45, 'Appointment',
    1, 0, 'Available', '456 Westside Blvd', 'Cedar Rapids', 'Iowa', '52404',
    '(319) 555-0607', 'contact@westsidedental.org', 'https://www.westsidedental.org',
    'Dental Cleanings,Fillings,Screening', 'Ages 5 and older.',
    'Brush teeth before your visit.', 'Meet with dental provider.',
    'Receive care plan and instructions.', 1, 0, 0,
    'Schedule at least 2 days in advance.', 'Arrive 10 minutes early.', 1
),
(
    '62626262-6262-6262-6262-626262626262',
    'Treatment Follow-Up', 'Follow-up appointment for continued dental care.',
    DATEADD(DAY, 8, CAST(GETDATE() AS DATE)), '14:00:00', 45, 'Appointment',
    1, 0, 'Available', '456 Westside Blvd', 'Cedar Rapids', 'Iowa', '52404',
    '(319) 555-0607', 'contact@westsidedental.org', 'https://www.westsidedental.org',
    'Dental Follow-Up', 'Previous dental visit required.',
    'Bring prior visit notes if available.', 'Provider reviews progress.',
    'Receive next treatment steps.', 1, 0, 0,
    'Schedule at least 2 days in advance.', 'Please be on time.', 1
);

-- Primary care clinic provider
INSERT INTO dbo.[AppointmentService]
(
    [ProviderID], [ServiceName], [ServiceDescription], [SlotDate], [SlotTime],
    [DurationMinutes], [ServiceType], [Capacity], [BookedCount], [Status],
    [StreetAddress], [City], [State], [ZipCode], [Phone], [Email], [Website],
    [ServiceSpecialties], [Requirements], [BeforeInstructions], [DuringInstructions],
    [AfterInstructions], [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem],
    [AdvanceNotice], [SpecialRequirements], [Active]
)
VALUES
(
    '98989898-9898-9898-9898-989898989898',
    'Primary Care Intake', 'Initial intake appointment for primary care services.',
    DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), '11:00:00', 60, 'Appointment',
    1, 0, 'Available', '987 Cedar St', 'Cedar Rapids', 'Iowa', '52401',
    '(319) 555-0606', 'info@eastsideclinic.org', 'https://www.eastsideclinic.org',
    'Primary Care,Preventive Health', 'Proof of income required.',
    'Complete intake forms online if possible.',
    'Meet with clinic staff and provider.',
    'Receive treatment recommendations and follow-up plan.',
    1, 1, 0, 'Schedule at least 1 day in advance.',
    'Bring insurance card if applicable.', 1
),
(
    '98989898-9898-9898-9898-989898989898',
    'Care Plan Review', 'Follow-up review of treatment and support plan.',
    DATEADD(DAY, 6, CAST(GETDATE() AS DATE)), '15:30:00', 60, 'Appointment',
    1, 0, 'Available', '987 Cedar St', 'Cedar Rapids', 'Iowa', '52401',
    '(319) 555-0606', 'info@eastsideclinic.org', 'https://www.eastsideclinic.org',
    'Chronic Disease Management,Preventive Health',
    'Previous intake appointment recommended.', 'Bring medication list.',
    'Meet with provider to review progress.',
    'Receive updated care instructions.',
    1, 1, 0, 'Schedule at least 1 day in advance.',
    'Please arrive 15 minutes early.', 1
);
GO

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Returns all active, available appointment service slots for a given
             provider that have not yet passed and still have open capacity.
    Accepts: @ProviderID - the provider whose available slots to retrieve
    Returns: ResultSet of AppointmentService rows for the provider with open slots
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_available_appointment_services_by_provider ***'
GO
CREATE PROCEDURE [dbo].[sp_select_available_appointment_services_by_provider]
(
    @ProviderID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [AppointmentSlotID], [ProviderID], [ServiceName], [ServiceDescription],
        [SlotDate], [SlotTime], [DurationMinutes], [ServiceType], [Capacity],
        [BookedCount], [Status], [StreetAddress], [City], [State], [ZipCode],
        [Phone], [Email], [Website], [ServiceSpecialties], [Requirements],
        [BeforeInstructions], [DuringInstructions], [AfterInstructions],
        [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem], [AdvanceNotice],
        [SpecialRequirements], [DeactivationReason], [DeactivationNotes],
        [DeactivationTiming], [ModificationReason], [Active], [CreatedAt],
        [UpdatedAt], [DeactivatedAt]
    FROM dbo.[AppointmentService]
    WHERE [ProviderID]   = @ProviderID
      AND [Active]       = 1
      AND [Status]       = 'Available'
      AND [SlotDate]    >= CAST(GETDATE() AS DATE)
      AND [BookedCount]  < [Capacity]
    ORDER BY [SlotDate] ASC, [SlotTime] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Returns a single AppointmentService row by its primary key. Used to
             display slot details on the booking confirmation page.
    Accepts: @AppointmentSlotID - primary key of the slot to retrieve
    Returns: Single AppointmentService row, or empty result if not found
    Last Updated By: Edward McKeown
    Last Updated: 04/30/2026
    What was changed: Commented Out due to being a duplicate of Hunter SP.
    </summary>

print '' print '*** Creating sp_select_appointment_service_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_service_by_id]
(
    @AppointmentSlotID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [AppointmentSlotID], [ProviderID], [ServiceName], [ServiceDescription],
        [SlotDate], [SlotTime], [DurationMinutes], [ServiceType], [Capacity],
        [BookedCount], [Status], [StreetAddress], [City], [State], [ZipCode],
        [Phone], [Email], [Website], [ServiceSpecialties], [Requirements],
        [BeforeInstructions], [DuringInstructions], [AfterInstructions],
        [OnlineBooking], [PhoneCheckIn], [OnlineQueueSystem], [AdvanceNotice],
        [SpecialRequirements], [DeactivationReason], [DeactivationNotes],
        [DeactivationTiming], [ModificationReason], [Active], [CreatedAt],
        [UpdatedAt], [DeactivatedAt]
    FROM dbo.[AppointmentService]
    WHERE [AppointmentSlotID] = @AppointmentSlotID;
END
GO
*/
    
/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Checks whether the user already has a confirmed booking on the same
             date and time as the given slot.
    Accepts: @UserID - user to check, @AppointmentSlotID - slot being requested
    Returns: BIT flag (1 = conflict exists, 0 = no conflict)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_check_user_appointment_conflict ***'
GO
CREATE PROCEDURE [dbo].[sp_check_user_appointment_conflict]
(
    @UserID            NVARCHAR(50),
    @AppointmentSlotID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SlotDate DATE;
    DECLARE @SlotTime TIME;

    SELECT
        @SlotDate = [SlotDate],
        @SlotTime = [SlotTime]
    FROM dbo.[AppointmentService]
    WHERE [AppointmentSlotID] = @AppointmentSlotID;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.[AppointmentSlot] b
        INNER JOIN dbo.[AppointmentService] s
            ON b.[AppointmentSlotID] = s.[AppointmentSlotID]
        WHERE b.[UserID]   = @UserID
          AND b.[Status]   = 'Confirmed'
          AND s.[SlotDate] = @SlotDate
          AND s.[SlotTime] = @SlotTime
    )
    BEGIN
        SELECT CAST(1 AS BIT) AS [HasConflict];
    END
    ELSE
    BEGIN
        SELECT CAST(0 AS BIT) AS [HasConflict];
    END
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Checks whether an appointment service slot still has available capacity.
    Accepts: @AppointmentSlotID - slot to check for capacity
    Returns: BIT flag (1 = has capacity, 0 = slot is full or unavailable)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_check_appointment_service_capacity ***'
GO
CREATE PROCEDURE [dbo].[sp_check_appointment_service_capacity]
(
    @AppointmentSlotID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.[AppointmentService]
        WHERE [AppointmentSlotID] = @AppointmentSlotID
          AND [Active]            = 1
          AND [Status]            = 'Available'
          AND [BookedCount]      < [Capacity]
    )
    BEGIN
        SELECT CAST(1 AS BIT) AS [HasCapacity];
    END
    ELSE
    BEGIN
        SELECT CAST(0 AS BIT) AS [HasCapacity];
    END
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Books an appointment slot for a user. Validates availability and conflict
             before inserting the booking row. Increments BookedCount on the service
             and marks it Booked when full.
    Accepts: @AppointmentSlotID, @UserID, @ContactName, @PhoneNumber, @Email,
             @Notes (optional)
    Returns: NewBookingID (SCOPE_IDENTITY) of the inserted row
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_appointment_slot ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_appointment_slot]
(
    @AppointmentSlotID INT,
    @UserID            NVARCHAR(50),
    @Notes             NVARCHAR(1000) = NULL,
    @ContactName       NVARCHAR(200),
    @PhoneNumber       NVARCHAR(20),
    @Email             NVARCHAR(250)
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @AppointmentSlotID IS NULL
    BEGIN
        RAISERROR('AppointmentSlotID is required.', 16, 1);
        RETURN;
    END
    IF @UserID IS NULL OR LTRIM(RTRIM(@UserID)) = ''
    BEGIN
        RAISERROR('UserID is required.', 16, 1);
        RETURN;
    END
    IF @ContactName IS NULL OR LTRIM(RTRIM(@ContactName)) = ''
    BEGIN
        RAISERROR('ContactName is required.', 16, 1);
        RETURN;
    END
    IF @PhoneNumber IS NULL OR LTRIM(RTRIM(@PhoneNumber)) = ''
    BEGIN
        RAISERROR('PhoneNumber is required.', 16, 1);
        RETURN;
    END
    IF @Email IS NULL OR LTRIM(RTRIM(@Email)) = ''
    BEGIN
        RAISERROR('Email is required.', 16, 1);
        RETURN;
    END
    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.[AppointmentService]
        WHERE [AppointmentSlotID] = @AppointmentSlotID
          AND [Active]            = 1
          AND [Status]            = 'Available'
          AND [BookedCount]      < [Capacity]
    )
    BEGIN
        RAISERROR('The selected appointment slot is no longer available.', 16, 1);
        RETURN;
    END
    IF EXISTS
    (
        SELECT 1
        FROM dbo.[AppointmentSlot] b
        INNER JOIN dbo.[AppointmentService] s1
            ON b.[AppointmentSlotID] = s1.[AppointmentSlotID]
        INNER JOIN dbo.[AppointmentService] s2
            ON s2.[AppointmentSlotID] = @AppointmentSlotID
        WHERE b.[UserID]    = @UserID
          AND b.[Status]    = 'Confirmed'
          AND s1.[SlotDate] = s2.[SlotDate]
          AND s1.[SlotTime] = s2.[SlotTime]
    )
    BEGIN
        RAISERROR('The user already has an appointment at the selected date and time.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.[AppointmentSlot]
    (
        [AppointmentSlotID], [UserID], [Status], [BookedAt], [CancelledAt],
        [Notes], [ContactName], [PhoneNumber], [Email], [CreatedAt]
    )
    VALUES
    (
        @AppointmentSlotID, @UserID, 'Confirmed', GETDATE(), NULL,
        @Notes, @ContactName, @PhoneNumber, @Email, GETDATE()
    );

    UPDATE dbo.[AppointmentService]
    SET
        [BookedCount] = [BookedCount] + 1,
        [UpdatedAt]   = GETDATE(),
        [Status]      = CASE
                            WHEN [BookedCount] + 1 >= [Capacity] THEN 'Booked'
                            ELSE [Status]
                        END
    WHERE [AppointmentSlotID] = @AppointmentSlotID;

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [NewBookingID];
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Returns all appointments booked by a specific user, joined to
             AppointmentService for slot and provider details.
    Accepts: @UserID - user whose appointments to retrieve
    Returns: ResultSet of joined AppointmentSlot + AppointmentService rows
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_appointments_by_user_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointments_by_user_id]
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.[BookingID], b.[AppointmentSlotID], b.[UserID], b.[Status],
        b.[BookedAt], b.[CancelledAt], b.[Notes], b.[ContactName],
        b.[PhoneNumber], b.[Email], b.[CreatedAt],
        s.[ProviderID], s.[ServiceName], s.[ServiceDescription],
        s.[SlotDate], s.[SlotTime], s.[DurationMinutes], s.[ServiceType]
    FROM dbo.[AppointmentSlot] b
    INNER JOIN dbo.[AppointmentService] s
        ON b.[AppointmentSlotID] = s.[AppointmentSlotID]
    WHERE b.[UserID] = @UserID
    ORDER BY s.[SlotDate] ASC, s.[SlotTime] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Returns all appointments booked for services offered by a specific
             provider. Used by the provider dashboard.
    Accepts: @ProviderID - provider whose bookings to retrieve
    Returns: ResultSet of joined AppointmentSlot + AppointmentService rows
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_appointments_by_provider_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointments_by_provider_id]
(
    @ProviderID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.[BookingID], b.[AppointmentSlotID], b.[UserID], b.[Status],
        b.[BookedAt], b.[CancelledAt], b.[Notes], b.[ContactName],
        b.[PhoneNumber], b.[Email], b.[CreatedAt],
        s.[ProviderID], s.[ServiceName], s.[ServiceDescription],
        s.[SlotDate], s.[SlotTime], s.[DurationMinutes], s.[ServiceType]
    FROM dbo.[AppointmentSlot] b
    INNER JOIN dbo.[AppointmentService] s
        ON b.[AppointmentSlotID] = s.[AppointmentSlotID]
    WHERE s.[ProviderID] = @ProviderID
    ORDER BY s.[SlotDate] ASC, s.[SlotTime] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/10/2026
    Summary: Cancels a confirmed booking. Verifies the booking belongs to the
             requesting user before updating. Decrements BookedCount on the service
             and restores Status to Available if it was previously Booked.
    Accepts: @BookingID - booking to cancel, @UserID - must match booking owner,
             @CancelReason - optional cancellation reason
    Returns: BIT flag (1 = success, 0 = booking not found or already cancelled)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/10/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_cancel_appointment_slot ***'
GO
CREATE PROCEDURE [dbo].[sp_cancel_appointment_slot]
(
    @BookingID    INT,
    @UserID       NVARCHAR(50),
    @CancelReason NVARCHAR(500) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.[AppointmentSlot]
        WHERE [BookingID] = @BookingID
          AND [UserID]    = @UserID
          AND [Status]    = 'Confirmed'
    )
    BEGIN
        SELECT CAST(0 AS BIT) AS [Success];
        RETURN;
    END

    DECLARE @SlotID INT;
    SELECT @SlotID = [AppointmentSlotID]
    FROM dbo.[AppointmentSlot]
    WHERE [BookingID] = @BookingID;

    UPDATE dbo.[AppointmentSlot]
    SET
        [Status]       = 'Cancelled',
        [CancelledAt]  = GETDATE(),
        [CancelReason] = @CancelReason
    WHERE [BookingID] = @BookingID;

    UPDATE dbo.[AppointmentService]
    SET
        [BookedCount] = CASE WHEN [BookedCount] > 0 THEN [BookedCount] - 1 ELSE 0 END,
        [Status]      = CASE
                            WHEN [Status] = 'Booked' AND [BookedCount] - 1 < [Capacity]
                            THEN 'Available'
                            ELSE [Status]
                        END,
        [UpdatedAt]   = GETDATE()
    WHERE [AppointmentSlotID] = @SlotID;

    SELECT CAST(1 AS BIT) AS [Success];
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/10/2026
    Summary: Returns all upcoming confirmed appointments for a user, joined to
             AppointmentService for full slot and provider details including
             location and contact information.
    Accepts: @UserID - user whose upcoming appointments to retrieve
    Returns: ResultSet of joined confirmed upcoming AppointmentSlot rows
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/10/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_upcoming_appointments_by_user_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_upcoming_appointments_by_user_id]
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.[BookingID], b.[AppointmentSlotID], b.[UserID], b.[Status],
        b.[BookedAt], b.[CancelledAt], b.[Notes], b.[ContactName],
        b.[PhoneNumber], b.[Email], b.[CreatedAt], b.[CancelReason],
        s.[ProviderID], s.[ServiceName], s.[SlotDate], s.[SlotTime],
        s.[DurationMinutes], s.[ServiceType], s.[StreetAddress], s.[City],
        s.[State], s.[ZipCode],
        s.[Phone]  AS [ProviderPhone],
        s.[Email]  AS [ProviderEmail]
    FROM dbo.[AppointmentSlot] b
    INNER JOIN dbo.[AppointmentService] s
        ON b.[AppointmentSlotID] = s.[AppointmentSlotID]
    WHERE b.[UserID]   = @UserID
      AND b.[Status]   = 'Confirmed'
      AND s.[SlotDate] >= CAST(GETDATE() AS DATE)
    ORDER BY s.[SlotDate] ASC, s.[SlotTime] ASC;
END
GO

-- ============================================================================
-- BOOKING-SPECIFIC PAGINATED STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/24/2026
    Summary: Returns a paginated list of available AppointmentService slots for
             the booking flow, restricted to providers whose ServiceType is
             'Appointment'. Mirrors sp_select_appointment_services_paginated
             (Hunter Jordan) but adds the ServiceProvider.ServiceType filter so
             Walk-in, Emergency, Classroom, and Group providers are excluded from
             the Schedule Appointment booking page.
    Accepts: @Status - slot status filter (NULL = all), @ServiceType - service
             category filter (NULL = all), @PageNumber, @PageSize
    Returns: Paginated AppointmentServiceVM rows with Capacity and BookedCount
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/24/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_appointment_services_for_booking_paginated ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_services_for_booking_paginated]
(
    @Status      [nvarchar](50)  = NULL,
    @ServiceType [nvarchar](100) = NULL,
    @PageNumber  [int]           = 1,
    @PageSize    [int]           = 20
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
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
        [AppointmentService].[ServiceType],
        [AppointmentService].[Capacity],
        [AppointmentService].[BookedCount],
        [AppointmentService].[Status],
        [AppointmentService].[Active],

        COUNT([AppointmentService].[AppointmentSlotID]) OVER() AS TotalCount,
        @PageNumber AS PageNumber,
        @PageSize   AS PageSize,
        CEILING(1.0 * COUNT([AppointmentService].[AppointmentSlotID]) OVER() / @PageSize) AS TotalPages

    FROM [dbo].[AppointmentService]
    INNER JOIN [dbo].[ServiceProvider]
        ON [AppointmentService].[ProviderID] = [ServiceProvider].[ProviderID]
    WHERE [ServiceProvider].[ServiceType] = 'Appointment'
      AND (@Status      IS NULL OR [AppointmentService].[Status]      = @Status)
      AND (@ServiceType IS NULL OR [AppointmentService].[ServiceType] = @ServiceType)

    ORDER BY [AppointmentService].[SlotDate] DESC
    OFFSET  @PageSize * (@PageNumber - 1) ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/24/2026
    Summary: Returns a paginated list of available AppointmentService slots for a
             specific provider in the booking flow, restricted to providers whose
             ServiceType is 'Appointment'. Mirrors
             sp_select_appointment_service_by_provider_paginated (Hunter Jordan)
             but adds the ServiceProvider.ServiceType guard so the booking page
             never shows slots from non-appointment-type providers.
    Accepts: @ProviderID - provider to filter by, @Status (NULL = all),
             @ServiceType (NULL = all), @PageNumber, @PageSize
    Returns: Paginated AppointmentServiceVM rows with Capacity and BookedCount
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/24/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_appointment_services_for_booking_by_provider_paginated ***'
GO
CREATE PROCEDURE [dbo].[sp_select_appointment_services_for_booking_by_provider_paginated]
(
    @ProviderID  [nvarchar](50),
    @Status      [nvarchar](50)  = NULL,
    @ServiceType [nvarchar](100) = NULL,
    @PageNumber  [int]           = 1,
    @PageSize    [int]           = 20
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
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
        [AppointmentService].[ServiceType],
        [AppointmentService].[Capacity],
        [AppointmentService].[BookedCount],
        [AppointmentService].[Status],
        [AppointmentService].[Active],

        COUNT([AppointmentService].[AppointmentSlotID]) OVER() AS TotalCount,
        @PageNumber AS PageNumber,
        @PageSize   AS PageSize,
        CEILING(1.0 * COUNT([AppointmentService].[AppointmentSlotID]) OVER() / @PageSize) AS TotalPages

    FROM [dbo].[AppointmentService]
    INNER JOIN [dbo].[ServiceProvider]
        ON [AppointmentService].[ProviderID] = [ServiceProvider].[ProviderID]
    WHERE [ServiceProvider].[ServiceType] = 'Appointment'
      AND [AppointmentService].[ProviderID] = @ProviderID
      AND (@Status      IS NULL OR [AppointmentService].[Status]      = @Status)
      AND (@ServiceType IS NULL OR [AppointmentService].[ServiceType] = @ServiceType)

    ORDER BY [AppointmentService].[SlotDate] DESC
    OFFSET  @PageSize * (@PageNumber - 1) ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- ============================================================================
print '' print '*** Ending Mouftaou Orou Dramani ***'
GO
