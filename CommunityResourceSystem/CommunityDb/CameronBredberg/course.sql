USE [communityDb]
GO

print '' print '*** Cameron Bredberg Course File Begins ***'
GO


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

print '' print '*** inserting Mockaroo course test records'
GO
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('15151515-1515-1515-1515-151515151515', 'Research Nurse', 'Interview Skills', 'Lightweight and durable tent for camping trips.', 'Camping Equipment', 5);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('15151515-1515-1515-1515-151515151515', 'Internal Auditor', 'Interview Skills', 'Frozen cauliflower bites coated in spicy buffalo sauce.', 'Frozen Veggie Snacks', 4);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('15151515-1515-1515-1515-151515151515', 'Statistician I', 'Interview Skills', 'Stylish case with magnetic closure for smartphones.', 'Mobile Accessories', 6);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('35353535-3535-3535-3535-353535353535', 'Statistician I', 'Interview Skills', 'Gourmet potato skins loaded with cheddar cheese and bacon.', 'Frozen Appetizers', 2);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('35353535-3535-3535-3535-353535353535', 'Nuclear Power Engineer', 'Interview Skills', 'Fresh and tart organic green apples, great for snacking or baking.', 'Fruits', 3);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('35353535-3535-3535-3535-353535353535', 'Actuary', 'Supervisory Skills', 'A whole free-range chicken, ready for roasting.', 'Poultry', 3);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('35353535-3535-3535-3535-353535353535', 'Recruiting Manager', 'Cooking', 'Compact alarm for personal safety and security.', 'Self-Defense Tools', 3);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('41414141-4141-4141-4141-414141414141', 'General Manager', 'Cooking', 'Windshield sunshade for car interior protection.', 'Automotive Accessories', 5);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('41414141-4141-4141-4141-414141414141', 'Health Coach IV', 'Cooking', 'Freshly sliced cucumbers, great for salads or snacking.', 'Fresh Cut Vegetables', 3);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('41414141-4141-4141-4141-414141414141', 'Senior Sales Associate', 'Cooking', 'Multi-functional gloves for planting without tools.', 'Gardening Accessories', 0);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('41414141-4141-4141-4141-414141414141', 'Electrical Engineer', 'Cooking', 'Crunchy crackers topped with real cheddar cheese flavor.', 'Savory Snacks', 6);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('56565656-5656-5656-5656-565656565656', 'Automation Specialist IV', 'Reading', 'A bright and zesty dressing perfect for salads and tacos.', 'Dressing', 1);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('56565656-5656-5656-5656-565656565656', 'Environmental Specialist', 'Reading', 'Sanitary holder that ensures your toothbrush stays clean.', 'Oral Care & Hygiene', 1);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('56565656-5656-5656-5656-565656565656', 'Environmental Specialist', 'Reading', 'A timeless baseball cap that adds a sporty touch to any outfit.', 'Headwear', 0);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('47474747-4747-4747-4747-474747474747', 'Pharmacist', 'Reading', 'Frozen green peas, a great addition to meals.', 'Frozen Vegetables', 2);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('47474747-4747-4747-4747-474747474747', 'Junior Executive', 'ESA', 'Golden-brown fritters made with sweet corn.', 'Frozen Appetizers', 10);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('47474747-4747-4747-4747-474747474747', 'Senior Editor', 'ESA', 'Tablet for digital drawing and illustration work.', 'Digital Art Supplies', 2);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('62626262-6262-6262-6262-626262626262', 'Legal Assistant', 'ESA', 'Bright LED flashlight with adjustable beam.', 'Camping Equipment', 5);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('98989898-9898-9898-9898-989898989898', 'Financial Advisor', 'ESA', 'Rotating spice rack with 20 spice jars.', 'Kitchen Storage & Organization', 9);
insert into Course (ServiceProviderID, CourseName, CourseCategory, CourseDescription, CourseSyllabus, CourseCredits) values ('98989898-9898-9898-9898-989898989898', 'Senior Editor', 'ESA', 'Stylish wine rack to store and display bottles.', 'Home Organization', 8);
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

