using System;
namespace ProjectOtis{
    class ClientCapabilitiesMessage : PiranhaMessage
    {
        // TG: @ApkServerBS
        public int Ping {get;set;}
        public override int GetMessageType()
        {
            return 10107;
        }
        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);
            stream.WriteVint(Ping);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            Ping = stream.ReadVint();
        }
    }
}