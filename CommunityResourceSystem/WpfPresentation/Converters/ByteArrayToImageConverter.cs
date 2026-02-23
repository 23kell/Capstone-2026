using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace WpfPresentation.Converters
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/10/2026
    /// Summary: This class converts a byte array into a BitmapImage for display in WPF UI elements.
    /// Last updated by:
    /// Last updated:
    /// Changes: ByteArrayToImageConverter Initial Creation.
    /// </summary>
    public class ByteArrayToImageConverter : IValueConverter
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method converts a byte array into a BitmapImage object for display in WPF image controls.
        /// Last updated by:
        /// Last updated:
        /// Changes: Convert method Initial Creation.
        /// </summary>   
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not byte[] bytes || bytes.Length == 0)
                return null;

            try
            {
                var bitmap = new BitmapImage();

                using (var stream = new MemoryStream(bytes))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }

                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method is not implemented, because this converter supports one-way binding only.
        /// Last updated by:
        /// Last updated:
        /// Changes: ConvertBack method Initial Creation.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}