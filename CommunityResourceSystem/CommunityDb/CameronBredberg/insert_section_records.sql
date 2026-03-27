/*
<Summary>
Creator: Cameron Bredberg
Created: 2026-03-21
Summary: Add more records to Sections Table
Last Updated By: Cameron Bredberg
Last Updated: 2026-03-21
What Was Changed: Initial Creation
<Summary>
*/

USE [communityDb]
GO

print '' print '*** Cameron Bredberg Insert Course Sections File Begins ***'
GO

BEGIN
	INSERT INTO [dbo].[Section]
	
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES(
		'Nvar-Sec22',
		'100002',
		'Nvar-Inst2',
		'Nvar-Loc2',
		'25',
		0,
		'2026-02-03',
		'2026-05-16',
		'10:30',
		'11:45',
		'10:30',
		'11:45',
		'2026-02-11',
		NULL,
		NULL,
		1
	)
END

BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec3',
		'100003',
		'Nvar-Inst3',
		'Nvar-Loc3',
		'40',
		1,
		'2026-02-04',
		'2026-05-17',
		NULL,
		NULL,
		NULL,
		NULL,
		'2026-02-12',
		NULL,
		NULL,
		1
	)
END

BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec4',
		'100004',
		'Nvar-Inst4',
		'Nvar-Loc1',
		'35',
		0,
		'2026-02-05',
		'2026-05-18',
		'13:00',
		'14:15',
		'13:00',
		'14:15',
		'2026-02-13',
		NULL,
		NULL,
		1
	)
END

BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec5',
		'100005',
		'Nvar-Inst5',
		'Nvar-Loc2',
		'20',
		0,
		'2026-02-06',
		'2026-05-19',
		'15:00',
		'16:15',
		'15:00',
		'16:15',
		'2026-02-14',
		NULL,
		NULL,
		1
	)
END

BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec6',
		'100006',
		'Nvar-Inst6',
		'Nvar-Loc3',
		'50',
		1,
		'2026-02-07',
		'2026-05-20',
		NULL,
		NULL,
		NULL,
		NULL,
		'2026-02-15',
		NULL,
		NULL,
		1
	)
END

BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES (
		'Nvar-Sec7',
		'100007',
		'Nvar-Inst7',
		'Nvar-Loc1',
		'45',
		0,
		'2026-02-08',
		'2026-05-21',
		'08:00',
		'09:15',
		'08:00',
		'09:15',
		'2026-02-16',
		NULL,
		NULL,
		1
	)
END

BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec8',
		'100001',
		'Nvar-Inst8',
		'Nvar-Loc2',
		'30',
		0,
		'2026-02-09',
		'2026-05-22',
		'11:00',
		'12:15',
		'11:00',
		'12:15',
		'2026-02-17',
		NULL,
		NULL,
		1
	)
END



print '' print '*** creating procedure sp_select_sections_for_course'
GO
CREATE PROCEDURE [dbo].[sp_select_sections_for_course]
(
    @CourseID [int]
)
AS
	BEGIN
		SELECT  
		[SectionID],
		[CourseID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
		FROM     [dbo].[Section]
        WHERE   [CourseID] = @CourseID
	END
GO

print '' print '*** Cameron Bredberg Insert Course Sections File Ends ***'
GO