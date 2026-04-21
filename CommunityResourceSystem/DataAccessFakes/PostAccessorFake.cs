using DataAccessInterfaces;
using DataDomain;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{

    /// <summary>
    /// Creator: Blake Blong
    /// Created: 04/15/2026
    /// Summary: Holds fake data for PostManager testing
    ///          
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class PostAccessorFake : IPostAccessor 
    {
        List<PostVM> _posts = new List<PostVM>();
        List<PostCategory> _categories = new List<PostCategory>();

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Constructor that initializes a list of PostVM and a list of PostCategory
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public PostAccessorFake()
        {
            _posts.Add(new PostVM()
            {
                PostID = 1,
                UserID = "1",
                CategoryID = 1,
                Title = "Post 1 Title",
                Content = "Post 1 content",
                IsActive = true,
            });
            _posts.Add(new PostVM()
            {
                PostID = 2,
                UserID = "2",
                CategoryID = 2,
                Title = "Post 2 Title",
                Content = "Post 2 content",
                IsActive = true,
            });
            _posts.Add(new PostVM()
            {
                PostID = 3,
                UserID = "1",
                ParentPostID = 1,
                IsComment = true,
                Title = "Post 3 Title",
                Content = "Post 3 content",
                IsActive = true,
            });
            _posts.Add(new PostVM()
            {
                PostID = 4,
                UserID = "1",
                CategoryID = 1,
                Title = "Post 2 Title",
                Content = "Post 2 content",
                IsActive = false,
            });

            _categories.Add(new PostCategory()
            {
                CategoryID = 1,
                CategoryName = "A"
            });
            _categories.Add(new PostCategory()
            {
                CategoryID = 2,
                CategoryName = "B"
            });
            _categories.Add(new PostCategory()
            {
                CategoryID = 3,
                CategoryName = "C"
            });
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Activates a fake post using the supplied post id
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int ActivatePost(int id)
        {
            int result = 0;

            var foundPost = _posts.FirstOrDefault(p =>
                p.PostID == id);

            if (foundPost != null)
            {
                foundPost.IsActive = true;
                result = 1;
            }

            return result;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Deactivates a fake post using the supplied post id
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int DeactivatePost(int id)
        {
            int result = 0;

            var foundPost = _posts.FirstOrDefault(p =>
                p.PostID == id);

            if (foundPost != null)
            {
                foundPost.IsActive = false;
                result = 1;
            }
            return result;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Inserts the supplied post into the list of fake posts
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int InsertPost(Post post)
        {
            if (post.UserID == null ||
                post.Content == null ||
                post.Title == null)
            {
                throw new ArgumentException("Post not added!");
            }

            int result = 0;

            try
            {
                _posts.Add((PostVM) post);
                result = 1;
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Post not added!");
            }
            return result;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Returns the list of all fake PostCategory
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostCategory> SelectAllCategories()
        {
            if(_categories.IsNullOrEmpty())
            {
                throw new ArgumentException("No categories found!");
            }
            return _categories.ToList();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Returns the list of all fake PostVM
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostVM> SelectAllPosts()
        {
            List<PostVM> posts = new List<PostVM>();

            foreach (PostVM post in _posts)
            {
                if (post.IsComment == false
                    && post.IsActive)
                {
                    posts.Add(post);
                }
            }
            if (posts.IsNullOrEmpty())
            {
                throw new ArgumentException("No comments found!");
            }
            return posts;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Returns a list of posts (comments) that have a ParentPostID matching the 
        ///          supplied value
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostVM> SelectCommentsByPostId(int id)
        {
            List<PostVM> posts = new List<PostVM>();

            foreach (PostVM post in _posts)
            {
                if (post.ParentPostID == id
                    && post.IsActive)
                {
                    posts.Add(post);
                }
            }
            if (posts.IsNullOrEmpty())
            {
                throw new ArgumentException("No comments found!");
            }
            return posts;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Returns the fake post with the matching id
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public PostVM SelectPostById(int id)
        {
            PostVM foundPost = null;

            foreach (PostVM post in _posts)
            {
                if (post.PostID == id)
                {
                    foundPost = post;
                }
            }
            if (foundPost == null)
            {
                throw new ArgumentException("Post not found!");
            }
            return foundPost;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Returns a list of fake PostVM with matching CategoryID
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostVM> SelectPostsByCategory(int categoryId)
        {
            List<PostVM> posts = new List<PostVM>();

            foreach (PostVM post in _posts)
            {
                if (post.CategoryID == categoryId
                    && post.IsActive)
                {
                    posts.Add(post);
                }
            }
            if (posts.IsNullOrEmpty())
            {
                throw new ArgumentException("No posts found!");
            }
            return posts;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Updates a fake PostVM with the supplied PostVM data
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public int UpdatePost(Post post)
        {
            int result = 0;

            var foundPost = _posts.FirstOrDefault(p =>
                p.PostID == post.PostID);

            if (foundPost != null)
            {
                foundPost.Content = post.Content;
                foundPost.Title = post.Title;
                foundPost.CategoryID = post.CategoryID;
                foundPost.IsActive = post.IsActive;

                result = 1;
            }

            return result;
        }
    }
}
