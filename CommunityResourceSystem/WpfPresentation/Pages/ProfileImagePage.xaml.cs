using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary: Code-behind for ProfileImagePage. Supports selecting, previewing, saving to DB, resetting to no image, and navigating back.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Removed DataAccessLayer usage and updated to use UserProfileImageManager only.
    /// </Summary>
    /// </summary>
    public partial class ProfileImagePage : Page
    {
        private byte[] _selectedImageBytes;
        private string _selectedFileName;
        private string _selectedContentType;

        private UserVM _accessToken;
        private IUserProfileImageManager _userProfileImageManager;

        public ProfileImagePage(UserVM accessToken)
        {
            try
            {
                InitializeComponent();

                _accessToken = accessToken;

                // ✅ FIXED
                _userProfileImageManager = new UserProfileImageManager();

                btnSaveImage.IsEnabled = false;

                LoadSavedProfileImage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the Profile Image page.\n" + ex.Message,
                    "Profile Image",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnPickImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Title = "Choose Profile Image",
                    Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true)
                {
                    string filePath = dialog.FileName;

                    _selectedImageBytes = File.ReadAllBytes(filePath);
                    _selectedFileName = Path.GetFileName(filePath);
                    _selectedContentType = GetContentTypeFromFileName(_selectedFileName);

                    ShowPreview(filePath);

                    txtSelectedFile.Text = _selectedFileName;
                    btnSaveImage.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while selecting the profile image.\n" + ex.Message,
                    "Profile Image",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnSaveImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedImageBytes == null || _selectedImageBytes.Length == 0)
                {
                    MessageBox.Show(
                        "Please select an image before saving.",
                        "Profile Image",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                if (_accessToken == null)
                {
                    MessageBox.Show(
                        "Please log in to manage your profile image.",
                        "Authentication Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                string userId = _accessToken.UserID;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show(
                        "UserId was not found on the logged-in user object.",
                        "Profile Image",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                UserProfileImage image = new UserProfileImage
                {
                    UserId = userId,
                    FileName = _selectedFileName,
                    ContentType = _selectedContentType,
                    FileSizeBytes = _selectedImageBytes.Length,
                    ImageData = _selectedImageBytes,
                    Sha256Hex = null,
                    Active = true
                };

                int rowsAffected = _userProfileImageManager.UploadUserProfileImage(image);

                if (rowsAffected > 0)
                {
                    MessageBox.Show(
                        "Profile image saved successfully.",
                        "Profile Image",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    _selectedImageBytes = null;
                    _selectedFileName = null;
                    _selectedContentType = null;

                    btnSaveImage.IsEnabled = false;

                    LoadSavedProfileImage();
                }
                else
                {
                    MessageBox.Show(
                        "Profile image was not saved.",
                        "Profile Image",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while saving the profile image.\n" + GetFullExceptionMessage(ex),
                    "Profile Image",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void LoadSavedProfileImage()
        {
            try
            {
                if (_accessToken == null) return;

                string userId = _accessToken.UserID;
                if (string.IsNullOrWhiteSpace(userId)) return;

                UserProfileImage metadata = _userProfileImageManager.GetActiveUserProfileImageMetadata(userId);

                if (metadata == null)
                {
                    txtSelectedFile.Text = "No image selected.";
                    imgPreview.Source = null;
                    imgPreview.Visibility = Visibility.Collapsed;
                    spPlaceholder.Visibility = Visibility.Visible;
                    btnSaveImage.IsEnabled = false;
                    return;
                }

                UserProfileImage full = _userProfileImageManager.GetUserProfileImageData(metadata.UserProfileImageId);

                if (full?.ImageData == null || full.ImageData.Length == 0) return;

                BitmapImage bitmap = new BitmapImage();
                using (MemoryStream stream = new MemoryStream(full.ImageData))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }

                imgPreview.Source = bitmap;
                imgPreview.Visibility = Visibility.Visible;
                spPlaceholder.Visibility = Visibility.Collapsed;

                txtSelectedFile.Text = metadata.FileName;
                btnSaveImage.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the saved profile image.\n" + GetFullExceptionMessage(ex),
                    "Profile Image",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnRemoveImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in.", "Auth", MessageBoxButton.OK);
                    return;
                }

                string userId = _accessToken.UserID;

                _userProfileImageManager.RemoveActiveUserProfileImage(userId);

                imgPreview.Source = null;
                imgPreview.Visibility = Visibility.Collapsed;
                spPlaceholder.Visibility = Visibility.Visible;

                txtSelectedFile.Text = "No image selected.";
                btnSaveImage.IsEnabled = false;

                MessageBox.Show("Profile image removed.", "Profile Image");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error removing image.\n" + GetFullExceptionMessage(ex),
                    "Profile Image",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
        }

        private void ShowPreview(string filePath)
        {
            BitmapImage bitmap = new BitmapImage(new Uri(filePath));
            imgPreview.Source = bitmap;
            imgPreview.Visibility = Visibility.Visible;
            spPlaceholder.Visibility = Visibility.Collapsed;
        }

        private string GetContentTypeFromFileName(string fileName)
        {
            string lower = fileName.ToLower();

            if (lower.EndsWith(".png")) return "image/png";
            if (lower.EndsWith(".jpg") || lower.EndsWith(".jpeg")) return "image/jpeg";

            return "application/octet-stream";
        }

        private string GetFullExceptionMessage(Exception ex)
        {
            string msg = ex.Message;
            while (ex.InnerException != null)
            {
                ex = ex.InnerException;
                msg += "\n" + ex.Message;
            }
            return msg;
        }
    }
}