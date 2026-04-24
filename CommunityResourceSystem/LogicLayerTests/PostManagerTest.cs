using DataAccessFakes;
using LogicLayer;
using LogicLayerInterfaces;
using DataDomain;

namespace LogicLayerTests;

[TestClass]
public class PostManagerTest
{
    IPostManager _postManager;

    [TestInitialize]
    public void TestSetup()
    {
        _postManager = new PostManager(new PostAccessorFake());
    }

    [TestMethod]
    public void TestAddPostSuccessfullyAddsPost()
    {
        // arrange
        int expectedCount = 3;
        PostVM newPost = new PostVM()
        {
            UserID = "1",
            Content = "New post content",
            Title = "New Post",
            IsActive = true,
            IsComment = false
        };


        // act
        _postManager.AddPost(newPost);


        // assert
        Assert.AreEqual(expectedCount, _postManager.GetAllPosts().Count);
    }

    [TestMethod]
    public void TestEditPostSuccessfullyEditsPost()
    {
        // arrange
        string expectedTitle = "Changed title";
        PostVM firstPost = _postManager.GetPostById(1);
        firstPost.Title = "Changed title";


        // act
        _postManager.EditPost(firstPost);


        // assert
        Assert.AreEqual(expectedTitle, _postManager.GetPostById(1).Title);
    }

    [TestMethod]
    public void TestDeactivatePostSuccessfullyDeactivatesPost()
    {
        // arrange
        int expectedCount = 1;


        // act
        _postManager.DeactivatePost(1);


        // assert
        Assert.AreEqual(expectedCount, _postManager.GetAllPosts().Count);
    }

    [TestMethod]
    public void TestActivatePostSuccessfullyActivatesPost()
    {
        // arrange
        int expectedCount = 3;


        // act
        _postManager.ActivatePost(4);


        // assert
        Assert.AreEqual(expectedCount, _postManager.GetAllPosts().Count);
    }

    [TestMethod]
    public void TestGetAllPostsReturnsAllActivePostsThatAreNotComments()
    {
        // arrange
        List<PostVM> posts = null;
        int expectedPostCount = 2;


        // act
        posts = _postManager.GetAllPosts();

        // assert
        Assert.AreEqual(posts.Count, expectedPostCount);
    }

    [TestMethod]
    public void TestGetPostByIdReturnsCorrectPost()
    {
        // arrange
        PostVM post = null;
        string expectedTitle = "Post 1 Title";


        // act
        post = _postManager.GetPostById(1);

        // assert
        Assert.AreEqual(post.Title, expectedTitle);
    }

    [TestMethod]
    public void TestGetCommentsForPostReturnsCorrectNumberOfComments()
    {
        // arrange
        List<PostVM> comments = null;
        int expectedComments = 1;


        // act
        comments = _postManager.GetAllCommentsForPost(1);

        // assert
        Assert.AreEqual(comments.Count, expectedComments);
    }

    [TestMethod]
    public void TestGetPostsByCategoryIDReturnsCorrectPosts()
    {
        // arrange
        List<PostVM> posts = null;
        int expectedPosts = 1;


        // act
        posts = _postManager.GetPostByCategoryId(1);

        // assert
        Assert.AreEqual(posts.Count, expectedPosts);
    }

    [TestMethod]
    public void TestGetAllPostCategoriesReturnsAllCategories()
    {
        // arrange
        List<PostCategory> categories = null;
        int expectedCategories = 3;

        // act
        categories = _postManager.GetAllPostCategories();

        // assert
        Assert.AreEqual(categories.Count, expectedCategories);
    }
}
