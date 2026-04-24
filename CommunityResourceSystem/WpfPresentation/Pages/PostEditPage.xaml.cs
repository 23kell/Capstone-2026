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
    public partial class PostEditPage : Page
    {
        IPostManager _postManager;
        UserVM _accessToken;
        PostVM _post;

        public PostEditPage(IPostManager postManager, PostVM post, UserVM accessToken)
        {
            InitializeComponent();

            _postManager = postManager;
            _accessToken = accessToken;
            _post = post;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Populates the form fields with the existing post data when the page loads.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void PostEditPage_Loaded(object sender, RoutedEventArgs e)
        {
            txtTitle.Text = _post.Title;
            txtContent.Text = _post.Content;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Validates the form fields. Returns true if all fields are valid,
        ///          otherwise displays error messages and returns false.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private bool ValidateForm()
        {
            bool isValid = true;

            // Reset all error indicators
            txtValidationError.Visibility = Visibility.Collapsed;
            txtTitleError.Visibility = Visibility.Collapsed;
            txtContentError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                txtTitleError.Text = "Title is required.";
                txtTitleError.Visibility = Visibility.Visible;
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                txtContentError.Text = "Content is required.";
                txtContentError.Visibility = Visibility.Visible;
                isValid = false;
            }

            return isValid;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Validates the form, builds an updated Post object, and calls the
        ///          post manager to save changes. Navigates back to the list on success.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void UpdatePost_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            var updatedPost = new Post
            {
                PostID = _post.PostID,
                Title = txtTitle.Text.Trim(),
                Content = txtContent.Text.Trim(),
                UserID = _post.UserID
            };

            try
            {
                _postManager.EditPost(updatedPost);

                MessageBox.Show("Post updated successfully.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.Navigate(new PostListPage(_postManager, _accessToken));
            }
            catch (Exception ex)
            {
                txtValidationError.Text = "Error updating post: " + ex.Message;
                txtValidationError.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Navigates back to the Post List page without saving changes.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void BackToList_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new PostListPage(_postManager, _accessToken));
        }
    }
}
