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
    [CourseCategory]    [nvarchar](100)	NOT NULL	DEFAULT 'No Category Provided',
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

-- =============================================================================
-- DROP-IN REPLACEMENT for the Mockaroo block in Cameron Bredberg's course.sql
--
-- Replaces everything from:
--     print '' print '*** inserting Mockaroo course test records'
-- through the trailing GO immediately before:
--     print '' print '*** creating procedure sp_insert_course'
--
-- Preserved exactly:
--   - All 20 ServiceProviderID GUIDs (FK to ServiceProvider.ProviderID)
--   - All CourseCategory values ('Interview Skills', 'Cooking', 'Reading',
--     'Supervisory Skills', 'ESA')
--   - All CourseCredits values
--   - Row count (20) and ordering
--   - The "Mockaroo" print line is kept (renamed slightly) so the build log
--     line count is identical
--
-- Replaced:
--   - CourseName: was scrambled job titles ("Statistician I",
--     "Nuclear Power Engineer", etc.) — now realistic course names matching
--     the row's CourseCategory
--   - CourseDescription: was scrambled food/product descriptions — now real
--     course descriptions matching the course name
--   - CourseSyllabus: was scrambled product categories ("Mobile Accessories",
--     "Frozen Veggie Snacks", etc.) — now real syllabus topic outlines
--
-- Last Updated By: Edward McKeown
-- Last Updated:    04/30/2026
-- =============================================================================

print '' print '*** inserting course test records (additional)'
GO
INSERT INTO [dbo].[Course]
    ([ServiceProviderID], [CourseName], [CourseCategory], [CourseDescription], [CourseSyllabus], [CourseCredits])
