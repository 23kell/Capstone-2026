print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** creating table Post'
GO
CREATE TABLE [dbo].[Post] (
    [PostID]            [int] IDENTITY(100000, 1)   NOT NULL,
    [UserID]            [nvarchar](50)              NOT NULL,
    [ParentPostID]      [int]                       NULL,
    [CategoryID]        [int]                       NULL,
    [Title]             [nvarchar](150)
        COLLATE Latin1_General_100_CI_AS_SC         NOT NULL,
    [Content]           [nvarchar](max)
        COLLATE Latin1_General_100_CI_AS_SC         NOT NULL,
    [IsComment]         [bit]                       NOT NULL DEFAULT 0,
    [IsActive]          [bit]                       NOT NULL DEFAULT 1,
    [CreatedAt]         [datetime]                  NOT NULL,
    [UpdatedAt]         [datetime]                  NULL,
    
    CONSTRAINT [pk_PostID] PRIMARY KEY([PostID] ASC), 
    
    CONSTRAINT [fk_post_user_userid] 
        FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID]),
        
    CONSTRAINT [fk_post_post_parentpostid] 
        FOREIGN KEY ([ParentPostID])
        REFERENCES [dbo].[Post]([PostID])
)
GO

-- Test Data 
print '' print '*** Inserting sample posts into table Post'
GO
INSERT INTO [dbo].[Post] 
    ([UserID], [ParentPostID], [CategoryID], [Title], [Content], [IsComment], [IsActive], [CreatedAt], [UpdatedAt])
VALUES
    (N'22222222-2222-2222-2222-222222222222', 
    NULL, 100000, 
    N'Annual Fall Food Drive 🥫',
    N'Hey neighbors! 👋

The Maple Grove Community Center (482 Birchwood Lane) is hosting our 8th Annual Fall Food Drive and we need YOUR help to make this the biggest one yet!

🗓️ When: Saturday, October 19th – Saturday, November 2nd
🕘 Drop-off Hours: Monday–Friday 9:00 AM – 7:00 PM | Saturdays 10:00 AM – 4:00 PM
📍 Where: Main lobby of the Maple Grove Community Center (look for the big orange donation bins!)

Most Needed Items:

Canned vegetables & fruits
Peanut butter & jelly
Rice, pasta, and cereal
Canned soups & stews
Baby food & formula
Cooking oil
⚠️ Please no expired or opened items.

Last year we collected over 3,200 items for families in need through the Riverside County Food Bank. Let us try to hit 4,000 this year!

Can not donate food? We are also looking for volunteers to help sort and pack donations on November 2nd from 12–4 PM. Sign up at the front desk or message me here!

Every little bit counts. Let us take care of each other. 💛

— Emily
Maple Grove Community Outreach Committee',
    0, 1, GETDATE(), NULL),
    (N'11111111-1111-1111-1111-111111111111', 
    NULL, 100007, 
    N'Free Community CPR & First Aid Workshop',
    N'Hey everyone! 👋

The Willow Creek Fire Department 🚒 is partnering with the Oakdale Recreation Center to offer a FREE CPR and First Aid Certification Workshop!

Whether you are a parent, teacher, caregiver, or just want to be prepared in an emergency — this is a great opportunity to learn life-saving skills at no cost.

🗓️ When: Saturday, November 9th
🕘 Time: 9:00 AM - 1:00 PM
📍 Where: Oakdale Recreation Center - Room 204 (1150 Sycamore Dr.)
💲 Cost: Completely FREE

What You will Learn:

Adult, child, and infant CPR ❤️
How to use an AED (Automated External Defibrillator)
Choking response for all ages
Basic wound care and first aid 🩹
When and how to call for emergency help 🚨
✅ Participants will receive an official American Heart Association certification card valid for 2 years upon completion.

⚠️ Space is limited to 30 participants per session so sign up early! You can register at the Oakdale Recreation Center front desk or call (555) 482-9173.

Light refreshments will be provided ☕. Please wear comfortable clothing.

Hope to see you there!

-- Marcus
Willow Creek Fire Department Community Outreach 🫡',
    0, 1, GETDATE(), NULL),
    (N'11111111-1111-1111-1111-111111111111', 
    100000, 1, 
    N'',
    N'I have 10 cans of vegetables I can bring down!',
    1, 1, GETDATE(), NULL),
    (N'33333333-3333-3333-3333-333333333333', 
    100000, 1, 
    N'',
    N'Do you accept fresh fruit and vegetables? I have plenty of extra fresh from my garden!',
    1, 1, GETDATE(), NULL),
	(N'33333333-3333-3333-3333-333333333333', 
    NULL, 100010, 
    N'Job Skills Workshop: Resume Building & Interview Prep',
    N'Are you job hunting or looking to level up your career? The Westfield Public Library is hosting a free Job Skills Workshop!

When: Wednesday, October 23rd
Time: 6:00 PM - 8:00 PM
Where: Westfield Public Library - Meeting Room B (725 Elm Street)

What to expect:

One-on-one resume reviews with HR professionals
Mock interview practice with real-time feedback
Tips for navigating online job boards and LinkedIn
Networking with local employers
Bring a copy of your current resume if you have one. Laptops will be available if you need to start from scratch.

All experience levels are welcome whether you are entering the workforce for the first time or making a career change.

Register at the front desk or call (555) 319-7042. Walk-ins are welcome but registered participants get priority seating.

-- Michael
Westfield Public Library Career Services',
    0, 1, GETDATE(), NULL)
GO

