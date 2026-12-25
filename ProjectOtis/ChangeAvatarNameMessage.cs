using System;
namespace ProjectOtis{
    class ChangeAvatarNameMessage : PiranhaMessage  {
        // я особо не ебу зачем этот пакет добавил
        // TG: @ApkServerBS
        public override int GetMessageType()
        {
            return 10212;
        }
        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);
            stream.WriteString("TG: @ApkServerBS");
            stream.WriteBoolean(true);
        }
    }
}