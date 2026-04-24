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
    /// Summary: Handles the requests stemming from the post list page.
    /// 
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public partial class PostListPage : Page
    {
        IPostManager _postManager;
        UserVM _accessToken;

        public PostListPage(IPostManager postManager, UserVM accessToken)
        {
            InitializeComponent();

            _postManager = postManager;
            _accessToken = accessToken;

            Loaded += PostListPage_Loaded;
            IsVisibleChanged += PostListPage_IsVisibleChanged;
        }

        private void PostListPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            LoadPosts();
        }

        private void PostListPage_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
            {
                LoadPosts();
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Loads all post categories into the filter combo box,
        ///          with an "All Categories" option at the top.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void LoadCategories()
        {
            try
            {
                var categories = _postManager.GetAllPostCategories().ToList();

                // Insert a placeholder "All Categories" item at the top
                categories.Insert(0, new PostCategory
                {
                    CategoryID = 0,
                    CategoryName = "All Categories"
                });

                cmbCategoryFilter.ItemsSource = categories;
                cmbCategoryFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Loads posts filtered by the selected category. If "All Categories" 
        ///          is selected (CategoryID == 0), all posts are loaded.
        ///          Wraps each PostVM in a display model to handle owner-based visibility.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        public void LoadPosts()
        {
            try
            {
                IEnumerable<PostVM> posts;

                int selectedCategoryId = 0;
                if (cmbCategoryFilter.SelectedValue is int catId)
                {
                    selectedCategoryId = catId;
                }

                if (selectedCategoryId != 0)
                {
                    posts = _postManager.GetPostByCategoryId(selectedCategoryId);
                }
                else
                {
                    posts = _postManager.GetAllPosts();
                }

                // Wrap in display models for owner-based button visibility
                var displayPosts = posts.Select(p => new PostDisplayVM(p, _accessToken.UserID)).ToList();
                PostList.ItemsSource = displayPosts;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading posts: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Fires when the category filter combo box selection changes.
        ///          Reloads the post list with the new filter applied.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void cmbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_postManager == null || _accessToken == null)
            {
                return;
            }

            LoadPosts();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Resets the category filter to "All Categories" and reloads posts.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void ClearFilter_Click(object sender, RoutedEventArgs e)
        {
            cmbCategoryFilter.SelectedIndex = 0;
            LoadPosts();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Navigates to the PostCreatePage to create a new post.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void CreatePost_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new PostCreatePage(_postManager, _accessToken));
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Navigates to the PostDetailsPage for the selected post.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            var displayPost = (sender as FrameworkElement)?.DataContext as PostDisplayVM;
            if (displayPost == null) return;

            NavigationService?.Navigate(new PostDetailsPage(_postManager, displayPost.PostID, _accessToken));
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Navigates to the PostEditPage for the selected post.
        ///          Only accessible by the post owner.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void EditPost_Click(object sender, RoutedEventArgs e)
        {
            var displayPost = (sender as FrameworkElement)?.DataContext as PostDisplayVM;
            if (displayPost == null) return;

            try
            {
                var post = _postManager.GetPostById(displayPost.PostID);
                NavigationService?.Navigate(new PostEditPage(_postManager, post, _accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading post for editing: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Prompts the user to confirm deletion, then deactivates the post.
        ///          Only accessible by the post owner.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void DeletePost_Click(object sender, RoutedEventArgs e)
        {
            var displayPost = (sender as FrameworkElement)?.DataContext as PostDisplayVM;
            if (displayPost == null)
            {
                MessageBox.Show("Could not determine which post to delete.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (displayPost.UserID != _accessToken.UserID)
            {
                MessageBox.Show("You cannot delete someone else's post!", "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to delete this post?\n\n" +
                $"Title: {displayPost.Title}\n",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _postManager.DeactivatePost(displayPost.PostID);
                LoadPosts();

                MessageBox.Show("Post successfully deleted.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting post: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    /// <summary>
    /// Creator: Blake Blong
    /// Created: 04/15/2026
    /// Summary: A display wrapper around PostVM that adds computed properties
    ///          for binding visibility and formatted strings in the XAML template.
    /// 
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class PostDisplayVM
    {
        private PostVM _post;
        private string _currentUserId;

        public PostDisplayVM(PostVM post, string currentUserId)
        {
            _post = post;
            _currentUserId = currentUserId;
        }

        public int PostID => _post.PostID;
        public string Title => _post.Title;
        public string Content => _post.Content;
        public string UserFullName => _post.UserFullName;
        public string UserID => _post.UserID;
        public int CommentCount => _post.CommentCount;
        public DateTime CreatedAt => _post.CreatedAt;
        public DateTime? UpdatedAt => _post.UpdatedAt;

        public string CommentCountDisplay =>
            $"{CommentCount} Comment{(CommentCount != 1 ? "s" : "")}";

        public string DateDisplay =>
            UpdatedAt.HasValue
                ? $"Updated: {UpdatedAt.Value:MMM dd, yyyy hh:mm tt}"
                : $"Created: {CreatedAt:MMM dd, yyyy hh:mm tt}";

        public Visibility IsOwnerVisibility =>
            UserID == _currentUserId ? Visibility.Visible : Visibility.Collapsed;

        public Visibility IsNotOwnerVisibility =>
            UserID != _currentUserId ? Visibility.Visible : Visibility.Collapsed;
    }
}
