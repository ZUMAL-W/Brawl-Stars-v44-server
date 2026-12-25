using System;
using System.Text;
using ProjectOtis;
class PacketHeader
{
    // TG: @ApkServerBS
    public int PacketType { get; set; }
    public int PacketLength { get; set; }
    public int PacketVersion { get; set; }

    public static PacketHeader Read(ByteStream stream)
    {
        PacketHeader header = new PacketHeader();
        header.PacketType = (ushort)stream.ReadShort();
        header.PacketLength = stream.ReadInt24();
        header.PacketVersion = (ushort)stream.ReadShort();
        return header;
    }
    public void Write(ByteStream stream)
    {
        stream.WriteShort((short)PacketType);
        stream.WriteInt24(PacketLength);
        stream.WriteShort((short)PacketVersion);
    }
}