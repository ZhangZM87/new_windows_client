using System.Windows;
using System.Windows.Media;

namespace CustomControlLibrary.Util
{
    public class ControlUtil
    {
        /// <summary>
        /// 通用递归查找控件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="parent"></param>
        /// <param name="controlName"></param>
        /// <returns></returns>
        public static T FindChildControl<T>(DependencyObject parent, string controlName) where T : FrameworkElement
        {
            if (parent == null) return null;

            int childCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T element && element.Name == controlName)
                {
                    return element;
                }

                // 递归查找子控件
                T result = FindChildControl<T>(child, controlName);
                if (result != null)
                {
                    return result;
                }
            }
            return null;
        }
    }
}
