using UnityEngine;

[CreateAssetMenu(fileName = "IncomingEmailData", menuName = "Scriptable Objects/IncomingEmailData")]
public class IncomingEmailData : PercentNotifyData
{
    public string Sender { get => sender; private set => sender = value; }
    [SerializeField] string sender;
    public string Subject { get => subject; private set => subject = value; }
    [SerializeField] string subject;
    public string Body { get => body; private set => body = value; }
    [TextArea]
    [SerializeField] string body;

    public void Init(string Sender, string Subject, string Body, float PercentThroughDayToSend = -1)
    {
        this.PercentThroughDayToSend = PercentThroughDayToSend;
        this.Sender = Sender;
        this.Subject = Subject;
        this.Body = Body;
    }


}
