using System;
using System.ComponentModel;
using Windows.UI.Xaml.Media.Imaging;
using NextcloudUWP.Services;

namespace NextcloudUWP.Models
{
    public class CloudFile : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private BitmapImage _thumbnailBitmap;
        public BitmapImage ThumbnailBitmap
        {
            get => _thumbnailBitmap;
            set
            {
                _thumbnailBitmap = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ThumbnailBitmap)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowThumbnail)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowGlyph)));
            }
        }
        public bool ShowThumbnail => _thumbnailBitmap != null;
        public bool ShowGlyph     => _thumbnailBitmap == null;

        public string Name { get; set; }
        public string Path { get; set; }
        public string RemoteId { get; set; }
        public long Size { get; set; }
        public string MimeType { get; set; }
        public bool IsFolder { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ETag { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsShared { get; set; }
        public string Permissions { get; set; }
        public string ThumbnailUrl { get; set; }
        public bool IsAvailableOffline { get; set; }
        public string LocalPath { get; set; }

        public bool HasPreview { get; set; }

        public bool IsImage => MimeType?.StartsWith("image/") == true;
        public bool IsVideo => MimeType?.StartsWith("video/") == true;
        public bool IsAudio => MimeType?.StartsWith("audio/") == true;
        public bool IsText => MimeType != null && (MimeType.StartsWith("text/") || MimeType == "application/json" || MimeType == "application/xml");
        public bool IsPdf => MimeType == "application/pdf";
        public bool IsDocument => IsPdf || MimeType?.StartsWith("application/vnd") == true || IsText;

        // Segoe MDL2 Assets glyph for use in file list
        public string IconGlyph
        {
            get
            {
                if (IsFolder) return "\uE8B7";   // Folder
                if (IsImage)  return "\uEB9F";   // Picture
                if (IsVideo)  return "\uE8B2";   // Video
                if (IsAudio)  return "\uE8D6";   // MusicNote
                if (IsPdf)    return "\uEA90";   // PDF
                if (IsText)   return "\uE8A5";   // Document
                return "\uE7C3";                  // Page (generic)
            }
        }

        // A color per kind of file, and a faint wash of it for the tile behind the icon.
        private static readonly System.Collections.Generic.Dictionary<uint, Windows.UI.Xaml.Media.SolidColorBrush> brushes = new System.Collections.Generic.Dictionary<uint, Windows.UI.Xaml.Media.SolidColorBrush>();

        private static Windows.UI.Xaml.Media.SolidColorBrush Paint(uint argb)
        {
            Windows.UI.Xaml.Media.SolidColorBrush brush;
            if (!brushes.TryGetValue(argb, out brush))
                brushes[argb] = brush = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Color.FromArgb((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb));
            return brush;
        }

        private uint KindRgb
        {
            get
            {
                if (IsFolder) return 0x0082C9;
                if (IsImage)  return 0x2E9E6B;
                if (IsVideo)  return 0xD64545;
                if (IsAudio)  return 0x8E5BD6;
                if (IsPdf)    return 0xD9482B;
                if (IsText)   return 0x4A6FA5;
                return 0x7A8794;
            }
        }

        [Newtonsoft.Json.JsonIgnore]
        public Windows.UI.Xaml.Media.Brush IconBrush => Paint(0xFF000000 | KindRgb);
        [Newtonsoft.Json.JsonIgnore]
        public Windows.UI.Xaml.Media.Brush TileBrush => Paint(0x24000000 | KindRgb);

        public string DetailText
        {
            get
            {
                var date = ModifiedDate.ToString("MMM dd, yyyy");
                var size = IsFolder ? $"{date}" : $"{FormatHelper.FormatSize(Size)} - {date}";
                return size;
            }
        }

        public string SizeText => IsFolder ? "" : FormatHelper.FormatSize(Size);
        public string FavoriteGlyph => IsFavorite ? "\uE735" : "";
    }
}
