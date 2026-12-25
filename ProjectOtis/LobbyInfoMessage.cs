namespace ProjectOtis;

class LobbyInfoMessage : PiranhaMessage
{
    // TG: @ApkServerBS
    public int? Ping { get; set; }

    public override int GetMessageType()
    {
        return 23457;
    }

    public override void Encode(ByteStream stream)
    {
        stream.WriteVint(1);
        string lobbyInfo = "PROJECT OTIS! TG: @ProjectOtis";
        if (Ping.HasValue)
        {
            lobbyInfo += $" | Ping: {Ping.Value} ms";
        }

        stream.WriteString(lobbyInfo);
        stream.WriteVint(0);
    }
}
