using System.Collections.Concurrent;

namespace PrinterUtility.Cache;

public static class LocalImageCache
{

    // 用一个 Dictionary 来存储已经加载的图片
    private static readonly ConcurrentDictionary<string, string> ImageCache = new ConcurrentDictionary<string, string>();

    // 获取缓存中的图片，若没有缓存则加载图片
    public static string GetImage(string imageUrl, string imagePath = null)
    {
        // 如果缓存中有该图片，直接返回缓存的图片
        return ImageCache.TryGetValue(imageUrl, out var image) ? image : "";
    }

    // 清除缓存（可选）
    public static void ClearCache()
    {
        ImageCache.Clear();
    }

    public static bool HasImage(string coverPath)
    {
        return ImageCache.ContainsKey(coverPath);
    }

    public static void CacheImage(string imageUrl, string imagePath)
    {
        ImageCache.TryAdd(imageUrl, imagePath);
    }
}