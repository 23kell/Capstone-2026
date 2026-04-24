using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 04/10/2026
    /// Summary: Contains the logic methods for interacting with posts and comments.
    ///          
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class PostManager : IPostManager
    {
        private IPostAccessor _postAccessor;

        public PostManager()
        {
            _postAccessor = new PostAccessor();
        }

        public PostManager(IPostAccessor postAccessor)
        {
            _postAccessor = postAccessor;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Creates a null reference to a list of posts and attempts to initialize it with 
        ///          a list of all active posts using the accessor method _postAccessor.SelectAllPosts.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostVM> GetAllPosts()
        {
            List<PostVM> posts = null;

            try
            {
                posts = _postAccessor.SelectAllPosts();
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No posts found!", ex);
            }

            return posts;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Creates a null reference to a list of posts and attempts to initialize it with 
        ///          a list of all active comment using the accessor method _postAccessor.SelectCommentsByPostId.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostVM> GetAllCommentsForPost(int id)
        {
            List<PostVM> comments = null;

            try
            {
                comments = _postAccessor.SelectCommentsByPostId(id);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No comments found!", ex);
            }

            return comments;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Attemps to add the supplied Post to the database using _postAccessor.InsertPost.
        ///          Returns true for success and false if the post is not added.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool AddPost(Post post)
        {
            try
            {
                return _postAccessor.InsertPost(post) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Attemps to edit the supplied Post using _postAccessor.UpdatePost.
        ///          Returns true for success and false if the post is not added.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool EditPost(Post post)
        {
            try
            {
                return _postAccessor.UpdatePost(post) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Attemps to deactivate the post matching the supplied id using _postAccessor.DeactivatePost.
        ///          Returns true for success and false if the post is not added.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool DeactivatePost(int id)
        {
            try
            {
                return _postAccessor.DeactivatePost(id) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Attemps to activate the post matching the supplied id using _postAccessor.ActivatePost.
        ///          Returns true for success and false if the post is not added.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public bool ActivatePost(int id)
        {
            try
            {
                return _postAccessor.ActivatePost(id) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Attemps to retrieve the post matching the supplied id using _postAccessor.SelectPostById.
        ///          Returns the PostVM.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public PostVM GetPostById(int id)
        {
            PostVM post = null;

            try
            {
                post = _postAccessor.SelectPostById(id);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No posts found!", ex);
            }

            return post;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Attempts to retrieve a list of post matching the supplied CategoryID.
        ///          Returns the list of PostVM.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostVM> GetPostByCategoryId(int categoryId)
        {
            List<PostVM> posts = null;

            try
            {
                posts = _postAccessor.SelectPostsByCategory(categoryId);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No posts found in category!", ex);
            }

            return posts;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/05/2026
        /// Summary: Attempts to retrieve the list of post categories _postAccessor.SelectAllCategories.
        ///          Returns the list of PostCategory.
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public List<PostCategory> GetAllPostCategories()
        {
            List<PostCategory> categories = null;

            try
            {
                categories = _postAccessor.SelectAllCategories();
            }
            catch (Exception ex)
            {
                throw new ArgumentException("No categories found!", ex);
            }

            return categories;
        }
    }
}
