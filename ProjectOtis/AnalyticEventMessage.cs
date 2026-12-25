namespace ProjectOtis;

class AnalyticEventMessage : PiranhaMessage
{
    // TG: ApkServerBS
    public string? EventName { get; private set; }
    public string? EventData { get; private set; }

    public override int GetMessageType()
    {
        return 10110;
    }

    public override void Decode(ByteStream stream)
    {
        EventName = stream.ReadString();
        EventData = stream.ReadString();
    }
}
