using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Blake Blong
    /// Created: 04/15/2026
    /// Summary: Handles the requests stemming from the post details page.
    /// 
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public partial class PostDetailsPage : Page
    {
        IPostManager _postManager;
        UserVM _accessToken;
        int _postId;
        PostVM _post;
        bool _commentFormVisible = false;

        public PostDetailsPage(IPostManager postManager, int postId, UserVM accessToken)
        {
            InitializeComponent();

            _postManager = postManager;
            _accessToken = accessToken;
            _postId = postId;

            IsVisibleChanged += PostDetailsPage_IsVisibleChanged;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Loads the post and its comments when the page first loads.
        ///          If the post cannot be found, navigates back to the list.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void PostDetailsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPostDetails();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Refreshes the post and comments when navigating back to this page.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        private void PostDetailsPage_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
            {
                LoadPostDetails();
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Retrieves the post by ID and all associated comments from the manager.
        ///          Populates the post card fields and comment list. If the post cannot
        ///          be loaded, navigates back to the post list.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        private void LoadPostDetails()
        {
            List<PostVM> comments;

            try
            {
                _post = _postManager.GetPostById(_postId);
                comments = _postManager.GetAllCommentsForPost(_postId);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load post details.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                NavigationService?.Navigate(new PostListPage(_postManager, _accessToken));
                return;
            }

            // Populate post fields
            txtPostTitle.Text = _post.Title;
            txtPostMeta.Text = $"Posted by {_post.UserFullName} on {_post.CreatedAt:MMM dd, yyyy hh:mm tt}";

            if (_post.UpdatedAt.HasValue)
            {
                txtPostUpdated.Text = $"Updated: {_post.UpdatedAt.Value:MMM dd, yyyy hh:mm tt}";
                txtPostUpdated.Visibility = Visibility.Visible;
            }
            else
            {
                txtPostUpdated.Visibility = Visibility.Collapsed;
            }

            txtPostContent.Text = _post.Content;

            // Show owner buttons or report button
            if (_post.UserID == _accessToken.UserID)
            {
                btnEditPost.Visibility = Visibility.Visible;
                btnDeletePost.Visibility = Visibility.Visible;
                btnReportPost.Visibility = Visibility.Collapsed;
            }
            else
            {
                btnEditPost.Visibility = Visibility.Collapsed;
                btnDeletePost.Visibility = Visibility.Collapsed;
                btnReportPost.Visibility = Visibility.Visible;
            }

            // Populate comments
            txtCommentsHeader.Text = $"Comments ({comments.Count})";

            if (comments.Count > 0)
            {
                var displayComments = comments
                    .Select(c => new CommentDisplayVM(c, _accessToken.UserID))
                    .ToList();
                CommentList.ItemsSource = displayComments;
                CommentList.Visibility = Visibility.Visible;
                txtNoComments.Visibility = Visibility.Collapsed;
            }
            else
            {
                CommentList.ItemsSource = null;
                CommentList.Visibility = Visibility.Collapsed;
                txtNoComments.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Toggles the add comment form visibility. Resets the form
        /// fields and button text when toggling.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        private void ToggleCommentForm_Click(object sender, RoutedEventArgs e)
        {
            _commentFormVisible = !_commentFormVisible;

            if (_commentFormVisible)
            {
                pnlAddComment.Visibility = Visibility.Visible;
                btnToggleComment.Content = "✕ Cancel";
                btnToggleComment.Background = new System.Windows.Media.SolidColorBrush(
                    (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#6C757D"));
                txtCommentContent.Focus();
            }
            else
            {
                pnlAddComment.Visibility = Visibility.Collapsed;
                btnToggleComment.Content = "+ Add Comment";
                btnToggleComment.Background = new System.Windows.Media.SolidColorBrush(
                    (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#4A90A4"));
                txtCommentContent.Text = "";
                txtCommentError.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Validates and submits a new comment for the current post.
        ///          Reloads the page details and collapses the form on success.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes:
        private void SubmitComment_Click(object sender, RoutedEventArgs e)
        {
            txtCommentError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtCommentContent.Text))
            {
                txtCommentError.Text = "Comment content cannot be empty.";
                txtCommentError.Visibility = Visibility.Visible;
                return;
            }

            var comment = new Post
            {
                ParentPostID = _postId,
                Content = txtCommentContent.Text.Trim(),
                Title = "",
                UserID = _accessToken.UserID,
                IsComment = true
            };

            try
            {
                _postManager.AddPost(comment);

                // Reset the comment form
                txtCommentContent.Text = "";
                _commentFormVisible = false;
                pnlAddComment.Visibility = Visibility.Collapsed;
                btnToggleComment.Content = "+ Add Comment";
                btnToggleComment.Background = new System.Windows.Media.SolidColorBrush(
                    (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#4A90A4"));

                // Reload everything
                LoadPostDetails();
            }
            catch (Exception ex)
            {
                txtCommentError.Text = "Error posting comment: " + ex.Message;
                txtCommentError.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Navigates to the PostEditPage for the current post.
        ///          Only accessible by the post owner.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes:
        private void EditPost_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new PostEditPage(_postManager, _post, _accessToken));
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Prompts the user to confirm deletion, then deactivates the post.
        ///          Navigates back to the list on success.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes:
        private void DeletePost_Click(object sender, RoutedEventArgs e)
        {
            if (_post.UserID != _accessToken.UserID)
            {
                MessageBox.Show("You cannot delete someone else's post!", "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to delete this post?\n\n" +
                $"Title: {_post.Title}\n",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _postManager.DeactivatePost(_post.PostID);

                MessageBox.Show("Post successfully deleted.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.Navigate(new PostListPage(_postManager, _accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting post: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Prompts the user to confirm deletion of a comment, then deactivates it.
        ///          Reloads the post details on success.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes:
        private void DeleteComment_Click(object sender, RoutedEventArgs e)
        {
            var comment = (sender as FrameworkElement)?.DataContext as CommentDisplayVM;
            if (comment == null)
            {
                MessageBox.Show("Could not determine which comment to delete.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (comment.UserID != _accessToken.UserID)
            {
                MessageBox.Show("You cannot delete someone else's comment!", "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete this comment?",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _postManager.DeactivatePost(comment.PostID);

                MessageBox.Show("Comment successfully deleted.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadPostDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting comment: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Navigates back to the Post List page.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes:
        private void BackToList_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new PostListPage(_postManager, _accessToken));
        }
    }

    /// <summary>
    /// Creator: Blake Blong
    /// Created: 04/15/2026
    /// Summary: A display wrapper around PostVM for comment items that provides
    ///          computed properties for formatted dates and owner-based visibility.
    /// 
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes:
    public class CommentDisplayVM
    {
        private PostVM _comment;
        private string _currentUserId;

        public CommentDisplayVM(PostVM comment, string currentUserId)
        {
            _comment = comment;
            _currentUserId = currentUserId;
        }

        public int PostID => _comment.PostID;
        public string Content => _comment.Content;
        public string UserFullName => _comment.UserFullName;
        public string UserID => _comment.UserID;
        public DateTime CreatedAt => _comment.CreatedAt;
        public DateTime? UpdatedAt => _comment.UpdatedAt;

        public string CreatedAtDisplay =>
            CreatedAt.ToString("MMM dd, yyyy hh:mm tt");

        public string UpdatedAtDisplay =>
            UpdatedAt.HasValue
                ? $"Updated: {UpdatedAt.Value:MMM dd, yyyy hh:mm tt}"
                : "";

        public Visibility UpdatedAtVisibility =>
            UpdatedAt.HasValue ? Visibility.Visible : Visibility.Collapsed;

        public Visibility IsOwnerVisibility =>
            UserID == _currentUserId ? Visibility.Visible : Visibility.Collapsed;

        public Visibility IsNotOwnerVisibility =>
            UserID != _currentUserId ? Visibility.Visible : Visibility.Collapsed;
    }
}
