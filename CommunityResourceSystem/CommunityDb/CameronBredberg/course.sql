USE [communityDb]

print '' print '*** Cameron Bredberg Folder Begins ***'
GO

/*
<Summary>
Creator: Cameron Bredberg
Created: 2026-01-28
Summary: Dummy Service Provider Table
Last Updated By: Cameron Bredberg
Last Updated: 2026-01-28
What Was Changed: Initial Creation
<Summary>
*/

/*
print '' print '*** creating dummy service provider table'
GO
CREATE TABLE [dbo].[ServiceProvider] (
	[ServiceProviderID]	[int] IDENTITY(1000000, 1)	NOT NULL,
	[GivenName]			[nvarchar](50)				NOT NULL,
	[FamilyName]		[nvarchar](100)				NOT NULL,
	
	CONSTRAINT [pk_serviceproviderid] PRIMARY KEY([ServiceProviderID] ASC)
)
GO

print '' print '*** inserting service provider  test records'
GO
INSERT INTO [dbo].[ServiceProvider]
		([GivenName], [FamilyName])
	VALUES
        ('Joanne', 'Romas'),
        ('Xander', 'Smith')
GO
*/

/*
<Summary>
Creator: Cameron Bredberg
Created: 2026-01-26
Summary: Create a Course
Last Updated By: Cameron Bredberg
Last Updated: 2026-01-28
What Was Changed: removed needed materials and individual expectations
<Summary>
*/

print '' print '*** Creating Course table ***'
GO
CREATE TABLE [dbo].[Course] (

    [CourseID]          [int] IDENTITY(100000,1)	NOT NULL,
    [ServiceProviderID] [nvarchar](50)	NOT NULL,
    [CourseName]        [nvarchar](100)	NOT NULL,
    [CourseCategory]    [nvarchar](100)	NOT NULL	DEFAULT "No Category Provided",
    [CourseDescription] [nvarchar](500)	NOT NULL,
    [CourseSyllabus]	[text]	NOT NULL,
    [CourseCredits]		[int]	NOT NULL	DEFAULT 0,
    [CreatedAt]			[datetime]	DEFAULT GETDATE(),
    [UpdatedAt]			[datetime]	DEFAULT GETDATE(),
    [Active]			[bit]		DEFAULT 1,
	
	CONSTRAINT [pk_courseid] PRIMARY KEY([CourseID] ASC),
	CONSTRAINT [fk_serviceprovider_serviceproviderid] FOREIGN KEY([ServiceProviderID])
		REFERENCES [ServiceProvider]([ProviderID])
)
GO

print '' print '*** inserting course test records'
GO
INSERT INTO [dbo].[Course]
(
    [ServiceProviderID],
    [CourseName],
    [CourseCategory],
    [CourseDescription],
    [CourseSyllabus],
    [CourseCredits]
)
VALUES
	('47474747-4747-4747-4747-474747474747', 'Algebra 101', 'Math', 'Math description', 'Math syllabus', '1'),
	('47474747-4747-4747-4747-474747474747', 'Baking', 'Cooking', 'Cooking description', 'Cooking syllabus', '1')
GO

print '' print '*** creating procedure sp_insert_course'
GO
CREATE PROCEDURE [dbo].[sp_insert_course]
	(
        @ServiceProviderID  [nvarchar](50),
        @CourseName         [nvarchar](100),
        @CourseCategory     [nvarchar](100),
        @CourseDescription  [nvarchar](500),
        @CourseSyllabus     [text],
        @CourseCredits	    [int]
	)
AS
	BEGIN
		INSERT INTO [dbo].[Course]
			([ServiceProviderID], [CourseName], [CourseCategory], [CourseDescription], [CourseSyllabus], [CourseCredits]) 
		VALUES
			(@ServiceProviderID, @CourseName, @CourseCategory, @CourseDescription, @CourseSyllabus, @CourseCredits)
		SELECT 	SCOPE_IDENTITY()

	END
GO

print '' print '*** creating procedure sp_select_all_courses'
GO
CREATE PROCEDURE [dbo].[sp_select_all_courses]
AS
	BEGIN
		SELECT  [CourseID], [ServiceProviderID], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits], [CreatedAt], [UpdatedAt], [Active]
		FROM     [dbo].[Course]
		ORDER BY [CourseName]
	END
GO


print '' print '*** creating procedure sp_select_course_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_course_by_id]
(
    @CourseID [int]
)
AS
	BEGIN
		SELECT  [CourseID], [ServiceProviderID], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits], [CreatedAt], [UpdatedAt], [Active]
		FROM     [dbo].[Course]
        WHERE   [CourseID] = @CourseID
	END
GO


print '' print '*** Cameron Bredberg Folder Ends ***'
GO