print '' print '*** creating sp_insert_post'
GO
CREATE PROCEDURE [dbo].[sp_insert_post]
(
    @UserID         [nvarchar](50),
    @ParentPostID   [int]           = NULL,
    @CategoryID     [int]           = NULL,
    @Title          [nvarchar](150),
    @Content        [nvarchar](max),
    @IsComment      [bit]
)
AS
BEGIN
    INSERT INTO [dbo].[Post]
        ([UserID], 
		[ParentPostID], 
		[CategoryID], 
		[Title], 
		[Content], 
		[IsComment], 
		[IsActive], 
		[CreatedAt])
    VALUES
        (@UserID, 
		@ParentPostID, 
		@CategoryID, 
		@Title, 
		@Content, 
		@IsComment, 
		1, 
		GETDATE())
END
GO

print '' print '*** creating sp_update_post'
GO
CREATE PROCEDURE [dbo].[sp_update_post]
(
    @PostID         [int],
    @Title          [nvarchar](150),
    @Content        [nvarchar](max),
    @CategoryID     [int]           = NULL
)
AS
BEGIN
    UPDATE [dbo].[Post]
    SET [Title] = @Title,
        [Content] = @Content,
        [CategoryID] = @CategoryID,
        [UpdatedAt] = GETDATE()
    WHERE [PostID] = @PostID
END
GO

print '' print '*** creating sp_deactivate_post'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_post]
(
    @PostID     [int]
)
AS
BEGIN
    UPDATE [dbo].[Post]
    SET [IsActive] = 0,
        [UpdatedAt] = GETDATE()
    WHERE [PostID] = @PostID
      AND [IsActive] = 1
END
GO

print '' print '*** creating sp_activate_post'
GO
CREATE PROCEDURE [dbo].[sp_activate_post]
(
    @PostID     [int]
)
AS
BEGIN
    UPDATE [dbo].[Post]
    SET [IsActive] = 1,
        [UpdatedAt] = GETDATE()
    WHERE [PostID] = @PostID
      AND [IsActive] = 0
END
GO

print '' print '*** creating procedure sp_select_post_by_post_id'
GO
CREATE PROCEDURE [dbo].[sp_select_post_by_post_id]
(
	@PostID     [int]
)
AS
BEGIN
    SELECT 
        Post.[PostID],
        Post.[UserID],
        Post.[ParentPostID],
        Post.[CategoryID],
        Post.[Title],
        Post.[Content],
        Post.[IsComment],
        Post.[IsActive],
        Post.[CreatedAt],
        Post.[UpdatedAt],
        [User].[GivenName] + ' ' + [User].[FamilyName] AS [UserFullName]
    FROM [dbo].[Post]
    JOIN [dbo].[User] ON Post.[UserID] = [User].[UserID]
	WHERE Post.PostID = @PostID
END
GO


print '' print '*** creating sp_select_all_posts'
GO
CREATE PROCEDURE [dbo].[sp_select_all_posts]
AS
BEGIN
    SELECT 
        [Post].[PostID],
        [Post].[UserID],
        [Post].[ParentPostID],
        [Post].[CategoryID],
        [Post].[Title],
        [Post].[Content],
        [Post].[IsComment],
        [Post].[IsActive],
        [Post].[CreatedAt],
        [Post].[UpdatedAt],
        [User].[GivenName] + ' ' + [User].[FamilyName] AS [UserFullName],
        (SELECT COUNT(*) 
			FROM [dbo].[Post] AS [Comments] 
			WHERE [Comments].[ParentPostID] = [Post].[PostID]
			AND [Comments].IsActive = 1) AS [CommentCount]
    FROM [dbo].[Post]
    JOIN [dbo].[User] ON [Post].[UserID] = [User].[UserID]
    WHERE [Post].[IsComment] = 0 AND 
		  [Post].[IsActive] = 1
END
GO

print '' print '*** creating sp_select_posts_by_category'
GO
CREATE PROCEDURE [dbo].[sp_select_posts_by_category]
(
	@CategoryID [int]
)
AS
BEGIN
    SELECT 
        [Post].[PostID],
        [Post].[UserID],
        [Post].[ParentPostID],
        [Post].[CategoryID],
        [Post].[Title],
        [Post].[Content],
        [Post].[IsComment],
        [Post].[IsActive],
        [Post].[CreatedAt],
        [Post].[UpdatedAt],
        [User].[GivenName] + ' ' + [User].[FamilyName] AS [UserFullName],
        (SELECT COUNT(*) 
         FROM [dbo].[Post] AS [Comments] 
         WHERE [Comments].[ParentPostID] = [Post].[PostID]) AS [CommentCount]
    FROM [dbo].[Post]
    JOIN [dbo].[User] ON [Post].[UserID] = [User].[UserID]
    WHERE [Post].[IsComment] = 0 AND 
		  [Post].[IsActive] = 1 AND
		  [Post].[CategoryID] = @CategoryID
END
GO

print '' print '*** creating procedure sp_select_comments_by_post_id'
GO
CREATE PROCEDURE [dbo].[sp_select_comments_by_post_id]
(
    @PostID [int]
)
AS
BEGIN
    SELECT
        [Post].[PostID],
        [Post].[UserID],
        [Post].[ParentPostID],
        [Post].[CategoryID],
        [Post].[Title],
        [Post].[Content],
        [Post].[IsComment],
        [Post].[IsActive],
        [Post].[CreatedAt],
        [Post].[UpdatedAt],
		[User].[GivenName] + ' ' + [User].[FamilyName] AS [UserFullName]
    FROM [dbo].[Post]
	JOIN [dbo].[User] ON Post.[UserID] = [User].[UserID]
    WHERE [ParentPostID] = @PostID
        -- AND [IsComment] = 1
        AND Post.[IsActive] = 1
    ORDER BY [CreatedAt] ASC
END
GO

print '' print '*** Ending Blake Blong files'
GO
