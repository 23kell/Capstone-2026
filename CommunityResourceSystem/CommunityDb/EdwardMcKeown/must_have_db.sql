print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown - CRS-SYS-110/111/112/113/116 ***'
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            CRS-SYS-110 — Notify Applicant of Application Decision.
                    Adds sp_insert_application_decision_notification to the
                    existing Notification table. Inserts a notification row
                    directly for the applicant's UserID with Type =
                    'ApplicationApproved' or 'ApplicationDenied'. Reuses
                    Yahya Halim's Notification table infrastructure.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_insert_application_decision_notification ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_application_decision_notification]
(
    @UserID         [nvarchar](50),
    @Title          [nvarchar](200),
    @Message        [nvarchar](max),
    @Type           [nvarchar](50)
)
AS
    BEGIN
        SET NOCOUNT ON

        DECLARE @NotificationID [nvarchar](50) = CAST(NEWID() AS NVARCHAR(50))

        INSERT INTO [dbo].[Notification]
               ([NotificationID], [UserID], [Title], [Message],
                [Type], [IsRead], [CreatedAt], [UpdatedAt])
        VALUES (@NotificationID, @UserID, @Title, @Message,
                @Type, 0, GETDATE(), GETDATE())

        RETURN @@ROWCOUNT
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            CRS-SYS-111 / CRS-SYS-112 / CRS-SYS-113 — Support Ticket
                    table and stored procedures.
                    Schema follows the Data Dictionary SupportTicket definition.
                    Status values: Open, In Progress, Resolved, Closed.
                    CRS-SYS-40 (user-facing create) is assigned to Robert Biggart;
                    this file adds the admin-facing select, update, and close SPs,
                    plus the table itself so both can share it.
                    ReviewerAssigned references User.UserID with SET NULL on delete.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating SupportTicket table ***'
GO
CREATE TABLE [dbo].[SupportTicket]
(
    [TicketID]          [int]               IDENTITY(1,1)   NOT NULL,
    [UserID]            [nvarchar](50)                      NOT NULL,
    [TicketSubject]     [nvarchar](255)                     NOT NULL,
    [TicketDescription] [nvarchar](max)                     NOT NULL,
    [TicketStatus]      [nvarchar](50)      NOT NULL DEFAULT 'Open',
    [ReviewerAssigned]  [nvarchar](50)                      NULL,
    [CreatedAt]         [datetime]          NOT NULL DEFAULT GETDATE(),
    [UpdatedAt]         [datetime]                          NULL,
    CONSTRAINT [pk_supportticket]
        PRIMARY KEY CLUSTERED ([TicketID] ASC),
    CONSTRAINT [fk_supportticket_user]
        FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
        ON DELETE CASCADE,
    CONSTRAINT [fk_supportticket_reviewer]
        FOREIGN KEY ([ReviewerAssigned]) REFERENCES [dbo].[User]([UserID])
        ON DELETE NO ACTION,
    CONSTRAINT [ck_supportticket_status]
        CHECK ([TicketStatus] IN ('Open', 'In Progress', 'Resolved', 'Closed'))
)
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Inserts a new SupportTicket with Status = Open.
                    Called by Robert Biggart's CRS-SYS-40 user-facing create page.
                    Included here so both this file and Robert's file share one table.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_insert_support_ticket ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_support_ticket]
(
    @UserID             [nvarchar](50),
    @TicketSubject      [nvarchar](255),
    @TicketDescription  [nvarchar](max)
)
AS
    BEGIN
        SET NOCOUNT ON

        INSERT INTO [dbo].[SupportTicket]
               ([UserID], [TicketSubject], [TicketDescription],
                [TicketStatus], [CreatedAt])
        VALUES (@UserID, @TicketSubject, @TicketDescription,
                'Open', GETDATE())

        RETURN SCOPE_IDENTITY()
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Retrieves all support tickets ordered by CreatedAt ascending
                    (oldest unresolved first). Optionally filtered by TicketStatus.
                    NULL status returns all tickets regardless of status.
                    CRS-SYS-111 — View All Support Tickets.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_select_support_tickets_by_status ***'
