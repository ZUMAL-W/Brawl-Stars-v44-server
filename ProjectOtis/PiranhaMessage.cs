using System;
using ProjectOtis; 
abstract class PiranhaMessage
{
    // TG: @ApkServerBS
    public abstract int GetMessageType();
    public virtual void Encode(ByteStream stream)
    {
        
    }
    public virtual void Decode(ByteStream stream)
    {
        
    }
}