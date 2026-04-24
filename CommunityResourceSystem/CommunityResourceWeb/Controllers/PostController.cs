using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    public class PostController : Controller
    {
        IPostManager _postManager;

        public PostController(IPostManager postManager)
        {
            _postManager = postManager;
        }



        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Loads all community posts (filters if a filter is applied)
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public ActionResult Index(int? categoryId)
        {
            IEnumerable<PostVM> posts;

            if (categoryId.HasValue && categoryId.Value != 0)
            {
                posts = _postManager.GetPostByCategoryId(categoryId.Value);
            }
            else
            {
                posts = _postManager.GetAllPosts();
            }

            ViewBag.PostCategories = new SelectList(
                _postManager.GetAllPostCategories(), "CategoryID", "CategoryName", categoryId);
            ViewBag.SelectedCategory = categoryId;

            return View(posts);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Loads the post details and comments for a specified post
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public ActionResult Details(int id)
        {
            PostVM post;
            List<PostVM> comments;

            try
            {
                post = _postManager.GetPostById(id);
                comments = _postManager.GetAllCommentsForPost(id);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Comments = comments;
            return View(post);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Returns the empty creation form for a new post
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [Authorize]
        public ActionResult Create()
        {
            var categories = _postManager.GetAllPostCategories();
            ViewBag.PostCategories = new SelectList(categories, "CategoryID", "CategoryName");
            return View();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Validates the supplied post data and attempts to insert into the database
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Post post)
        {
            post.UserID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            ModelState.Remove("UserID");

            if (ModelState.IsValid)
            {
                try
                {
                    _postManager.AddPost(post);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    return View(post);
                }
            }
            return View(post);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Returns the post edit view fields populated for the specified post
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [Authorize]
        public ActionResult Edit(int id)
        {
            var post = _postManager.GetPostById(id);
            return View(post);
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Validates the supplied post data and attempts to insert into the database
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Post post)
        {
            try
            {
                _postManager.EditPost(post);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(post);
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Validates the supplied comment data and attempts to insert into the database
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult AddComment(int ParentPostID, string Content)
        {
            if (string.IsNullOrWhiteSpace(Content))
            {
                return RedirectToAction("Details", new { id = ParentPostID });
            }

            var comment = new Post
            {
                ParentPostID = ParentPostID,
                Content = Content,
                Title = "",
                UserID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty,
                IsComment = true
            };

            try
            {
                _postManager.AddPost(comment);
                return RedirectToAction("Details", new { id = ParentPostID });
            }
            catch
            {
                return View(comment);
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Sets the post with the supplied id as deactivated
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Deactivate(int id)
        {
            try
            {
                _postManager.DeactivatePost(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/03/2026
        /// Summary: Sets the post with the supplied id as acvtive
        ///          
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Activate(int id)
        {
            try
            {
                _postManager.ActivatePost(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }
    }
}

