using System;
using ProjectOtis;
namespace ProjectOtis;

class KeepAliveMessage : PiranhaMessage
{
    // TG: @ApkServerBS
    public override int GetMessageType()
    {
        return 10108;
    }
    public override void Decode(ByteStream stream)
    {
        base.Decode(stream);
    }
}