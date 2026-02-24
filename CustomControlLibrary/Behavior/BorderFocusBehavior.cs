using Microsoft.Xaml.Behaviors;
using System.Windows.Controls;
using System.Windows.Media;

namespace CustomControlLibrary.Behavior
{
    public class BorderFocusBehavior : Behavior<Border>
    {
        private Brush originBrush;

        protected override void OnAttached()
        {
            base.OnAttached();
            originBrush = AssociatedObject.Background;
            AssociatedObject.MouseEnter += AssociatedObject_MouseEnter;
            AssociatedObject.MouseLeave += AssociatedObject_MouseLeave; ;
        }

        private void AssociatedObject_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            AssociatedObject.Background = originBrush;
        }

        private void AssociatedObject_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            originBrush = AssociatedObject.Background;
            AssociatedObject.Background= new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EDF4F9"));
        }
    }
}
