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
    /// Summary: Handles the requests stemming from the post creation page.
    /// 
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public partial class PostCreatePage : Page
    {
        IPostManager _postManager;
        UserVM _accessToken;

        public PostCreatePage(IPostManager postManager, UserVM accessToken)
        {
            InitializeComponent();

            _postManager = postManager;
            _accessToken = accessToken;
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Loads all available post categories into the category
        /// combo box when the page first loads.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void PostCreatePage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Retrieves all post categories from the manager and
        /// sets them as the combo box item source.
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
                cmbCategory.ItemsSource = categories;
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
        /// Summary: Validates all form fields. Returns true if every field passes,
        /// otherwise displays the appropriate error messages and returns false.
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
            txtCategoryError.Visibility = Visibility.Collapsed;
            txtContentError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                txtTitleError.Text = "Title is required.";
                txtTitleError.Visibility = Visibility.Visible;
                isValid = false;
            }

            if (cmbCategory.SelectedItem == null)
            {
                txtCategoryError.Text = "Please select a category.";
                txtCategoryError.Visibility = Visibility.Visible;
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
        /// Summary: Validates the form, builds a new Post object with the current 
        /// user's ID, and calls the post manager to add it. 
        /// Navigates back to the list on success.
        /// 
        /// Last Updated By: N/A
        /// Last Updated: 
        /// Changes: 
        /// </summary>
        private void CreatePost_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            var newPost = new Post
            {
                Title = txtTitle.Text.Trim(),
                Content = txtContent.Text.Trim(),
                CategoryID = (int)cmbCategory.SelectedValue,
                UserID = _accessToken.UserID
            };

            try
            {
                _postManager.AddPost(newPost);

                MessageBox.Show("Post created successfully.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.Navigate(new PostListPage(_postManager, _accessToken));
            }
            catch (Exception ex)
            {
                txtValidationError.Text = "Error creating post: " + ex.Message;
                txtValidationError.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Blake Blong
        /// Created: 04/15/2026
        /// Summary: Navigates back to the Post List page without creating a post.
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
