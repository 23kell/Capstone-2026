using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 2026-04-05
    /// Summary: Interface to manage community posts and comments
    /// Last Updated By: Blake Blong
    /// Last Updated: 2026-04-05
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IPostManager
    {
        bool AddPost(Post post);
        bool EditPost(Post post);
        bool DeactivatePost(int id);
        bool ActivatePost(int id);
        PostVM GetPostById(int id);
        List<PostVM> GetAllPosts();
        List<PostVM> GetPostByCategoryId(int categoryId);
        List<PostVM> GetAllCommentsForPost(int id);
        List<PostCategory> GetAllPostCategories();
    }
}
