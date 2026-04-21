using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 2026-04-10
    /// Summary: Interface for managing the database activity relating to community posts
    /// Last Updated By: Blake Blong
    /// Last Updated: 2026-04-10
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IPostAccessor
    {
        List<PostVM> SelectAllPosts();
        List<PostVM> SelectPostsByCategory(int categoryId);
        List<PostVM> SelectCommentsByPostId(int id);
        PostVM SelectPostById(int id);
        int ActivatePost(int id);
        int DeactivatePost(int id);
        int InsertPost(Post post);
        int UpdatePost(Post post);
        List<PostCategory> SelectAllCategories();

    }
}