GO
CREATE PROCEDURE [dbo].[sp_select_support_tickets_by_status]
(
    @TicketStatus   [nvarchar](50) = NULL
)
AS
    BEGIN
        SELECT  [TicketID],
                [UserID],
                [TicketSubject],
                [TicketDescription],
                [TicketStatus],
                [ReviewerAssigned],
                [CreatedAt],
                [UpdatedAt]
        FROM    [dbo].[SupportTicket]
        WHERE   (@TicketStatus IS NULL OR [TicketStatus] = @TicketStatus)
        ORDER BY [CreatedAt] ASC
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Retrieves a single support ticket by TicketID.
                    CRS-SYS-111 — View All Support Tickets (detail drill-down).
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_select_support_ticket_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_support_ticket_by_id]
(
    @TicketID   [int]
)
AS
    BEGIN
        SELECT  [TicketID],
                [UserID],
                [TicketSubject],
                [TicketDescription],
                [TicketStatus],
                [ReviewerAssigned],
                [CreatedAt],
                [UpdatedAt]
        FROM    [dbo].[SupportTicket]
        WHERE   [TicketID] = @TicketID
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Updates the status and assigned reviewer of a support ticket.
                    Only updates if the ticket is not already Closed.
                    CRS-SYS-112 — Update Support Ticket Status.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_update_support_ticket_status ***'
GO
CREATE PROCEDURE [dbo].[sp_update_support_ticket_status]
(
    @TicketID           [int],
    @NewTicketStatus    [nvarchar](50),
    @ReviewerAssigned   [nvarchar](50) = NULL
)
AS
    BEGIN
        SET NOCOUNT ON

        UPDATE  [dbo].[SupportTicket]
        SET     [TicketStatus]      = @NewTicketStatus,
                [ReviewerAssigned]  = @ReviewerAssigned,
                [UpdatedAt]         = GETDATE()
        WHERE   [TicketID]  = @TicketID
                AND [TicketStatus] != 'Closed'

        RETURN @@ROWCOUNT
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Closes a support ticket by setting TicketStatus = Closed.
                    Only updates if the ticket is currently Open, In Progress,
                    or Resolved — cannot re-close an already-closed ticket.
                    CRS-SYS-113 — Close a Resolved Support Ticket.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_close_support_ticket ***'
GO
CREATE PROCEDURE [dbo].[sp_close_support_ticket]
(
    @TicketID   [int]
)
AS
    BEGIN
        SET NOCOUNT ON

        UPDATE  [dbo].[SupportTicket]
        SET     [TicketStatus]  = 'Closed',
                [UpdatedAt]     = GETDATE()
        WHERE   [TicketID]      = @TicketID
                AND [TicketStatus] != 'Closed'

        RETURN @@ROWCOUNT
    END
GO

/*
<summary>
Creator:            Edward McKeown
Created:            04/19/2026
Summary:            Retrieves all support tickets submitted by a specific user,
                    newest first. Backs the user-facing My Tickets list so users
                    can see the status of their own submissions.
                    CRS-SYS-40 — Create Support Ticket (self-service loop).
Last Updated By:    Edward McKeown
Last Updated:       04/19/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ----------------------------------------------------------------------------
print '' print '*** Creating sp_select_support_tickets_by_user ***'
GO
CREATE PROCEDURE [dbo].[sp_select_support_tickets_by_user]
(
    @UserID     [nvarchar](50)
)
AS
    BEGIN
        SELECT  [TicketID],
                [UserID],
                [TicketSubject],
                [TicketDescription],
                [TicketStatus],
                [ReviewerAssigned],
                [CreatedAt],
                [UpdatedAt]
        FROM    [dbo].[SupportTicket]
        WHERE   [UserID] = @UserID
        ORDER BY [CreatedAt] DESC
    END
GO


-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Retrieves the full warning and ban history for a specific user
                    from the existing RestrictedUser / Ban tables.
                    CRS-SYS-116 — View User Warning History.
                    Returns all restriction records for the user ordered by
                    DateIssued descending so the most recent appears first.
                    The admin can see the full disciplinary timeline in one view.
Last Updated By:    Edward McKeown
Last Updated:       03/29/2026
What Was Changed:   Initial Creation.
</summary>
*/
-- ================================================================================
print '' print '*** Creating sp_select_user_warning_history ***'
GO
CREATE PROCEDURE [dbo].[sp_select_user_warning_history]
(
    @UserID     [nvarchar](50)
)
AS
    BEGIN
        SELECT  [RestrictedUserID],
                [UserID],
                [RestrictedByUserID],
                [RestrictionType],
                [RestrictionReason],
                [RestrictedAt],
                [ExpirationDate],
                [RestrictionScope],
                [Active],
                [Notes]
        FROM    [dbo].[RestrictedUser]
        WHERE   [UserID] = @UserID
        ORDER BY [RestrictedAt] DESC
    END
GO

