using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 01/29/2026
    /// Summary: Contains the properties of the Post object and the PostVM object that is derived from
    ///          Post.
    ///          
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class Post
    {
        public int PostID { get; set; }
        public string UserID { get; set; }
        public int? ParentPostID { get; set; }
        public int? CategoryID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public bool IsComment { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class PostVM : Post
    {
        public string UserFullName { get; set; }
        public int CommentCount { get; set; }
    }
}
