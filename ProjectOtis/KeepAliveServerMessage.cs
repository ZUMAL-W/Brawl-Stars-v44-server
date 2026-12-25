using System;
using ProjectOtis;
namespace ProjectOtis;

class KeepAliveServerMessage : PiranhaMessage
{
    // TG: @ApkServerBS
    public override int GetMessageType()
    {
        return 20108;
    }
    public override void Encode(ByteStream stream)
    {
        base.Encode(stream);
    }
}