print '' print '*** creating procedure sp_select_all_active_courses'
GO
CREATE PROCEDURE [dbo].[sp_select_all_active_courses]
AS
	BEGIN
		SELECT  [CourseID], [ServiceProviderID], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits], [CreatedAt], [UpdatedAt], [Active]
		FROM     [dbo].[Course]
		WHERE [Active] = 1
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


print '' print '*** creating procedure sp_update_course_by_id'
GO
CREATE PROCEDURE [dbo].[sp_update_course_by_id]
(
	@CourseID			[int],      
	@OldServiceProviderID	[nvarchar](50),
	@OldCourseName         [nvarchar](100),
	@OldCourseCategory     [nvarchar](100),
	@OldCourseDescription	[nvarchar](500),
	@OldCourseSyllabus		[text],
	@OldCourseCredits		[int],
  
	@NewServiceProviderID	[nvarchar](50),
	@NewCourseName         [nvarchar](100),
	@NewCourseCategory     [nvarchar](100),
	@NewCourseDescription	[nvarchar](500),
	@NewCourseSyllabus		[text],
	@NewCourseCredits		[int]
)
AS
	BEGIN
	UPDATE [dbo].[Course]
	SET   
		[ServiceProviderID] = @NewServiceProviderID,
		[CourseName] = @NewCourseName,
		[CourseCategory] = @NewCourseCategory,
		[CourseDescription] = @NewCourseDescription,
		[CourseSyllabus] = @NewCourseSyllabus,
		[CourseCredits] = @NewCourseCredits,
		[UpdatedAt] = GETDATE()
	WHERE
		[CourseID] = @CourseID
		AND [ServiceProviderID] = @OldServiceProviderID
		AND [CourseName] = @OldCourseName       
		AND [CourseCategory] = @OldCourseCategory   
		AND [CourseDescription] = @OldCourseDescription
		AND [CourseSyllabus] LIKE CONCAT('%', @OldCourseSyllabus, '%')	
		AND [CourseCredits] = @OldCourseCredits
    RETURN @@ROWCOUNT
END
GO 

print '' print '*** Creating procedure sp_deactivate_a_course_by_id'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_a_course_by_id]
(
	@CourseID	[int]
)
AS
BEGIN
	UPDATE [dbo].[Course]
	SET
		[Active] = 0,
		[UpdatedAT] = GETDATE()
	WHERE [CourseID] = @CourseID
	RETURN @@ROWCOUNT
END
GO

print '' print '*** Creating procedure sp_reactivate_a_course_by_id'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_a_course_by_id]
(
	@CourseID	[int]
)
AS
BEGIN
	UPDATE [dbo].[Course]
	SET
		[Active] = 1,
		[UpdatedAT] = GETDATE()
	WHERE [CourseID] = @CourseID
	RETURN @@ROWCOUNT
END
GO


print '' print '*** Creating sp_select_courses_by_user_id'
GO
CREATE PROCEDURE [dbo].[sp_select_courses_by_user_id]
(
	@UserID	[nvarchar](50)
)
AS
BEGIN
	SELECT
		 [CourseID], [ServiceProviderID], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits], [Course].[CreatedAt], [Course].[UpdatedAt], [Course].[Active]
	FROM [dbo].[Course]
		JOIN [dbo].[ServiceProvider]
			ON [Course].[ServiceProviderID] = [ServiceProvider].[ProviderID]
	WHERE
		[ServiceProvider].[UserID] = @UserID
		ORDER BY [CourseName] ASC
END
GO

