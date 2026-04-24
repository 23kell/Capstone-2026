using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class PostAccessor : IPostAccessor
    {
        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Uses the supplied id to attempt to activate a deactivated post. Calls the procedure
        ///          sp_activate_post and returns the rows affected.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ActivatePost(int id)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_activate_post";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PostID", SqlDbType.NVarChar, 50).Value = id;
            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Uses the supplied id to attempt to detivate an active post. Calls the procedure
        ///          sp_deactivate_post and returns the rows affected.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivatePost(int id)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_post";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PostID", SqlDbType.NVarChar, 50).Value = id;
            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Attempts to add a new post to the database using the procedure sp_insert_post. Returns
        ///          the rows affected.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertPost(Post post)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_post";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = post.UserID;

            cmd.Parameters.Add("@ParentPostID", System.Data.SqlDbType.Int);
            cmd.Parameters["@ParentPostID"].Value = post.ParentPostID.HasValue
                ? (object)post.ParentPostID.Value
                : DBNull.Value;

            cmd.Parameters.Add("@CategoryID", System.Data.SqlDbType.Int);
            cmd.Parameters["@CategoryID"].Value = post.CategoryID.HasValue
                ? (object)post.CategoryID.Value
                : DBNull.Value;

            cmd.Parameters.Add("@Title", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters["@Title"].Value = post.Title;

            cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1);
            cmd.Parameters["@Content"].Value = post.Content;

            cmd.Parameters.Add("@IsComment", System.Data.SqlDbType.Bit);
            cmd.Parameters["@IsComment"].Value = post.IsComment;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Attempts to update the post in the database with the matching PostID. Uses the procedure
        ///          sp_update_post and returns the rows affected.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdatePost(Post post)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_post";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PostID", System.Data.SqlDbType.Int);
            cmd.Parameters["@PostID"].Value = post.PostID;

            cmd.Parameters.Add("@Title", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters["@Title"].Value = post.Title;

            cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1);
            cmd.Parameters["@Content"].Value = post.Content;

            cmd.Parameters.Add("@CategoryID", System.Data.SqlDbType.Int);
            cmd.Parameters["@CategoryID"].Value = post.CategoryID.HasValue
                ? (object)post.CategoryID.Value
                : DBNull.Value;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Initializes an empty list of posts and attempts to populate it using the procedure
        ///          sp_select_all_posts. Returns the list of posts.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PostVM> SelectAllPosts()
        {
            List<PostVM> posts = new List<PostVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_posts";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var post = new PostVM()
                    {
                        PostID = (int)reader["PostID"],
                        UserID = reader["UserID"].ToString(),
                        ParentPostID = reader["ParentPostID"] == DBNull.Value ? null : (int?)reader["ParentPostID"],
                        CategoryID = reader["CategoryID"] == DBNull.Value ? null : (int?)reader["CategoryID"],
                        Title = reader["Title"].ToString(),
                        Content = reader["Content"].ToString(),
                        IsComment = (bool)reader["IsComment"],
                        IsActive = (bool)reader["IsActive"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : (DateTime?)reader["UpdatedAt"],
                        UserFullName = reader["UserFullName"].ToString(),
                        CommentCount = (int)reader["CommentCount"]
                    };

                    posts.Add(post);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return posts;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Initializes an empty list of comments and attempts to populate it using the procedure
        ///          sp_select_comments_by_post_id. Returns the list of comments.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PostVM> SelectCommentsByPostId(int postId)
        {
            List<PostVM> comments = new List<PostVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_comments_by_post_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@PostID", SqlDbType.Int).Value = postId;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var comment = new PostVM()
                    {
                        PostID = (int)reader["PostID"],
                        UserID = reader["UserID"].ToString(),
                        ParentPostID = reader["ParentPostID"] == DBNull.Value ? null : (int?)reader["ParentPostID"],
                        CategoryID = reader["CategoryID"] == DBNull.Value ? null : (int?)reader["CategoryID"],
                        Title = reader["Title"].ToString(),
                        Content = reader["Content"].ToString(),
                        IsComment = (bool)reader["IsComment"],
                        IsActive = (bool)reader["IsActive"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : (DateTime?)reader["UpdatedAt"],
                        UserFullName = reader["UserFullName"].ToString()
                    };

                    comments.Add(comment);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return comments;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Creates a null reference to a post object and attempts to populate the properties
        ///          matching the provided id using the procedure sp_select_post_by_post_id. Returns the 
        ///          post.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public PostVM SelectPostById(int id)
        {
            PostVM post = null;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_post_by_post_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PostID", System.Data.SqlDbType.Int);
            cmd.Parameters["@PostID"].Value = id;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    post = new PostVM()
                    {
                        PostID = (int)reader["PostID"],
                        UserID = reader["UserID"].ToString(),
                        ParentPostID = reader["ParentPostID"] == DBNull.Value ? null : (int?)reader["ParentPostID"],
                        CategoryID = reader["CategoryID"] == DBNull.Value ? null : (int?)reader["CategoryID"],
                        Title = reader["Title"].ToString(),
                        Content = reader["Content"].ToString(),
                        IsComment = (bool)reader["IsComment"],
                        IsActive = (bool)reader["IsActive"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : (DateTime?)reader["UpdatedAt"],
                        UserFullName = reader["UserFullName"].ToString()
                    };
                }
                else
                {
                    throw new ApplicationException("Post not found.");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return post;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Initializes an empty list of posts and attempts to populate it with posts that
        ///          match the CategoryID using the procedure
        ///          sp_select_posts_by_category. Returns the list of posts.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PostVM> SelectPostsByCategory(int categoryId)
        {
            List<PostVM> posts = new List<PostVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_posts_by_category";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var post = new PostVM()
                    {
                        PostID = (int)reader["PostID"],
                        UserID = reader["UserID"].ToString(),
                        ParentPostID = reader["ParentPostID"] == DBNull.Value ? null : (int?)reader["ParentPostID"],
                        CategoryID = reader["CategoryID"] == DBNull.Value ? null : (int?)reader["CategoryID"],
                        Title = reader["Title"].ToString(),
                        Content = reader["Content"].ToString(),
                        IsComment = (bool)reader["IsComment"],
                        IsActive = (bool)reader["IsActive"],
                        CreatedAt = (DateTime)reader["CreatedAt"],
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : (DateTime?)reader["UpdatedAt"],
                        UserFullName = reader["UserFullName"].ToString()
                    };

                    posts.Add(post);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return posts;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 2026-04-10
        /// Summary: Initializes an empty list of PostCategory and attempts to populate it
        ///          with all categories using the procedure sp_select_all_post_categories. 
        ///          Returns the list of PostCategory.
        /// Last Updated By: Blake Blong
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<PostCategory> SelectAllCategories()
        {
            List<PostCategory> categories = new List<PostCategory>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_post_categories";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var category = new PostCategory()
                    {
                        CategoryID = (int)reader["CategoryID"],
                        CategoryName = reader["CategoryName"].ToString()
                    };

                    categories.Add(category);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return categories;
        }
    }
}
