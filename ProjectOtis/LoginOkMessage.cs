using System;
using ProjectOtis;
namespace ProjectOtis;

class LoginOkMessage : PiranhaMessage
{
    // TG: @ApkServerBS
    public long AccountId { get; set; }
    public string? PassToken { get; set; }

    public override int GetMessageType()
    {
        return 20104;
    }
    public override void Encode(ByteStream stream)
    {
        base.Encode(stream);
        stream.WriteLong(AccountId);
        stream.WriteLong(AccountId);
        stream.WriteString(PassToken);
        stream.WriteString(null);
        stream.WriteString(null);

        stream.WriteInt(44);
        stream.WriteInt(226);
        stream.WriteInt(1);
        stream.WriteString("idk");

        stream.WriteInt(0);
        stream.WriteInt(0);
        stream.WriteInt(0);

        stream.WriteString(null);
        stream.WriteString(null);
        stream.WriteString(null);

        stream.WriteInt(0);
        stream.WriteString(null);
        stream.WriteString("CA");
        stream.WriteString(null);

        stream.WriteInt(0);
        stream.WriteString(null);

        stream.WriteInt(2);
        stream.WriteString("https://game-assets.brawlstarsgame.com");
        stream.WriteString("http://a678dbc1c015a893c9fd-4e8cc3b1ad3a3c940c504815caefa967.r87.cf2.rackcdn.com");

        stream.WriteInt(2);
        stream.WriteString("https://event-assets.brawlstars.com");
        stream.WriteString("https://24b999e6da07674e22b0-8209975788a0f2469e68e84405ae4fcf.ssl.cf2.rackcdn.com/event-assets");

        stream.WriteVint(0);
        stream.WriteBytes(new byte[] { 0, 0, 0, 0, 0x78, 0x9C, 3, 0, 0, 0, 0, 1 });
        stream.WriteBoolean(true);
        stream.WriteBoolean(false);

        stream.WriteString("");
        stream.WriteString("");
        stream.WriteString("");
        stream.WriteString("https://play.google.com/store/apps/details?id=com.supercell.brawlstars");
        stream.WriteString("");

        stream.WriteBoolean(false);
        stream.WriteBoolean(false);
        stream.WriteBoolean(false);
        stream.WriteBoolean(false);
        stream.WriteBoolean(false);
    }
    public override void Decode(ByteStream stream)
    {
        base.Decode(stream);
        AccountId = stream.ReadLong();
        PassToken = stream.ReadString();
    }
}