namespace CustomControlLibrary.Message;

public class CloseWindowMessage(object sender = null)
{
    public object Sender { get; set; } = sender;
}

public class ShowWindowMessage(object sender = null)
{
    public object Sender { get; set; } = sender;
}