-- ================================================================================
/*
<summary>
Creator:            Edward McKeown
Created:            03/29/2026
Summary:            Sample data for SupportTicket — 20 records covering all
                    four statuses (Open / In Progress / Resolved / Closed)
                    for demo + dev use. Each user with a seeded account has
                    at least one ticket so the "My Tickets" list is populated
                    for the May 1 industry presentation.
 
                    Status distribution:
                      Open         : 6
                      In Progress  : 5
                      Resolved     : 5
                      Closed       : 4
 
                    ReviewerAssigned is only set on In Progress / Resolved /
                    Closed rows, mirroring realistic ticket flow. UpdatedAt
                    is set whenever ReviewerAssigned is set.
 
                    All UserIDs are hard-coded to match the base seed users
                    in add_values.sql; this block will fail with an FK
                    violation if those users have not yet been inserted,
                    which is the intended safeguard.
Last Updated By:    Edward McKeown
Last Updated:       04/19/2026
What Was Changed:   Expanded from 3 sample rows to 20 to cover every ticket
                    status and give each seeded user at least one ticket.
</summary>
*/
-- ============================================================================
print '' print '*** Inserting sample SupportTicket records ***'
GO
INSERT INTO [dbo].[SupportTicket]
       ([UserID], [TicketSubject], [TicketDescription],
        [TicketStatus], [ReviewerAssigned], [CreatedAt], [UpdatedAt])
VALUES
 
-- ─────────────────────────────────────────────────────────────────────────────
-- OPEN (6) — no reviewer yet, no UpdatedAt
-- ─────────────────────────────────────────────────────────────────────────────
(
    '44444444-4444-4444-4444-444444444444',       -- Sarah Wilson
    'Cannot log in to my account',
    'I have been trying to log in for the past two days and keep getting an invalid credentials error even after resetting my password. I have cleared my browser cache and tried a different computer with the same result.',
    'Open', NULL, DATEADD(DAY, -1, GETDATE()), NULL
),
(
    '55555555-5555-5555-5555-555555555555',       -- David Miller
    'Walk-in service list not loading',
    'The walk-in services page shows a spinning indicator and never finishes loading. I have tried both Chrome and Edge on two different machines.',
    'Open', NULL, DATEADD(DAY, -2, GETDATE()), NULL
),
(
    '66666666-6666-6666-6666-666666666666',       -- Laura Anderson
    'Announcement not showing on home page',
    'I posted an announcement yesterday for the upcoming food drive but it is not appearing on the home page for regular users. I verified the Begin Display date is in the past and the End Display date is next week.',
    'Open', NULL, DATEADD(DAY, -3, GETDATE()), NULL
),
(
    '55555555-5555-5555-5555-555555555555',       -- David Miller
    'Referral export to PDF missing fields',
    'When I export a referral record to PDF, the client phone number and preferred contact method are blank even though they are filled in on screen.',
    'Open', NULL, DATEADD(DAY, -4, GETDATE()), NULL
),
(
    '44444444-4444-4444-4444-444444444444',       -- Sarah Wilson
    'Cannot attach file to a donation request',
    'The "Attach Receipt" button on the Create Donation Request page does nothing when I click it. No error message appears.',
    'Open', NULL, DATEADD(DAY, -5, GETDATE()), NULL
),
(
    '11111111-1111-1111-1111-111111111111',       -- John Smith (Admin)
    'Dark mode toggle reverts on page reload',
    'Enabling dark mode in Settings persists for the current session, but when I close and reopen the browser the site is back to light mode. Happens in Chrome and Firefox.',
    'Open', NULL, DATEADD(DAY, -6, GETDATE()), NULL
),
 
-- ─────────────────────────────────────────────────────────────────────────────
-- IN PROGRESS (5) — reviewer assigned, UpdatedAt set
-- ─────────────────────────────────────────────────────────────────────────────
(
    '66666666-6666-6666-6666-666666666666',       -- Laura Anderson
    'Unable to save profile photo',
    'I select a new profile image and click Save. The page appears to refresh but the old photo is still shown. The new file is a 1.2 MB JPEG so it should be within any size limit.',
    'In Progress',
    '11111111-1111-1111-1111-111111111111',       -- John Smith (reviewer)
    DATEADD(DAY, -7, GETDATE()),
    DATEADD(DAY, -5, GETDATE())
),
(
    '55555555-5555-5555-5555-555555555555',       -- David Miller
    'Service provider search returns no results',
    'Searching for any service provider by name returns zero results even though the providers exist. The Service Areas filter seems to work correctly on its own.',
    'In Progress',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -8, GETDATE()),
    DATEADD(DAY, -4, GETDATE())
),
(
    '44444444-4444-4444-4444-444444444444',       -- Sarah Wilson
    'Appointment time shows wrong timezone',
    'When I book an appointment for 10:00 AM Central, the confirmation email shows 11:00 AM. Other users on the team are reporting the same thing.',
    'In Progress',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -9, GETDATE()),
    DATEADD(DAY, -6, GETDATE())
),
(
    '66666666-6666-6666-6666-666666666666',       -- Laura Anderson
    'Course list missing the Spring 2026 offerings',
    'The Education page Course List only shows courses through Fall 2025. The Spring 2026 courses I added last week are not visible, though they appear in the admin Course Management page.',
    'In Progress',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -10, GETDATE()),
    DATEADD(DAY, -2, GETDATE())
),
(
    '55555555-5555-5555-5555-555555555555',       -- David Miller
    'Meeting notes text box loses focus every few seconds',
    'While typing notes on the meeting detail page, the cursor jumps out of the text area every 3-4 seconds. Looks like something is re-rendering the page.',
    'In Progress',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -11, GETDATE()),
    DATEADD(DAY, -7, GETDATE())
),
 
