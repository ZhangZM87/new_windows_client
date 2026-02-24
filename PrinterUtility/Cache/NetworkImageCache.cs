using PrinterUtility.Model;
using System;
using System.Collections.Concurrent;
using System.Windows.Media.Imaging;

namespace PrinterUtility.Cache
{
    public static class NetworkImageCache
    {
        // 用一个 Dictionary 来存储已经加载的图片
        private static readonly ConcurrentDictionary<string, NetworkImage> _imageCache = new ConcurrentDictionary<string, NetworkImage>();

        // 获取缓存中的图片，若没有缓存则加载图片
        public static BitmapImage GetImage(string imageUrl, string imagePath = null)
        {
            // 如果缓存中有该图片，直接返回缓存的图片
            if (_imageCache.TryGetValue(imageUrl, out var image))
            {
                return image.BitmapImage;
            }
            // 如果缓存中没有该图片，加载图片并缓存
            BitmapImage bitmapImage = LoadImage(imageUrl);
            _imageCache[imageUrl] = new NetworkImage() { ImagePath = imagePath, BitmapImage = bitmapImage };
            return bitmapImage;
        }

        // 加载图片的具体实现
        private static BitmapImage LoadImage(string imageUrl)
        {
            BitmapImage bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.UriSource = new Uri(imageUrl, UriKind.RelativeOrAbsolute);
            bitmapImage.EndInit();
            return bitmapImage;
        }

        // 清除缓存（可选）
        public static void ClearCache()
        {
            _imageCache.Clear();
        }

        public static bool HasImage(string coverPath)
        {
            return _imageCache.ContainsKey(coverPath);
        }
    }
}
