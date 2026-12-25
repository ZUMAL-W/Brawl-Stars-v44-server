namespace ProjectOtis;

class FriendListMessage : PiranhaMessage
{
    // TG: @ApkServerBS
    public override int GetMessageType()
    {
        return 20105;
    }

    public override void Encode(ByteStream stream)
    {
        stream.WriteInt(0);
        stream.WriteBoolean(true);
        stream.WriteBoolean(false);
        stream.WriteInt(0);
    }
}
