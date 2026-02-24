namespace CustomControlLibrary.Message;

public class GoHomeMessage
{
    public GoHomeMessage(object sender)
    {
        Sender = sender;
    }

    public object Sender { get; }
}