-- ─────────────────────────────────────────────────────────────────────────────
-- RESOLVED (5) — reviewer + UpdatedAt set
-- ─────────────────────────────────────────────────────────────────────────────
(
    '44444444-4444-4444-4444-444444444444',       -- Sarah Wilson
    'Password reset email not arriving',
    'After requesting a password reset, the email never arrives. Resolved after the user checked their spam folder and added us to their safe-senders list.',
    'Resolved',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -12, GETDATE()),
    DATEADD(DAY, -10, GETDATE())
),
(
    '66666666-6666-6666-6666-666666666666',       -- Laura Anderson
    'Shipment page shows "Access Denied" briefly',
    'When navigating to the Shipments page, an "Access Denied" flash appears before the page loads correctly. Fix was to update the role check in the controller.',
    'Resolved',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -13, GETDATE()),
    DATEADD(DAY, -11, GETDATE())
),
(
    '55555555-5555-5555-5555-555555555555',       -- David Miller
    'Inventory count off by one after delete',
    'After deleting a line item on the inventory view, the total count at the top of the page did not update until I refreshed. Resolved with a client-side refresh hook.',
    'Resolved',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -14, GETDATE()),
    DATEADD(DAY, -12, GETDATE())
),
(
    '11111111-1111-1111-1111-111111111111',       -- John Smith (Admin filed own ticket)
    'Long session times out mid-form',
    'Filling out a long donation record the session expired before I finished and I lost the draft. Resolved by bumping session timeout to 60 minutes for authenticated users.',
    'Resolved',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -15, GETDATE()),
    DATEADD(DAY, -13, GETDATE())
),
(
    '44444444-4444-4444-4444-444444444444',       -- Sarah Wilson
    'Mobile layout cuts off Cancel button',
    'On iPhone Safari the Cancel button on the Create Request page is hidden off the right edge of the screen. Resolved by wrapping the button row in the responsive flex container.',
    'Resolved',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -16, GETDATE()),
    DATEADD(DAY, -14, GETDATE())
),
 
-- ─────────────────────────────────────────────────────────────────────────────
-- CLOSED (4) — reviewer + UpdatedAt set
-- ─────────────────────────────────────────────────────────────────────────────
(
    '55555555-5555-5555-5555-555555555555',       -- David Miller
    'Request to change display name',
    'Asked to change the display name on his account. Resolved and the user confirmed the fix; ticket closed.',
    'Closed',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -17, GETDATE()),
    DATEADD(DAY, -15, GETDATE())
),
(
    '66666666-6666-6666-6666-666666666666',       -- Laura Anderson
    'Vehicle listing duplicated after edit',
    'A vehicle appeared twice in the list after editing it once. Root cause was a double-submit on the Save button. Fix deployed, ticket closed.',
    'Closed',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -18, GETDATE()),
    DATEADD(DAY, -16, GETDATE())
),
(
    '11111111-1111-1111-1111-111111111111',       -- John Smith (Admin)
    'Error page shows raw stack trace to users',
    'In a certain failure path the generic error page showed the full .NET stack trace instead of the friendly message. Fixed in CRS-ERR-540 rollout.',
    'Closed',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -19, GETDATE()),
    DATEADD(DAY, -17, GETDATE())
),
(
    '44444444-4444-4444-4444-444444444444',       -- Sarah Wilson
    'Suggestion: add keyboard shortcut for search',
    'Feature request rather than a defect. Triaged as future enhancement, not in Sprint 4 scope. Closed with a note to reopen for the next sprint planning.',
    'Closed',
    '11111111-1111-1111-1111-111111111111',
    DATEADD(DAY, -21, GETDATE()),
    DATEADD(DAY, -20, GETDATE())
)
GO
