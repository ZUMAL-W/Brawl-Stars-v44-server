namespace ProjectOtis;

class PlayerStatusMessage : PiranhaMessage
{
    // TG: @ApkServerBS
    public int Status { get; private set; }
    public int HomeType { get; private set; }
    

    public override int GetMessageType()
    {
        return 14366;
    }
    public override void Encode(ByteStream stream)
    {
        stream.WriteVint(Status);
        stream.WriteVint(HomeType);
    }

    public override void Decode(ByteStream stream)
    {
        Status = stream.ReadVint();
        HomeType = stream.ReadVint();
    }
}