VALUES
    -- Interview Skills track (rows 1-5)
    ('15151515-1515-1515-1515-151515151515', 'Resume Building Fundamentals', 'Interview Skills', 'Learn how to write a clear, modern resume that highlights your skills and experience for todays job market.', 'Week 1: Resume formats; Week 2: Action verbs and accomplishment statements; Week 3: Tailoring to job postings; Week 4: ATS optimization', 5),
    ('15151515-1515-1515-1515-151515151515', 'Interview Preparation Workshop', 'Interview Skills', 'Practice common interview questions, learn the STAR method, and build confidence through mock interviews.', 'Week 1: Common questions and the STAR method; Week 2: Researching employers; Week 3: Mock interview practice; Week 4: Salary negotiation basics', 4),
    ('15151515-1515-1515-1515-151515151515', 'Professional Communication Skills', 'Interview Skills', 'Develop the verbal and written communication skills needed in professional workplace settings.', 'Week 1: Active listening; Week 2: Professional email writing; Week 3: Phone and video etiquette; Week 4: Workplace conversations', 6),
    ('35353535-3535-3535-3535-353535353535', 'Job Search Strategies', 'Interview Skills', 'Effective approaches to finding job openings, networking, and following up with potential employers.', 'Week 1: Job board navigation; Week 2: Networking fundamentals; Week 3: LinkedIn essentials; Week 4: Application tracking and follow-up', 2),
    ('35353535-3535-3535-3535-353535353535', 'Cover Letter Workshop', 'Interview Skills', 'Write compelling cover letters that complement your resume and capture employer attention.', 'Week 1: Cover letter structure; Week 2: Opening statements; Week 3: Connecting experience to job requirements; Week 4: Final review and editing', 3),

    -- Supervisory Skills (row 6)
    ('35353535-3535-3535-3535-353535353535', 'Introduction to Team Leadership', 'Supervisory Skills', 'Foundational skills for new and aspiring supervisors, focused on motivating teams and managing performance.', 'Week 1: Leadership styles; Week 2: Setting expectations; Week 3: Giving feedback; Week 4: Conflict resolution basics', 3),

    -- Cooking track (rows 7-11)
    ('35353535-3535-3535-3535-353535353535', 'Healthy Meals on a Budget', 'Cooking', 'Plan and prepare nutritious meals for families using affordable ingredients and basic kitchen equipment.', 'Week 1: Meal planning fundamentals; Week 2: Shopping on a budget; Week 3: Batch cooking techniques; Week 4: Storing and reheating safely', 3),
    ('41414141-4141-4141-4141-414141414141', 'Knife Skills and Kitchen Safety', 'Cooking', 'Learn proper knife handling, basic cuts, and food safety practices for home cooking.', 'Week 1: Knife types and care; Week 2: Basic cutting techniques; Week 3: Cross-contamination and food storage; Week 4: First-aid basics in the kitchen', 5),
    ('41414141-4141-4141-4141-414141414141', 'Basic Baking Essentials', 'Cooking', 'Introduction to home baking covering breads, biscuits, and simple desserts using common ingredients.', 'Week 1: Measuring and ingredient basics; Week 2: Quick breads and biscuits; Week 3: Cookies and bars; Week 4: Simple cakes and frostings', 3),
    ('41414141-4141-4141-4141-414141414141', 'One-Pot Family Meals', 'Cooking', 'Simple, satisfying meals you can make in a single pot or pan with minimal cleanup.', 'Week 1: Soups and stews; Week 2: Sheet-pan dinners; Week 3: Skillet meals; Week 4: Slow cooker recipes', 0),
    ('41414141-4141-4141-4141-414141414141', 'Cooking with Pantry Staples', 'Cooking', 'Make complete meals using shelf-stable ingredients commonly available at food pantries.', 'Week 1: Beans and legumes; Week 2: Rice and grains; Week 3: Canned proteins; Week 4: Putting it all together', 6),

    -- Reading track (rows 12-15)
    ('56565656-5656-5656-5656-565656565656', 'Adult Basic Reading I', 'Reading', 'Build foundational reading skills for adults at the early-reader level. Small-group setting with one-on-one support.', 'Week 1: Letter sounds and blending; Week 2: Common sight words; Week 3: Reading short sentences; Week 4: First short stories', 1),
    ('56565656-5656-5656-5656-565656565656', 'Adult Basic Reading II', 'Reading', 'Continuing reading instruction for learners ready to tackle longer passages and more complex texts.', 'Week 1: Paragraph comprehension; Week 2: Context clues; Week 3: Reading for meaning; Week 4: Reading aloud with confidence', 1),
    ('56565656-5656-5656-5656-565656565656', 'Reading for Daily Life', 'Reading', 'Practical reading skills focused on everyday documents like bills, leases, prescription labels, and forms.', 'Week 1: Bills and statements; Week 2: Lease and rental documents; Week 3: Medical labels and instructions; Week 4: Government forms', 0),
    ('47474747-4747-4747-4747-474747474747', 'Reading Comprehension for the GED', 'Reading', 'Targeted reading practice for adults preparing for the GED exam, focused on the reading comprehension section.', 'Week 1: Test format overview; Week 2: Identifying main ideas; Week 3: Inference and supporting details; Week 4: Practice tests and review', 2),

    -- ESA track (rows 16-20)
    ('47474747-4747-4747-4747-474747474747', 'English for Speakers of Other Languages I', 'ESA', 'Beginning English language instruction focused on conversational skills and survival vocabulary for daily life.', 'Week 1-2: Greetings and introductions; Week 3-4: Numbers, time, and money; Week 5-6: Food and shopping; Week 7-8: Health and emergencies', 10),
    ('47474747-4747-4747-4747-474747474747', 'English for Speakers of Other Languages II', 'ESA', 'Intermediate English instruction building on ESA I, with emphasis on workplace and community communication.', 'Week 1-2: Workplace vocabulary; Week 3-4: Schools and parent-teacher communication; Week 5-6: Banking and housing; Week 7-8: Civic engagement', 2),
    ('62626262-6262-6262-6262-626262626262', 'Citizenship Preparation', 'ESA', 'Prepare for the U.S. naturalization interview and civics test. Practice the 100 civics questions and reading/writing portions.', 'Week 1-2: U.S. history overview; Week 3-4: Government and civics; Week 5-6: Reading and writing practice; Week 7-8: Mock interviews', 5),
    ('98989898-9898-9898-9898-989898989898', 'Financial Literacy Basics', 'ESA', 'Practical money management skills including budgeting, saving, banking, and understanding credit.', 'Week 1-2: Budgeting fundamentals; Week 3-4: Bank accounts and savings; Week 5-6: Understanding credit; Week 7-8: Avoiding financial scams', 9),
    ('98989898-9898-9898-9898-989898989898', 'Computer Skills for Everyday Life', 'ESA', 'Learn the digital skills needed for job applications, online banking, telehealth, and family communication.', 'Week 1-2: Mouse, keyboard, and the desktop; Week 3-4: Email and the internet; Week 5-6: Online forms and accounts; Week 7-8: Video calls and document basics', 8)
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