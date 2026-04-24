/*
================================================================================
    Community Resource Support (CRS) System
    Task New Features - Sample Data Script
================================================================================

    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Inserts sample Task rows with future dates so the four new task
             features can be verified end-to-end. Covers five distinct TaskTypes
             across three difficulty levels so every filter combination has
             matching data. Run this script AFTER Task_New_Features.sql.

    User Stories Covered:
        CRS-VT-81:  View Upcoming Tasks — date/location filter
        CRS-VT-23:  Filter Tasks By Type — type filter dropdown
        CRS-VT-24:  View Task Requirements — difficulty + physical requirements
        CRS-VT-86:  Set Preferred Task Types — preference save/load

    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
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
-- UPDATE EXISTING TASKS
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Updates the two original seed Task rows that were inserted with the
             default TaskType = 'General'. Assigns meaningful types and difficulty
             values so existing data is not left with placeholder defaults.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Updating existing Task rows with TaskType / Difficulty / PhysicalRequirements ***'
GO
UPDATE dbo.[Task]
SET
    [TaskType]             = 'Food Distribution',
    [Difficulty]           = 'Light',
    [PhysicalRequirements] = 'Ability to lift up to 20 lbs. Standing for up to 2 hours.'
WHERE [TaskDescription] LIKE '%food boxes%'
  AND [TaskType] = 'General';

UPDATE dbo.[Task]
SET
    [TaskType]             = 'Administrative',
    [Difficulty]           = 'Light',
    [PhysicalRequirements] = NULL
WHERE [TaskDescription] LIKE '%legal clinic%'
  AND [TaskType] = 'General';
GO

-- ============================================================================
-- SAMPLE DATA INSERTION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Inserts six future-dated Task rows covering five TaskTypes and three
             difficulty levels. Uses DATEADD so dates stay in the future regardless
             of when the script runs. GroupID is pulled dynamically from the Group
             table so the foreign key constraint is satisfied in any environment.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting future-dated Task rows ***'
GO
DECLARE @GroupID INT;
SELECT TOP 1 @GroupID = [GroupID] FROM dbo.[Group] ORDER BY [GroupID];

INSERT INTO dbo.[Task]
(
    [GroupID], [TaskDescription], [Address], [Phone], [Email], [TaskDate],
    [ExpectationBefore], [ExpectationDuring], [ExpectationAfter],
    [TaskStatus], [TaskType], [Difficulty], [PhysicalRequirements]
)
VALUES
(
    @GroupID,
    'Sort and pack food boxes at the community pantry.',
    '1234 Main St, Cedar Rapids, IA 52401', '3195550101', 'pantry@crs.org',
    DATEADD(DAY, 10, GETDATE()),
    'Arrive 15 minutes early and sign in at the front desk.',
    'Sort donated items and pack weekly food boxes for families.',
    'Clean your station and confirm box count with the coordinator.',
    'Active', 'Food Distribution', 'Light',
    'Ability to stand for 2 hours. Light lifting up to 20 lbs.'
),
(
    @GroupID,
    'Help a senior resident move furniture and boxes to a new unit.',
    '450 Oak Ave, Iowa City, IA 52240', '3195550303', 'housing@crs.org',
    DATEADD(DAY, 14, GETDATE()),
    'Wear closed-toe shoes and bring work gloves if possible.',
    'Carry boxes and furniture from unit 2A to unit 5C on the same floor.',
    'Reassemble furniture and confirm the resident is settled.',
    'Active', 'Moving Assistance', 'Heavy',
    'Must be able to lift 50 lbs repeatedly. No back or shoulder injuries.'
),
(
    @GroupID,
    'Community park clean-up and graffiti removal.',
    '200 Riverside Dr, Cedar Rapids, IA 52405', '3195550404', 'parks@crs.org',
    DATEADD(DAY, 20, GETDATE()),
    'Bring water and sunscreen. Tools are provided on site.',
    'Collect litter, paint over graffiti, and replant uprooted shrubs.',
    'Return all tools and report any safety hazards to the lead.',
    'Active', 'Cleanup', 'Moderate',
    'Outdoor work. Ability to bend and kneel. Standing 3-4 hours.'
),
(
    @GroupID,
    'Data entry and file organization for the community resource office.',
    '555 7th Ave, Marion, IA 52302', '3195550505', 'admin@crs.org',
    DATEADD(DAY, 7, GETDATE()),
    'Bring a valid photo ID for building access.',
    'Enter client intake forms into the digital system and alphabetize paper files.',
    'Confirm record count with the office manager before leaving.',
    'Active', 'Administrative', 'Light', NULL
),
(
    @GroupID,
    'Lead a one-hour reading and study session for at-risk youth.',
    '321 Collins Rd NE, Cedar Rapids, IA 52402', '3195550606', 'youth@crs.org',
    DATEADD(DAY, 17, GETDATE()),
    'Review the reading materials emailed to you beforehand.',
    'Guide 4-6 students through a reading exercise and answer questions.',
    'Complete the session log and notify the coordinator of any concerns.',
    'Active', 'Youth Mentoring', 'Moderate',
    'No physical requirements. Background check required before first session.'
),
(
    @GroupID,
    'Deliver pre-packed meal bags to homebound elderly residents.',
    '100 7th St, Marion, IA 52302', '3195550707', 'meals@crs.org',
    DATEADD(DAY, 25, GETDATE()),
    'Pick up meal bags from the pantry before 9 AM.',
    'Deliver to 8-10 addresses on the assigned route. Record each delivery.',
    'Return the delivery log and any uncollected bags to the pantry.',
    'Active', 'Food Distribution', 'Moderate',
    'Must have a valid driver license and reliable vehicle.'
);
GO

-- ============================================================================
print '' print '*** Ending Mouftaou Orou Dramani ***'
GO
