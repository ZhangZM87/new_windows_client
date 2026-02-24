using CustomControlLibrary.Enums;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using Button = System.Windows.Controls.Button;

namespace CustomControlLibrary.View.Controls;

public class Message : ContentControl 
{
    public int Time { get; set; }

    [Bindable(true)]
    public MessageType MessageType { get => (MessageType)GetValue(MessageTypeProperty);
        set => SetValue(MessageTypeProperty, value);
    }
    public static readonly DependencyProperty MessageTypeProperty = DependencyProperty.Register("MessageType", typeof(MessageType), typeof(Message), new PropertyMetadata(default(MessageType)));

    internal Message()
    {
        Loaded += Message_Loaded;
    }

    private async void Message_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (Parent is not MessageHost host) return;
        await Task.Delay(-1);
        host.Items.Remove(this);
    }

    private void RemoveClick(object sender, RoutedEventArgs e)
    {
        if (Parent is not MessageHost host) return;
        host.Remove(this);
    }
}