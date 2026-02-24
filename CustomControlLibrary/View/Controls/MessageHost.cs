using CustomControlLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace CustomControlLibrary.View.Controls;

public class MessageHost : System.Windows.Controls.ItemsControl
{

    public string Token
    {
        get => (string)GetValue(TokenProperty);
        set => SetValue(TokenProperty, value);
    }

    public static readonly DependencyProperty TokenProperty = DependencyProperty.Register(nameof(Token), typeof(string), typeof(MessageHost), new PropertyMetadata(OnTokenChanged));

    private static void OnTokenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not MessageHost host) return;
        var token = e.NewValue.ToString();
        if (MessageManage.MessageHosts.ContainsKey(token))
        {
            MessageManage.MessageHosts.Remove(token);
        }
        MessageManage.MessageHosts.Add(token, host);
    }

    protected override bool IsItemItsOwnContainerOverride(object item)
    {
        return item is Message;
    }

    protected override DependencyObject GetContainerForItemOverride()
    {
        return new Message();
    }

    public void Remove(Message message)
    {
        this.Items.Remove(message);
    }
}

public class MessageManage
{



    internal static Dictionary<string, MessageHost> MessageHosts { get; set; } =
        MessageHosts ?? new Dictionary<string, MessageHost>();

    public static void Default(string message, string token, int time = 5000)
    {
        Show(message, MessageType.Default, token, time);
    }

    public static void Success(string message, string token, int time = 5000)
    {
        Show(message, MessageType.Success, token, time);
    }

    public static void Warning(string message, string token, int time = 3000)
    {
        Show(message, MessageType.Warning, token, time);
    }

    public static void Error(string message, string token, int time = 3000)
    {
        Show(message, MessageType.Error, token, time);
    }

    private static void Show(string message, MessageType messageType, string token, int time)
    {
        if (!MessageHosts.TryGetValue(token, out var messageHost)) return;
        messageHost.Dispatcher.BeginInvoke(() =>
        {
            var newItem = new Message() { MessageType = messageType, Content = message, Time = time, Uid = Guid.NewGuid().ToString() };
            messageHost.Items.Add(newItem);
        });
    }


    public static void Clear()
    {
        if (MessageHosts.Count <= 0) return;
        Application.Current.Dispatcher.BeginInvoke(() =>
        {
            foreach (var host in MessageHosts.Select(keyValuePair => keyValuePair.Value))
            {
                host.Items.Clear();
            }
        });

    }
}