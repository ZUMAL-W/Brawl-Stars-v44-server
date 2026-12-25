using System;
using ProjectOtis;
namespace ProjectOtis;

class LoginMessage : PiranhaMessage
{
    // TG: @ApkServerBS
    public long AccountId;
    public string? PassToken;
    public int ClientMajor;
    public int ClientMinor;
    public int ClientBuild;
    public override int GetMessageType()
    {
        return 10101;
    }
    public override void Decode(ByteStream stream)
    {
        base.Decode(stream);
        AccountId = stream.ReadLong();
        PassToken = stream.ReadString();
        ClientMajor = stream.ReadInt();
        ClientMinor = stream.ReadInt();
        ClientBuild = stream.ReadInt();
    }
    public override void Encode(ByteStream stream)
    {
        base.Encode(stream);
        stream.WriteLong(AccountId);
        stream.WriteString(PassToken);
        stream.WriteInt(ClientMajor);
        stream.WriteInt(ClientMinor);
        stream.WriteInt(ClientBuild);
    }
}