print '' print '*** Creating sp_select_all_active_courses_vm'
GO
CREATE PROCEDURE [dbo].[sp_select_all_active_courses_vm]
AS
BEGIN
	SELECT
		 [CourseID], [ServiceProvider].[OrganizationName], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits]
	FROM [dbo].[Course]
		JOIN [dbo].[ServiceProvider]
			ON [Course].[ServiceProviderID] = [ServiceProvider].[ProviderID]
	WHERE [Course].[Active] = 1
	ORDER BY [CourseName] ASC
END
GO

print '' print '*** Creating sp_select_all_courses_vm'
GO
CREATE PROCEDURE [dbo].[sp_select_all_courses_vm]
AS
BEGIN
	SELECT
		 [CourseID], [ServiceProvider].[OrganizationName], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits], [Course].[Active], [Course].[ServiceProviderID]
	FROM [dbo].[Course]
		JOIN [dbo].[ServiceProvider]
			ON [Course].[ServiceProviderID] = [ServiceProvider].[ProviderID]
	ORDER BY [CourseName] ASC
END
GO

print '' print '*** Creating sp_select_courses_filtered'
GO
CREATE PROCEDURE [dbo].[sp_select_courses_filtered]
(
	@ServiceProviderID	[nvarchar](50) = NULL,
	@CourseName       	[nvarchar](100) = NULL,
	@CourseCategory   	[nvarchar](100) = NULL
)
AS
BEGIN
	SELECT
		 [CourseID], [ServiceProviderID], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits], [CreatedAt], [UpdatedAt], [Active]
	FROM [dbo].[Course]
	WHERE
		(@ServiceProviderID IS NULL OR [ServiceProviderID] = @ServiceProviderID)
		AND (@CourseName IS NULL OR [CourseName] = @CourseName)
		AND (@CourseCategory IS NULL OR [CourseCategory] = @CourseCategory)
		ORDER BY [CourseName] ASC
END
GO

-- add provider name so join on provider table
-- 
print '' print '*** Creating sp_search_courses'
GO

CREATE PROCEDURE [dbo].[sp_search_courses]
(
	@ServiceProviderID	[nvarchar](50) = NULL,
	@CourseName       	[nvarchar](100) = NULL,
	@CourseCategory   	[nvarchar](100) = NULL,
	@CourseDescription  [nvarchar](500),
	@CourseSyllabus     [text],
	@CourseCredits	    [int],
	@Active				[bit] = NULL
)
AS
BEGIN
	SELECT
		 [CourseID], [ServiceProviderID], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits], [CreatedAt], [UpdatedAt], [Active]
	FROM [dbo].[Course]
	WHERE
		(@ServiceProviderID IS NULL OR [ServiceProviderID] LIKE CONCAT('%', @ServiceProviderID, '%'))
		AND (@CourseName IS NULL OR [CourseName] LIKE CONCAT('%', @CourseName, '%'))
		AND (@CourseCategory IS NULL OR [CourseCategory] LIKE CONCAT('%', @CourseCategory, '%'))
		AND (@CourseDescription IS NULL OR [CourseDescription] LIKE CONCAT('%', @CourseDescription, '%'))
		AND (@CourseSyllabus IS NULL OR [CourseSyllabus] LIKE CONCAT('%', @CourseSyllabus, '%'))
		AND (@CourseCredits IS NULL OR [CourseCredits] = @CourseCredits)
		AND (@Active IS NULL OR [Active] = @Active)
		ORDER BY [CourseName] ASC
END
GO

print '' print '*** creating procedure sp_select_course_vm_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_course_vm_by_id]
(
    @CourseID [int]
)
AS
	BEGIN
		SELECT  [CourseID], [OrganizationName], [CourseName], [CourseCategory], 
            [CourseDescription], [CourseSyllabus], [CourseCredits]
		FROM     [dbo].[Course]
				JOIN [dbo].[ServiceProvider]
			ON [Course].[ServiceProviderID] = [ServiceProvider].[ProviderID]
        WHERE   [CourseID] = @CourseID
	END
GO





print '' print '*** Cameron Bredberg Course File Ends ***'
GO